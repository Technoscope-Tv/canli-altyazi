// Sahte bir Stream Deck: eklentiyi başlatır, tuşları gösterir, basar ve çalışan programın durumunun tuşa döndüğüne bakar (Windows'ta, program açıkken)
"use strict";
const { WebSocketServer } = require("ws"), { spawn } = require("child_process"), path = require("path"), ON = "com.technoscope.canlialtyazi.";
const wss = new WebSocketServer({ port: 0, host: "127.0.0.1" }), resim = {}; let ws, pi, hata = 0;
const bekle = ms => new Promise(r => setTimeout(r, ms));
const k = (s, ad) => { console.log((s ? "OK   " : "HATA ") + ad); if (!s) hata = 1; };
const kadar = async (f, ms = 15000) => { for (let t = 0; t < ms; t += 50) { if (f()) return true; await bekle(50); } return false; };
wss.on("listening", () => {
  const p = spawn(process.execPath, [path.join(__dirname, "com.technoscope.canlialtyazi.sdPlugin/bin/eklenti.js"), "-port", wss.address().port, "-pluginUUID", "U", "-registerEvent", "registerPlugin", "-info", JSON.stringify({ application: { language: "de" } })], { stdio: "inherit" });
  p.on("exit", c => { if (!bitti) { console.log("HATA eklenti kapandı", c); process.exit(1); } });
});
let bitti = false; const geri = {};
wss.on("connection", async s => {
  ws = s; s.on("message", m => { m = JSON.parse(m); if (m.event === "setImage") resim[m.context] = decodeURIComponent(m.payload.image); if (m.event === "sendToPropertyInspector") pi = m.payload; if (m.event === "setFeedback") geri[m.context] = m.payload; if (m.event === "registerPlugin") basla(); });
});
const olay = (event, ad, deger) => ws.send(JSON.stringify({ event, action: ON + ad, context: ad + (deger || ""), payload: { settings: deger ? { deger } : {} } }));
async function basla() {
  for (const a of ["ara", "kilit", "dil", "buyut", "baslat", "kayit", "kaynak"]) olay("willAppear", a); olay("willAppear", "dil", "it");
  k(await kadar(() => resim.ara && resim.ara.includes("#5FD287")), "Programa bağlandı, ara çeviri açık görünüyor");
  olay("keyDown", "ara"); k(await kadar(() => !resim.ara.includes("#5FD287")), "Tuşa basınca ara çeviri kapandı");
  olay("keyDown", "ara"); k(await kadar(() => resim.ara.includes("#5FD287")), "Yeniden basınca açıldı");
  olay("keyDown", "dil", "it"); k(await kadar(() => resim.dilit.includes("#5FD287")), "İtalyanca tuşu dili değiştirdi: " + />([^<]*)<\/text>/.exec(resim.dil)[1]);
  olay("keyDown", "dil"); k(await kadar(() => !resim.dilit.includes("#5FD287")), "Sıradaki dil: " + />([^<]*)<\/text>/.exec(resim.dil)[1]);
  olay("propertyInspectorDidAppear", "dil"); k(await kadar(() => pi && pi.bagli && pi.liste.length > 90), "Seçim listesi doluyor: " + (pi ? pi.liste.length : 0) + " dil");
  const don = (ad, ticks) => ws.send(JSON.stringify({ event: "dialRotate", action: ON + ad, context: ad, payload: { ticks } })), g = ad => geri[ad] ? geri[ad].title + " / " + geri[ad].value : "";
  olay("willAppear", "servisc"); k(await kadar(() => /Offline/.test(g("servisc"))), "Çeviri yeri encoder'ı: " + g("servisc"));
  don("servisc", -1); k(await kadar(() => /Gemini \/ ✕/.test(g("servisc"))), "Gemini seçildi, anahtar yok: " + g("servisc"));
  don("servisc", 1); k(await kadar(() => /Offline/.test(g("servisc"))), "Yeniden internetsiz: " + g("servisc"));
  bitti = true; process.exit(hata);
}
setTimeout(() => { console.log("HATA zaman aşımı"); process.exit(1); }, 90000);
