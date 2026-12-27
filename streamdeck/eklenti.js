// Technoscope Canlı Altyazı · Stream Deck eklentisi
// by Kamil Özgen · Technoscope — MIT License
// Stream Deck ile WebSocket'ten, programla Windows borusundan (named pipe) konuşur. İnternete çıkmaz.
"use strict";
const net = require("net"), fs = require("fs"), path = require("path"), { spawn } = require("child_process"), WebSocket = require("ws");
const { ciz, SIMGE, Y } = require("./cizim");

const arg = {}; for (let i = 2; i + 1 < process.argv.length; i += 2) arg[process.argv[i].replace(/^-+/, "")] = process.argv[i + 1];
let bilgi = {}; try { bilgi = JSON.parse(arg.info || "{}"); } catch { }
const ON = "com.technoscope.canlialtyazi.", BORU = process.env.CANLI_ALTYAZI_BORU || "\\\\.\\pipe\\technoscope-canli-altyazi";
const sdDil = (bilgi.application && bilgi.application.language || "en").slice(0, 2);

const tuslar = new Map();           // context → { ad, ayar, son }
const KADRAN = { boyut: "serit", dilc: "dil", hedefc: "hedef", servisc: "servis" };   // encoder → çizimde kullanılan simge
const SABIT = ["en", "de", "tr"], ek = {};                         // programdaki kısa liste: üç sabit dil + son seçilen
const SERVIS = ["Bilgisayar", "DeepL", "Gemini"];
let durum = null, boru = null, baslatilsin = 0;

// ---- Stream Deck ----
const ws = new WebSocket("ws://127.0.0.1:" + arg.port);
const yolla = o => { if (ws.readyState === WebSocket.OPEN) ws.send(JSON.stringify(o)); };
ws.on("open", () => { yolla({ event: arg.registerEvent, uuid: arg.pluginUUID }); baglan(); });
ws.on("close", () => process.exit(0)); ws.on("error", () => process.exit(1));
ws.on("message", ham => {
  let m; try { m = JSON.parse(ham); } catch { return; }
  const ad = (m.action || "").replace(ON, ""), p = m.payload || {};
  if (m.event === "willAppear") { tuslar.set(m.context, { ad, ayar: p.settings || {} }); yenile(m.context); if (ad === "servisc") gonder("servisdene", ""); }
  else if (m.event === "willDisappear") tuslar.delete(m.context);
  else if (m.event === "didReceiveSettings") { const t = tuslar.get(m.context); if (t) { t.ayar = p.settings || {}; yenile(m.context); } }
  else if (m.event === "keyDown") bas(m.context, ad, p.settings || {});
  else if (m.event === "dialRotate") cevir(m.context, ad, p.ticks || 0);
  else if (m.event === "dialDown") bas(m.context, ad === "boyut" ? "serit" : ad === "servisc" ? "servisbaglan" : "baslat", {});
  else if (m.event === "propertyInspectorDidAppear" || m.event === "sendToPlugin") secenekler(m.action, m.context);
});

function secenekler(action, context) {
  const ad = action.replace(ON, ""), dil = durum ? durum.arayuz : sdDil;
  yolla({ action, context, event: "sendToPropertyInspector", payload: { ad, dil, bagli: !!durum, liste: !durum ? [] : ad === "kayit" ? durum.kayitlar.map(k => ({ kod: k, ad: k })) : ad === "dil" || ad === "hedef" ? durum.diller : [] } });
}

function bas(context, ad, ayar) {
  if (!boru || !durum) {
    if (ad === "baslat" && programiAc()) { baslatilsin = Date.now() + 60000; return; }
    return yolla({ event: "showAlert", context });
  }
  if (ad === "servisbaglan" && durum.servis === undefined) return yolla({ event: "showAlert", context });
  const deger = ayar.deger || "";
  if (ad === "kayit" && !durum.kayitlar.includes(deger)) return yolla({ event: "showAlert", context });
  gonder(ad, deger);
}

// Encoder çevirme: yazı boyutu hemen değişir; dil, çevirme durunca uygulanır
function cevir(context, ad, adim) {
  const t = tuslar.get(context); if (!t || !adim) return;
  if (!boru || !durum) return yolla({ event: "showAlert", context });
  if (ad === "boyut") { for (let i = Math.min(Math.abs(adim), 10); i > 0; i--) gonder(adim > 0 ? "buyut" : "kucult", ""); return; }
  if (ad === "servisc") {
    if (durum.servis === undefined) return yolla({ event: "showAlert", context });
    t.secim = (((t.secim ?? durum.servis) + adim) % 3 + 3) % 3;
    clearTimeout(t.bekle);
    t.bekle = setTimeout(() => { const s = t.secim; t.secim = null; if (durum && s !== durum.servis) gonder("servis", String(s)); yenile(context); }, 600);
    return yenile(context);
  }
  const komut = KADRAN[ad], liste = kisaListe(komut), n = liste.length;
  const i = liste.indexOf(t.secim || durum[komut].kod);
  t.secim = liste[(((i + adim) % n) + n) % n];
  clearTimeout(t.bekle);
  t.bekle = setTimeout(() => { const kod = t.secim; t.secim = null; if (durum && kod !== durum[komut].kod) gonder(komut, kod); yenile(context); }, 600);
  yenile(context);
}
const kisaListe = komut => ek[komut] ? SABIT.concat(ek[komut]) : SABIT;

