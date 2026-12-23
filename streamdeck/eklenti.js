// Technoscope Canlı Altyazı · Stream Deck eklentisi
// by Kamil Özgen · Technoscope — MIT License
// Stream Deck ile WebSocket'ten, programla Windows borusundan (named pipe) konuşur. İnternete çıkmaz.
"use strict";
const net = require("net"), fs = require("fs"), path = require("path"), { spawn } = require("child_process"), WebSocket = require("ws");
const { ciz } = require("./cizim");

const arg = {}; for (let i = 2; i + 1 < process.argv.length; i += 2) arg[process.argv[i].replace(/^-+/, "")] = process.argv[i + 1];
let bilgi = {}; try { bilgi = JSON.parse(arg.info || "{}"); } catch { }
const ON = "com.technoscope.canlialtyazi.", BORU = process.env.CANLI_ALTYAZI_BORU || "\\\\.\\pipe\\technoscope-canli-altyazi";
const sdDil = (bilgi.application && bilgi.application.language || "en").slice(0, 2);

const tuslar = new Map();           // context → { ad, ayar, son }
let durum = null, boru = null, baslatilsin = 0;

// ---- Stream Deck ----
const ws = new WebSocket("ws://127.0.0.1:" + arg.port);
const yolla = o => { if (ws.readyState === WebSocket.OPEN) ws.send(JSON.stringify(o)); };
ws.on("open", () => { yolla({ event: arg.registerEvent, uuid: arg.pluginUUID }); baglan(); });
ws.on("close", () => process.exit(0)); ws.on("error", () => process.exit(1));
ws.on("message", ham => {
  let m; try { m = JSON.parse(ham); } catch { return; }
  const ad = (m.action || "").replace(ON, ""), p = m.payload || {};
  if (m.event === "willAppear") { tuslar.set(m.context, { ad, ayar: p.settings || {} }); yenile(m.context); }
  else if (m.event === "willDisappear") tuslar.delete(m.context);
  else if (m.event === "didReceiveSettings") { const t = tuslar.get(m.context); if (t) { t.ayar = p.settings || {}; yenile(m.context); } }
  else if (m.event === "keyDown") bas(m.context, ad, p.settings || {});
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
  const deger = ayar.deger || "";
  if (ad === "kayit" && !durum.kayitlar.includes(deger)) return yolla({ event: "showAlert", context });
  gonder(ad, deger);
}

function yenile(context) {
  const t = tuslar.get(context); if (!t) return;
  const resim = "data:image/svg+xml;charset=utf8," + encodeURIComponent(ciz(t.ad, durum, t.ayar.deger || "", sdDil));
  if (resim === t.son) return; t.son = resim; yolla({ event: "setImage", context, payload: { image: resim, target: 0 } });
}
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
    if (baslatilsin) { if (Date.now() < baslatilsin) gonder("baslat", "ac"); baslatilsin = 0; }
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
