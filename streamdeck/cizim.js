// Tuş resimleri: simge + kısa yazı; açık olan yeşil, kapalı olan soluk
"use strict";
const Y = {
  baslat: ["Başlat", "Start", "Start"], durdur: ["Durdur", "Stop", "Stopp"], hazir: ["Hazırlanıyor", "Loading", "Lädt"], serit: ["Şerit", "Bar", "Leiste"], ara: ["Ara çeviri", "Preview", "Vorschau"], orijinal: ["Orijinal", "Original", "Original"],
  cikis: ["Ses çıkışı", "Output", "Ausgabe"], giris: ["Ses girişi", "Input", "Eingang"], buyut: ["Büyüt", "Larger", "Größer"], kucult: ["Küçült", "Smaller", "Kleiner"], alt: ["Alta", "Bottom", "Unten"], ust: ["Üste", "Top", "Oben"],
  takip: ["Video takip", "Follow", "Folgen"], kilit: ["Kilit", "Lock", "Sperre"], temizle: ["Temizle", "Clear", "Löschen"], kayit: ["Ayar seç", "Choose", "Wählen"], dil: ["Konuşulan", "Spoken", "Sprache"], hedef: ["Altyazı", "Subtitle", "Untertitel"], kaynak: ["Ses", "Audio", "Audio"]
};
const S = 'fill="none" stroke="currentColor" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"';
const kutu = `<rect x="34" y="24" width="76" height="56" rx="8" ${S}/>`;
const SIMGE = {
  baslat: `<path d="M54 24 L98 52 L54 80 Z" fill="currentColor"/>`, durdur: `<rect x="50" y="30" width="44" height="44" rx="6" fill="currentColor"/>`,
  serit: `${kutu}<path d="M48 66 H96" ${S}/>`, ara: `<path d="M36 34 H108 M36 54 H84" ${S}/><path d="M96 54 h2 M108 54 h.1 M36 74 h.1 M50 74 h.1" ${S}/>`, orijinal: `<path d="M46 80 L72 26 L98 80 M56 62 H88" ${S}/>`,
  cikis: `<path d="M40 42 H54 L74 26 V78 L54 62 H40 Z" fill="currentColor"/><path d="M86 38 Q96 52 86 66 M98 30 Q114 52 98 74" ${S}/>`, giris: `<rect x="60" y="20" width="24" height="38" rx="12" fill="currentColor"/><path d="M48 46 Q48 70 72 70 Q96 70 96 46 M72 70 V84" ${S}/>`,
  buyut: `<path d="M36 80 L60 26 L84 80 M46 62 H74 M100 30 V54 M88 42 H112" ${S}/>`, kucult: `<path d="M40 80 L60 34 L80 80 M48 64 H72 M90 42 H112" ${S}/>`,
  alt: `${kutu}<path d="M72 36 V64 M60 54 L72 66 L84 54" ${S}/>`, ust: `${kutu}<path d="M72 68 V40 M60 50 L72 38 L84 50" ${S}/>`,
  takip: `<rect x="30" y="20" width="84" height="44" rx="8" ${S}/><path d="M64 32 L84 42 L64 52 Z" fill="currentColor"/><path d="M44 80 H100" ${S}/>`,
  kilit: `<rect x="44" y="48" width="56" height="36" rx="6" fill="currentColor"/><path d="M54 48 V36 Q54 20 72 20 Q90 20 90 36 V48" ${S}/>`, temizle: `<path d="M50 28 L94 76 M94 28 L50 76" ${S}/>`,
  kaynakyer: `<circle cx="72" cy="52" r="32" ${S}/><path d="M40 52 H104 M72 20 Q52 52 72 84 M72 20 Q92 52 72 84" ${S}/>`,
  kayit: `<path d="M50 22 H94 V82 L72 64 L50 82 Z" ${S}/>`, dil: `<path d="M34 28 H110 V66 H76 L58 82 V66 H34 Z" ${S}/>`, hedef: `${kutu}<path d="M46 56 H70 M82 56 H98 M46 68 H60 M72 68 H98" stroke="currentColor" stroke-width="6" stroke-linecap="round"/>`
};
const temiz = s => String(s).replace(/[&<>"']/g, c => "&#" + c.charCodeAt(0) + ";");

function yaz(s, renk) {
  // En çok iki satır; uzun ad kısaltılır
  const l = [""]; for (const k of String(s).split(/\s+/)) { if (l[l.length - 1] && (l[l.length - 1] + " " + k).length > 11 && l.length < 2) l.push(k); else l[l.length - 1] = (l[l.length - 1] + " " + k).trim(); }
  return l.map((x, i) => {
    if (x.length > 14) x = x.slice(0, 13) + "…"; const b = l.length > 1 ? Math.min(19, 200 / x.length) : Math.min(24, 220 / x.length);
    return `<text x="72" y="${l.length > 1 ? 112 + i * 21 : 121}" font-family="Segoe UI, Arial, sans-serif" font-weight="600" font-size="${b.toFixed(1)}" text-anchor="middle" fill="${renk}">${temiz(x)}</text>`;
  }).join("");
}

function ciz(ad, d, deger, sdDil) {
  const dil = d ? d.arayuz : sdDil, n = dil === "tr" ? 0 : dil === "de" ? 2 : 1, T = k => (Y[k] || [k, k, k])[n];
  let simge = ad, yazi = T(ad), acik = null; // null: aç/kapa değil
  if (d) switch (ad) {
    case "baslat": acik = d.calisiyor; if (d.basliyor) yazi = T("hazir"); else if (d.calisiyor) { simge = "durdur"; yazi = T("durdur"); } break;
    case "serit": case "ara": case "orijinal": case "kilit": case "takip": acik = d[ad]; break;
    case "kaynak": simge = d.kaynak; yazi = T(d.kaynak); break;
    case "dil": case "hedef": { const s = deger && d.diller.find(x => x.kod === deger); yazi = (s || d[ad]).ad; if (s) acik = d[ad].kod === deger; break; }
    case "kayit": if (deger) { yazi = deger; acik = d.kayit === deger; if (!d.kayitlar.includes(deger)) acik = false; } break;
  }
  else if (ad === "kaynak") simge = "cikis"; else if (ad === "kayit" && deger) yazi = deger;
  const hazirlaniyor = d && ad === "baslat" && d.basliyor;
  const renk = !d ? "#5B6678" : hazirlaniyor ? "#FFD166" : acik === true ? "#5FD287" : acik === false ? "#8A96A8" : "#96C8FF", zemin = acik === true ? "#10301F" : "#081020";
  return `<svg xmlns="http://www.w3.org/2000/svg" width="144" height="144" viewBox="0 0 144 144"><rect width="144" height="144" fill="${zemin}"/><g color="${renk}">${SIMGE[simge] || ""}</g>${yaz(yazi, d ? "#FFFFFF" : "#7D8899")}${acik === true ? `<rect x="0" y="138" width="144" height="6" fill="${renk}"/>` : ""}</svg>`;
}
module.exports = { ciz, SIMGE, Y };
