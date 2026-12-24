// Dil öğrenenler için: Almanca metindeki sayıları okunduğu gibi yazar ("11 Quadratmeter" → "elf Quadratmeter").
// Yalnız ekrandaki orijinal metni etkiler; çeviriye ve kayda sayı rakamla gider. Emin olunmayan yazılış (ST 2110, 24/7, 0176) olduğu gibi kalır.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Technoscope
{
    static class SayiYazi
    {
        static readonly string[] Bir = { "null", "ein", "zwei", "drei", "vier", "fünf", "sechs", "sieben", "acht", "neun", "zehn", "elf", "zwölf", "dreizehn", "vierzehn", "fünfzehn", "sechzehn", "siebzehn", "achtzehn", "neunzehn" };
        static readonly string[] On = { "", "", "zwanzig", "dreißig", "vierzig", "fünfzig", "sechzig", "siebzig", "achtzig", "neunzig" };
        const string Ay = "Januar|Februar|März|April|Mai|Juni|Juli|August|September|Oktober|November|Dezember";
        // "1" için: önünde "eine" duranlar
        static readonly Regex Disil = new Regex(@"^ (Stunde|Minute|Sekunde|Woche|Million|Milliarde|Person|Frage|Seite|Nacht|Tonne|Kamera|Tasse|Flasche|Portion|Sache|Idee|Wohnung|Küche)\b");

        // 1000'den küçük sayı; sondaki bir "ein" kalır
        static string Alt(int n)
        {
            string s = ""; if (n >= 100) { s = Bir[n / 100] + "hundert"; n %= 100; if (n == 0) return s; }
            if (n < 20) return s + Bir[n];
            return s + (n % 10 > 0 ? Bir[n % 10] + "und" : "") + On[n / 10];
        }
        // son: sonda tek başına kalan bir → "eins" ("hunderteins"), değilse "ein"
        internal static string Asil(long n, bool son = true)
        {
            if (n == 0) return Bir[0];
            var p = new List<string>(); long mr = n / 1000000000, m = n / 1000000 % 1000; int b = (int)(n / 1000 % 1000), k = (int)(n % 1000);
            if (mr > 0) p.Add(mr == 1 ? "eine Milliarde" : Alt((int)mr) + " Milliarden");
            if (m > 0) p.Add(m == 1 ? "eine Million" : Alt((int)m) + " Millionen");
            string s = (b > 0 ? Alt(b) + "tausend" : "") + (k > 0 ? Alt(k) : ""); if (s != "") p.Add(son && k % 100 == 1 ? s + "s" : s);
            return string.Join(" ", p.ToArray());
        }
        static string Yil(int n) { return Alt(n / 100) + "hundert" + (n % 100 == 0 ? "" : n % 100 == 1 ? "eins" : Alt(n % 100)); }
        // Sıra sayısı, ek almadan önce: "elft", "zwanzigst"
        internal static string Sira(int n)
        {
            int k = n % 100; string bas = n >= 100 && k > 0 ? Asil(n - k) : ""; if (n >= 100 && k == 0) return Asil(n) + "st";
            return bas + (k == 1 ? "erst" : k == 3 ? "dritt" : k == 7 ? "siebt" : k == 8 ? "acht" : k < 20 ? Alt(k) + "t" : Alt(k) + "st");
        }
        static string Rakamlar(string s) { return string.Join(" ", s.Select(c => c == '1' ? "eins" : Bir[c - '0']).ToArray()); }

        static readonly Dictionary<string, string> Birim = new Dictionary<string, string>
        {
            { "%", "Prozent" }, { "€", "Euro" }, { "$", "Dollar" }, { "m²", "Quadratmeter" }, { "qm", "Quadratmeter" }, { "km/h", "Kilometer pro Stunde" }, { "km", "Kilometer" }, { "cm", "Zentimeter" }, { "mm", "Millimeter" }, { "m", "Meter" },
            { "kg", "Kilogramm" }, { "°C", "Grad Celsius" }, { "°", "Grad" }
        };

        static readonly Regex Bul = new Regex(
            @"(?<![\p{L}\p{N}_/:.,#+\-])" +
            @"(?:(?<sa>[01]?\d|2[0-4])[:.](?<dk>[0-5]\d)(?<uhr>\ Uhr\b)" +                                 // 14:30 Uhr
            @"|(?<sa>[01]?\d|2[0-4]):(?<dk>[0-5]\d)" +                                                    // 14:30
            @"|(?<n>\d{1,3}(?:\.\d{3})+|\d+)(?:,(?<ond>\d+))?" +
              @"(?:(?<sira>\.)(?=\ \p{L})|(?<er>er)(?!\p{L})|(?<ek>-)(?=\p{L})|(?:\ ?[-–]\ ?(?<ikinci>\d{1,4}))|\ ?(?<birim>km/h|km|cm|mm|m²|qm|kg|°C|°|%|€|\$|m)(?![\p{L}\p{N}/²]))?)" +
            @"(?![\p{N}_/:]|[.,]\d|-\d)(?:(?<=-)|(?!\p{L}))", RegexOptions.CultureInvariant);

        public static string Yaz(string s)
        {
            if (string.IsNullOrEmpty(s) || !s.Any(char.IsDigit)) return s;
            return Bul.Replace(s, m =>
            {
                string once = s.Substring(0, m.Index), sonra = s.Substring(m.Index + m.Length), y = Cevir(m, once, sonra); if (y == null) return m.Value;
                bool bas = Regex.IsMatch(once, @"(^|[.!?…:]\s+)[""„»‚(–\- ]*$"); return bas ? char.ToUpperInvariant(y[0]) + y.Substring(1) : y;
            });
        }

        static string Cevir(Match m, string once, string sonra)
        {
            // Teknik adın parçası: "ST 2110", "PTP 2", "A 7"
            if (Regex.IsMatch(once, @"(?<![\p{L}\p{N}])\p{Lu}[\p{Lu}\p{N}\-]*\s$")) return null;
            if (m.Groups["sa"].Success)
            {
                int sa = int.Parse(m.Groups["sa"].Value), dk = int.Parse(m.Groups["dk"].Value); return Asil(sa, false) + " Uhr" + (dk == 0 ? "" : " " + Asil(dk));
            }
            string ham = m.Groups["n"].Value; if (ham.Length > 1 && ham[0] == '0' || ham.Replace(".", "").Length > 12) return null;
            long n = long.Parse(ham.Replace(".", "")); string ond = m.Groups["ond"].Value, birim = m.Groups["birim"].Value;
            bool yil = ham.Length == 4 && n >= 1100 && n < 2000;
            if (m.Groups["sira"].Success)
            {
                if (ond != "" || n < 1 || n > 9999) return null;
                // Cümle sonu da olabilir: yalnız ay, bilinen isim ya da önündeki kelime sıra sayısı olduğunu gösteriyorsa
                string on = Regex.Match(once, @"(\p{L}+)\s$").Groups[1].Value.ToLowerInvariant(); bool ad = Regex.IsMatch(sonra, @"^ (" + Ay + @"|Jahrhundert|Stock|Klasse|Platz|Mal|Tag|Woche|Etage|Runde|Weltkrieg|Geburtstag)");
                bool en = Regex.IsMatch(on, "^(am|dem|den|zum|vom|beim|im|ab|bis|seit|der|die|das|jeden|jedes)$");
                if (!ad && !en || !ad && Regex.IsMatch(sonra, @"^ \p{Lu}") && !Regex.IsMatch(on, "^(am|zum|vom|im|der|die|das|dem|den)$")) return Asil(n) + ".";
                string ek = Regex.IsMatch(on, "^(der|die|das)$") ? "e" : on == "ins" || on == "" || !en ? "er" : "en"; return Sira((int)n) + ek;
            }
            string t = yil ? Yil((int)n) : Asil(n);
            if (ond != "")
            {
                if ((birim == "€" || birim == "$") && ond.Length == 2) return Asil(n, false) + " " + Birim[birim] + (ond == "00" ? "" : " " + Asil(int.Parse(ond)));
                if (m.Groups["er"].Success || m.Groups["ek"].Success || m.Groups["ikinci"].Success) return null;
                return Asil(n) + " Komma " + Rakamlar(ond) + (birim != "" ? " " + Birim[birim] : "");
            }
            if (m.Groups["er"].Success) return (yil ? Yil((int)n) : Asil(n, false)) + "er";
            if (m.Groups["ek"].Success) return Asil(n, false) + (sonra.Length > 0 && char.IsUpper(sonra[0]) ? "-" : ""); // "5-jährig" → "fünfjährig", "3-Zimmer-Wohnung" → "drei-Zimmer-Wohnung"
            if (m.Groups["ikinci"].Success)
            {
                string ik = m.Groups["ikinci"].Value; if (ik.Length > 1 && ik[0] == '0') return null; int i2 = int.Parse(ik); if (i2 <= n) return null; // "2-1" sonuç ya da kod olabilir
                return t + " bis " + (ik.Length == 4 && i2 >= 1100 && i2 < 2000 ? Yil(i2) : Asil(i2));
            }
            if (birim != "") return Asil(n, false) + " " + Birim[birim];
            if (n % 100 == 1 && Regex.IsMatch(sonra, @"^ Uhr\b")) return Asil(n, false);
            if (n == 1) return Disil.IsMatch(sonra) ? "eine" : Regex.IsMatch(sonra, @"^ \p{Lu}") && !Regex.IsMatch(once, @"\p{Lu}\p{L}+\s$") ? "ein" : "eins";
            return t;
        }

        // Kendi kendine sınama: yanlış çıkanların listesi
        internal static string Dene()
        {
            string[] d =
            {
                "Das Zimmer hat 11 Quadratmeter.", "Das Zimmer hat elf Quadratmeter.", "Ich habe 21 Bücher und 1 Stunde Zeit.", "Ich habe einundzwanzig Bücher und eine Stunde Zeit.",
                "Er wurde 1998 geboren, im Jahr 2026 ist er 28.", "Er wurde neunzehnhundertachtundneunzig geboren, im Jahr zweitausendsechsundzwanzig ist er achtundzwanzig.",
                "Das kostet 1.250 Euro.", "Das kostet eintausendzweihundertfünfzig Euro.", "Das kostet 3,50 €.", "Das kostet drei Euro fünfzig.", "Es sind 3,5 Liter.", "Es sind drei Komma fünf Liter.",
                "Um 14:30 Uhr geht es los.", "Um vierzehn Uhr dreißig geht es los.", "Um 1 Uhr.", "Um ein Uhr.", "Am 24. Dezember ist Heiligabend.", "Am vierundzwanzigsten Dezember ist Heiligabend.",
                "Heute ist der 3. Mai.", "Heute ist der dritte Mai.", "Ich habe 11. Dann gehe ich.", "Ich habe elf. Dann gehe ich.", "SMPTE ST 2110 und AES67 laufen 24/7.", "SMPTE ST 2110 und AES67 laufen 24/7.",
                "11 Leute warten.", "Elf Leute warten.", "In den 80er Jahren.", "In den achtziger Jahren.", "50 % und 101 Tage", "Fünfzig Prozent und einhunderteins Tage", "Ruf 0176 123 an.", "Ruf 0176 einhundertdreiundzwanzig an.",
                "10-15 Minuten", "Zehn bis fünfzehn Minuten", "Er ist 5-jährig.", "Er ist fünfjährig.", "2.000.000 Menschen", "Zwei Millionen Menschen", "Ein Raum mit 20 m².", "Ein Raum mit zwanzig Quadratmeter.", "Version 3.2", "Version 3.2", "Kapitel 1", "Kapitel eins", "im 21. Jahrhundert", "im einundzwanzigsten Jahrhundert"
            };
            var l = new List<string>(); for (int i = 0; i < d.Length; i += 2) { string y = Yaz(d[i]); if (y != d[i + 1]) l.Add(d[i] + " → " + y); } return string.Join(" | ", l.ToArray());
        }
    }
}