function kadran(context, t) {
  const n = { tr: 0, de: 2 }[durum ? durum.arayuz : sdDil] ?? 1, komut = KADRAN[t.ad];
  let baslik, deger, renk = !durum ? "#5B6678" : durum.calisiyor ? "#5FD287" : "#96C8FF";
  if (t.ad === "servisc") {
    const s = !durum || durum.servis === undefined ? null : t.secim ?? durum.servis, d = s === durum?.servis ? durum?.servisDurum : "";
    baslik = s === null ? ["Çeviri nerede", "Translate where", "Übersetzen wo"][n] : s === 0 ? ["Bilgisayar", "Computer", "Computer"][n] : SERVIS[s];
    deger = !durum ? "–" : s === null ? ["Program 7.0 gerek", "Needs app 7.0", "Programm 7.0 nötig"][n]
      : s === 0 ? ["İnternetsiz", "Offline", "Offline"][n]
      : d === "bagli" ? "✓ " + (durum.servisBilgi || ["Bağlı", "Connected", "Verbunden"][n])
      : d === "hata" ? ["✕ Bağlı değil", "✕ Offline", "✕ Getrennt"][n]
      : d === "anahtarsiz" ? ["✕ Anahtar yok", "✕ No key", "✕ Kein Key"][n] : "…";
    if (s !== null) renk = d === "bagli" ? "#5FD287" : d === "hata" || d === "anahtarsiz" ? "#FF7A7A" : "#96C8FF";
  } else if (t.ad === "boyut") {
    baslik = ["Yazı boyutu", "Text size", "Schriftgröße"][n];
    deger = !durum ? "–" : durum.serit ? ["Şerit açık", "Bar on", "Leiste ein"][n] : ["Şerit kapalı", "Bar off", "Leiste aus"][n];
  } else {
    baslik = Y[komut][n];
    const kod = durum && (t.secim || durum[komut].kod);
    deger = !durum ? "–" : (durum.diller.find(x => x.kod === kod) || durum[komut]).ad;
  }
  const simge = `<svg xmlns="http://www.w3.org/2000/svg" width="96" height="96" viewBox="22 2 100 100"><g color="${renk}">${SIMGE[t.ad === "boyut" ? "buyut" : t.ad === "servisc" ? "kaynakyer" : komut]}</g></svg>`;
  const geri = { title: baslik, value: deger, icon: "data:image/svg+xml;charset=utf8," + encodeURIComponent(simge) };
  const son = JSON.stringify(geri); if (son === t.son) return; t.son = son; yolla({ event: "setFeedback", context, payload: geri });
}

function yenile(context) {
  const t = tuslar.get(context); if (!t) return;
  if (KADRAN[t.ad]) return kadran(context, t);
  const resim = "data:image/svg+xml;charset=utf8," + encodeURIComponent(ciz(t.ad, durum, t.ayar.deger || "", sdDil));
  if (resim === t.son) return; t.son = resim; yolla({ event: "setImage", context, payload: { image: resim, target: 0 } });
}
// Encoder görünürken bağlantı dakikada bir yoklanır
setInterval(() => { if (durum && durum.servis > 0 && [...tuslar.values()].some(t => t.ad === "servisc")) gonder("servisdene", ""); }, 60000);
const hepsi = () => { for (const c of tuslar.keys()) yenile(c); };

// ---- Program ----
const gonder = (komut, deger) => { if (boru) boru.write(JSON.stringify({ komut, deger }) + "\n"); };

function baglan() {
  let kalan = ""; const s = net.connect(BORU); s.setEncoding("utf8");
  s.on("connect", () => { boru = s; });
  s.on("data", d => {
    kalan += d; let i, yeni = false;
    while ((i = kalan.indexOf("\n")) >= 0) { const l = kalan.slice(0, i); kalan = kalan.slice(i + 1); try { const o = JSON.parse(l); if (o.surum) { durum = o; yeni = true; } } catch { } }
    if (!yeni) return;
    for (const k of ["dil", "hedef"]) if (durum[k] && !SABIT.includes(durum[k].kod)) ek[k] = durum[k].kod;
    if (baslatilsin) { if (Date.now() < baslatilsin) gonder("baslat", "ac"); baslatilsin = 0; }
    if (durum.servis > 0 && durum.servisDurum === "" && [...tuslar.values()].some(t => t.ad === "servisc")) gonder("servisdene", "");
    hepsi();
  });
  s.on("error", () => { });
  s.on("close", () => { boru = null; if (durum) { durum = null; hepsi(); } setTimeout(baglan, 1500); });
}

// Program, açıldığında kendi yerini bu dosyaya yazar
function programiAc() {
  try {
    const exe = fs.readFileSync(path.join(process.env.APPDATA, "Technoscope", "CanliAltyazi-yol.txt"), "utf8").replace(/^\uFEFF/, "").trim();
    if (!/\.exe$/i.test(exe) || !fs.existsSync(exe)) return false;
    spawn(exe, [], { detached: true, stdio: "ignore", cwd: path.dirname(exe) }).unref(); return true;
  } catch { return false; }
}
