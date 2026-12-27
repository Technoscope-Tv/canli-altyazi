// Eklentiyi üretir: node uret.js  (önce: npm install)
"use strict";
const fs = require("fs"), path = require("path"), { SIMGE } = require("./cizim"), K = path.join(__dirname, "com.technoscope.canlialtyazi.sdPlugin");
const E = [
  ["baslat", "Start / Stop", "Start / Stopp", "Starts or stops the subtitles. Opens the program if it is closed.", "Startet oder stoppt die Untertitel. Öffnet das Programm, falls es geschlossen ist."],
  ["kayit", "Saved Settings", "Gespeicherte Einstellungen", "Restores one of the settings you saved in the program.", "Stellt im Programm gespeicherte Einstellungen wieder her."],
  ["dil", "Spoken Language", "Gesprochene Sprache", "Chooses the spoken language, or steps through your short list.", "Wählt die gesprochene Sprache oder schaltet durch die kurze Liste."],
  ["hedef", "Subtitle Language", "Untertitelsprache", "Chooses the subtitle language, or steps through your short list.", "Wählt die Untertitelsprache oder schaltet durch die kurze Liste."],
  ["serit", "Show / Hide Bar", "Leiste ein / aus", "Shows or hides the subtitle bar.", "Blendet die Untertitelleiste ein oder aus."],
  ["ara", "Preview", "Vorschau", "Turns the preview before the end of a sentence on or off.", "Schaltet die Vorschau vor dem Satzende ein oder aus."],
  ["orijinal", "Original Text", "Originaltext", "Shows or hides the original text.", "Blendet den Originaltext ein oder aus."],
  ["kaynak", "Output / Input", "Ausgabe / Eingang", "Switches between audio output and audio input.", "Wechselt zwischen Audioausgabe und Audioeingang."],
  ["buyut", "Larger Text", "Größere Schrift", "Makes the subtitles larger.", "Vergrößert die Untertitel."],
  ["kucult", "Smaller Text", "Kleinere Schrift", "Makes the subtitles smaller.", "Verkleinert die Untertitel."],
  ["alt", "Move to Bottom", "Nach unten", "Moves the bar to the bottom of the screen.", "Setzt die Leiste an den unteren Bildschirmrand."],
  ["ust", "Move to Top", "Nach oben", "Moves the bar to the top of the screen.", "Setzt die Leiste an den oberen Bildschirmrand."],
  ["takip", "Follow Video", "Video folgen", "Makes the bar follow the video in the browser or player.", "Die Leiste folgt dem Video im Browser oder Player."],
  ["kilit", "Lock Bar", "Leiste sperren", "Lets clicks pass through the bar.", "Klicks gehen durch die Leiste hindurch."],
  ["temizle", "Clear Subtitles", "Untertitel löschen", "Clears the subtitles on the screen.", "Löscht die Untertitel auf dem Bildschirm."]
];
// Encoder işlevleri: kimlik, simge, ad (en, de), açıklama (en, de), çevirme, basma
const K3 = [
  ["boyut", "buyut", "Text Size (Dial)", "Schriftgröße (Drehregler)", "Turn to resize the subtitles, press to show or hide the bar.", "Drehen ändert die Schriftgröße, Drücken blendet die Leiste ein oder aus.", "Larger / smaller", "Show / hide bar"],
  ["dilc", "dil", "Spoken Language (Dial)", "Gesprochene Sprache (Drehregler)", "Turn to change the spoken language, press to start or stop.", "Drehen wechselt die gesprochene Sprache, Drücken startet oder stoppt.", "Change language", "Start / stop"],
  ["hedefc", "hedef", "Subtitle Language (Dial)", "Untertitelsprache (Drehregler)", "Turn to change the subtitle language, press to start or stop.", "Drehen wechselt die Untertitelsprache, Drücken startet oder stoppt.", "Change language", "Start / stop"],
  ["servisc", "kaynakyer", "Where to Translate (Dial)", "Wo übersetzen (Drehregler)", "Turn to choose offline, DeepL or Google Gemini, press to reconnect.", "Drehen wählt offline, DeepL oder Google Gemini, Drücken verbindet neu.", "Change service", "Reconnect"]
];
const cs = fs.readFileSync(path.join(__dirname, "..", "CanliAltyazi.cs"), "utf8"), surum = /AssemblyVersion\("(\d+\.\d+\.\d+\.\d+)"\)/.exec(cs)[1];
const svg = (ad, n, renk) => `<svg xmlns="http://www.w3.org/2000/svg" width="${n}" height="${n}" viewBox="22 2 100 100"><g color="${renk}">${SIMGE[ad === "kaynak" ? "cikis" : ad]}</g></svg>`;
fs.mkdirSync(path.join(K, "imgs"), { recursive: true });
for (const [ad] of E) { fs.writeFileSync(path.join(K, "imgs", ad + ".svg"), svg(ad, 20, "#FFFFFF")); fs.writeFileSync(path.join(K, "imgs", ad + "-tus.svg"), require("./cizim").ciz(ad, null, "", "en")); }
fs.writeFileSync(path.join(K, "imgs", "kaynakyer.svg"), svg("kaynakyer", 20, "#FFFFFF")); fs.writeFileSync(path.join(K, "imgs", "kaynakyer-tus.svg"), require("./cizim").ciz("kaynakyer", null, "", "en"));
fs.writeFileSync(path.join(K, "imgs", "grup.svg"), svg("hedef", 28, "#FFFFFF"));
const m = {
  $schema: "https://schemas.elgato.com/streamdeck/plugins/manifest.json",
  Name: "Technoscope Live Subtitles", UUID: "com.technoscope.canlialtyazi", Version: "4.0.0.0", Author: "Kamil Özgen · Technoscope", Description: "Controls Technoscope Canlı Altyazı (Live Subtitles): start, languages, saved settings, subtitle bar.",
  Category: "Technoscope Live Subtitles", CategoryIcon: "imgs/grup", Icon: "imgs/eklenti", CodePath: "bin/eklenti.js", SDKVersion: 2, URL: "https://github.com/Technoscope-Tv/canli-altyazi",
  Software: { MinimumVersion: "6.4" }, OS: [{ Platform: "windows", MinimumVersion: "10" }], Nodejs: { Version: "20" },
  Actions: E.map(([ad, en, , ack]) => ({ Name: en, UUID: "com.technoscope.canlialtyazi." + ad, Icon: "imgs/" + ad, Tooltip: ack, States: [{ Image: "imgs/" + ad + "-tus", TitleAlignment: "top" }], Controllers: ["Keypad"], SupportedInMultiActions: true, ...(["kayit", "dil", "hedef"].includes(ad) ? { PropertyInspectorPath: "ui/secim.html" } : {}) }))
    .concat(K3.map(([ad, simge, en, , ack, , cevir, bas]) => ({ Name: en, UUID: "com.technoscope.canlialtyazi." + ad, Icon: "imgs/" + simge, Tooltip: ack, States: [{ Image: "imgs/" + simge + "-tus" }], Controllers: ["Encoder"], SupportedInMultiActions: false, Encoder: { layout: "$A1", TriggerDescription: { Rotate: cevir, Push: bas } } })))
};
fs.writeFileSync(path.join(K, "manifest.json"), JSON.stringify(m, null, 2) + "\n");
const de = { Name: "Technoscope Live-Untertitel", Category: "Technoscope Live-Untertitel", Description: "Steuert Technoscope Canlı Altyazı (Live-Untertitel): Start, Sprachen, gespeicherte Einstellungen, Leiste." };
for (const [ad, , n, , ack] of E) de["com.technoscope.canlialtyazi." + ad] = { Name: n, Tooltip: ack };
for (const [ad, , , n, , ack] of K3) de["com.technoscope.canlialtyazi." + ad] = { Name: n, Tooltip: ack };
fs.writeFileSync(path.join(K, "de.json"), JSON.stringify(de, null, 2) + "\n");
require("esbuild").buildSync({ entryPoints: [path.join(__dirname, "eklenti.js")], bundle: true, platform: "node", target: "node20", outfile: path.join(K, "bin", "eklenti.js"), external: ["bufferutil", "utf-8-validate"], legalComments: "inline" });
console.log("eklenti", surum);
