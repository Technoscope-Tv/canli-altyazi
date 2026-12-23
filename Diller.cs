// Technoscope Canlı Altyazı · dil listesi ve aramalı dil kutusu
// by Kamil Özgen · Technoscope — MIT License
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Technoscope
{
    class DilBilgi
    {
        public string Kod, Tr, En, De, Oz;
        public string Ad { get { return Dil.T(Tr, En, De); } }
    }

    // Whisper'ın tanıdığı diller. Kod Whisper'ın dil kodudur.
    static class Diller
    {
        public static readonly string[] Sabit = { "en", "de", "tr" };
        // Gerçek insan konuşmasıyla denenmiş diller; ötekilerin yanında "denenmedi" yazar
        public static readonly HashSet<string> Denenen = new HashSet<string> { "en", "de", "tr", "fr", "es", "it", "pt", "nl", "pl", "ru", "uk", "ar", "ja", "zh" };

        static readonly DilBilgi[] hepsi = @"en|İngilizce|English|Englisch|English
de|Almanca|German|Deutsch|Deutsch
tr|Türkçe|Turkish|Türkisch|Türkçe
fr|Fransızca|French|Französisch|Français
es|İspanyolca|Spanish|Spanisch|Español
it|İtalyanca|Italian|Italienisch|Italiano
pt|Portekizce|Portuguese|Portugiesisch|Português
nl|Hollandaca|Dutch|Niederländisch|Nederlands
pl|Lehçe|Polish|Polnisch|Polski
ru|Rusça|Russian|Russisch|Русский
uk|Ukraynaca|Ukrainian|Ukrainisch|Українська
ar|Arapça|Arabic|Arabisch|العربية
zh|Çince|Chinese|Chinesisch|中文
ja|Japonca|Japanese|Japanisch|日本語
ko|Korece|Korean|Koreanisch|한국어
af|Afrikaanca|Afrikaans|Afrikaans|Afrikaans
am|Amharca|Amharic|Amharisch|አማርኛ
as|Assamca|Assamese|Assamesisch|অসমীয়া
az|Azerbaycanca|Azerbaijani|Aserbaidschanisch|Azərbaycanca
ba|Başkurtça|Bashkir|Baschkirisch|Башҡортса
be|Belarusça|Belarusian|Belarussisch|Беларуская
bg|Bulgarca|Bulgarian|Bulgarisch|Български
bn|Bengalce|Bengali|Bengalisch|বাংলা
bo|Tibetçe|Tibetan|Tibetisch|བོད་སྐད་
br|Bretonca|Breton|Bretonisch|Brezhoneg
bs|Boşnakça|Bosnian|Bosnisch|Bosanski
ca|Katalanca|Catalan|Katalanisch|Català
cs|Çekçe|Czech|Tschechisch|Čeština
cy|Galce|Welsh|Walisisch|Cymraeg
da|Danca|Danish|Dänisch|Dansk
el|Yunanca|Greek|Griechisch|Ελληνικά
et|Estonca|Estonian|Estnisch|Eesti
eu|Baskça|Basque|Baskisch|Euskara
fa|Farsça|Persian|Persisch|فارسی
fi|Fince|Finnish|Finnisch|Suomi
fo|Faroece|Faroese|Färöisch|Føroyskt
gl|Galiçyaca|Galician|Galicisch|Galego
gu|Guceratça|Gujarati|Gujarati|ગુજરાતી
ha|Hausaca|Hausa|Hausa|Hausa
haw|Hawaii dili|Hawaiian|Hawaiisch|ʻŌlelo Hawaiʻi
he|İbranice|Hebrew|Hebräisch|עברית
hi|Hintçe|Hindi|Hindi|हिन्दी
hr|Hırvatça|Croatian|Kroatisch|Hrvatski
ht|Haiti Kreyolu|Haitian Creole|Haitianisch|Kreyòl ayisyen
hu|Macarca|Hungarian|Ungarisch|Magyar
hy|Ermenice|Armenian|Armenisch|Հայերեն
id|Endonezce|Indonesian|Indonesisch|Bahasa Indonesia
is|İzlandaca|Icelandic|Isländisch|Íslenska
jw|Cavaca|Javanese|Javanisch|Basa Jawa
ka|Gürcüce|Georgian|Georgisch|ქართული
kk|Kazakça|Kazakh|Kasachisch|Қазақша
km|Kmerce|Khmer|Khmer|ខ្មែរ
kn|Kannada|Kannada|Kannada|ಕನ್ನಡ
la|Latince|Latin|Latein|Latina
lb|Lüksemburgca|Luxembourgish|Luxemburgisch|Lëtzebuergesch
ln|Lingala|Lingala|Lingala|Lingála
lo|Laoca|Lao|Laotisch|ລາວ
lt|Litvanca|Lithuanian|Litauisch|Lietuvių
lv|Letonca|Latvian|Lettisch|Latviešu
mg|Malgaşça|Malagasy|Madagassisch|Malagasy
mi|Maori dili|Maori|Maori|Māori
mk|Makedonca|Macedonian|Mazedonisch|Македонски
ml|Malayalam|Malayalam|Malayalam|മലയാളം
mn|Moğolca|Mongolian|Mongolisch|Монгол
mr|Marathi|Marathi|Marathi|मराठी
ms|Malayca|Malay|Malaiisch|Bahasa Melayu
mt|Maltaca|Maltese|Maltesisch|Malti
my|Birmanca|Burmese|Birmanisch|မြန်မာ
ne|Nepalce|Nepali|Nepalesisch|नेपाली
nn|Norveççe (Nynorsk)|Norwegian Nynorsk|Norwegisch (Nynorsk)|Nynorsk
no|Norveççe|Norwegian|Norwegisch|Norsk
oc|Oksitanca|Occitan|Okzitanisch|Occitan
pa|Pencapça|Punjabi|Punjabi|ਪੰਜਾਬੀ
ps|Peştuca|Pashto|Paschtu|پښتو
ro|Romence|Romanian|Rumänisch|Română
sa|Sanskritçe|Sanskrit|Sanskrit|संस्कृतम्
sd|Sintçe|Sindhi|Sindhi|سنڌي
si|Seylanca|Sinhala|Singhalesisch|සිංහල
sk|Slovakça|Slovak|Slowakisch|Slovenčina
sl|Slovence|Slovenian|Slowenisch|Slovenščina
sn|Şonaca|Shona|Shona|ChiShona
so|Somalice|Somali|Somali|Soomaali
sq|Arnavutça|Albanian|Albanisch|Shqip
sr|Sırpça|Serbian|Serbisch|Српски
su|Sundaca|Sundanese|Sundanesisch|Basa Sunda
sv|İsveççe|Swedish|Schwedisch|Svenska
sw|Svahili|Swahili|Swahili|Kiswahili
ta|Tamilce|Tamil|Tamil|தமிழ்
te|Telugu|Telugu|Telugu|తెలుగు
tg|Tacikçe|Tajik|Tadschikisch|Тоҷикӣ
th|Tayca|Thai|Thailändisch|ไทย
tk|Türkmence|Turkmen|Turkmenisch|Türkmençe
tl|Tagalog|Tagalog|Tagalog|Tagalog
tt|Tatarca|Tatar|Tatarisch|Татарча
ur|Urduca|Urdu|Urdu|اردو
uz|Özbekçe|Uzbek|Usbekisch|Oʻzbekcha
vi|Vietnamca|Vietnamese|Vietnamesisch|Tiếng Việt
yi|Yidiş|Yiddish|Jiddisch|ייִדיש
yo|Yorubaca|Yoruba|Yoruba|Yorùbá
yue|Kantonca|Cantonese|Kantonesisch|粵語".Replace("\r", "").Split('\n').Select(s => s.Split('|')).Select(a => new DilBilgi { Kod = a[0], Tr = a[1], En = a[2], De = a[3], Oz = a[4] }).ToArray();

        public static IEnumerable<DilBilgi> Hepsi { get { return hepsi; } }
        public static DilBilgi Bul(string kod) { return hepsi.FirstOrDefault(d => d.Kod == kod); }
        public static string Ad(string kod) { var d = Bul(kod); return d == null ? kod : d.Ad; }
        public static string Ingilizce(string kod) { var d = Bul(kod); return d == null ? "English" : d.En; }

        // Büyük/küçük harf, i/ı ve aksan farkı aranırken önemsizdir
        internal static string Duz(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in (s ?? "").Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i').Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(char.ToLowerInvariant(c));
            return sb.ToString().Trim();
        }

        // Boş aramada yaygın diller önce gelir. Tek harfte yalnız ekrandaki ada bakılır ("i" yazınca Endonezce, "Indonesian" diye çıkmasın).
        public static List<DilBilgi> Ara(string yazi)
        {
            string q = Duz(yazi);
            var l = hepsi.Where(d => !Sabit.Contains(d.Kod));
            var sira = StringComparer.Create(Dil.Kultur, true);
            if (q == "") return l.Take(12).Concat(l.Skip(12).OrderBy(d => d.Ad, sira)).ToList();
            var bas = l.Where(d => Duz(d.Ad).StartsWith(q, StringComparison.Ordinal)).OrderBy(d => d.Ad, sira).ToList();
            if (q.Length > 1) bas.AddRange(l.Where(d => new[] { d.Tr, d.En, d.De, d.Oz }.Any(a => Duz(a).StartsWith(q, StringComparison.Ordinal))).OrderBy(d => d.Ad, sira));
            return bas.Distinct().ToList();
        }
    }

    // Üç sabit dil + son seçilen dil + "Diğer diller…" (yazdıkça süzen arama)
    class DilKutusu : ComboBox
    {
        class Oge { public string Kod, Yazi; public override string ToString() { return Yazi; } }
        string secili = "en", ek; bool kur; Form arama;
        public event Action Degisti;

        public DilKutusu() { DropDownStyle = ComboBoxStyle.DropDownList; Doldur(); }

        public string Kod
        {
            get { return secili; }
            set { if (Diller.Bul(value) == null) return; if (!Diller.Sabit.Contains(value)) ek = value; bool d = secili != value; secili = value; Doldur(); if (d && Degisti != null) Degisti(); }
        }
        public string Ek { get { return ek ?? ""; } set { if (Diller.Bul(value) != null && !Diller.Sabit.Contains(value)) { ek = value; Doldur(); } } }
        public string[] Kisa { get { return ek == null ? Diller.Sabit : Diller.Sabit.Concat(new[] { ek }).ToArray(); } }

        void Doldur()
        {
            kur = true;
            Items.Clear();
            foreach (var k in Kisa) Items.Add(new Oge { Kod = k, Yazi = Yazi(Diller.Bul(k)) });
            Items.Add(new Oge { Yazi = Dil.T("Diğer diller…", "Other languages…", "Weitere Sprachen…") });
            SelectedIndex = Math.Max(0, Array.IndexOf(Kisa, secili));
            kur = false;
        }

        static string Yazi(DilBilgi d) { return d.Ad + (Diller.Denenen.Contains(d.Kod) ? "" : "  ·  " + Dil.T("denenmedi", "untested", "ungetestet")); }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            if (kur || SelectedItem == null) return;
            string k = ((Oge)SelectedItem).Kod;
            if (k != null) { Kod = k; return; }
            kur = true; SelectedIndex = Math.Max(0, Array.IndexOf(Kisa, secili)); kur = false;
            if (IsHandleCreated) BeginInvoke((Action)AramaAc);
        }

        internal void AramaAc()
        {
            if (arama != null) return;
            var f = arama = new Form { FormBorderStyle = FormBorderStyle.None, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Font = Font, KeyPreview = true, Text = Dil.T("Dil ara", "Find a language", "Sprache suchen") };
            var kutu = new TextBox { Dock = DockStyle.Top };
            var liste = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };
            var ipucu = new Label { Dock = DockStyle.Bottom, Text = Dil.T("Yazdıkça süzülür · Enter: seç · Esc: vazgeç", "Type to filter · Enter: choose · Esc: cancel", "Tippen filtert · Enter: wählen · Esc: abbrechen"), Height = Font.Height + 6, TextAlign = ContentAlignment.MiddleLeft };
            f.Padding = new Padding(1); f.Controls.Add(liste); f.Controls.Add(ipucu); f.Controls.Add(kutu);
            Action suz = () =>
            {
                liste.BeginUpdate(); liste.Items.Clear();
                foreach (var d in Diller.Ara(kutu.Text)) liste.Items.Add(new Oge { Kod = d.Kod, Yazi = Yazi(d) + (d.Oz == d.Ad ? "" : "   " + d.Oz) });
                if (liste.Items.Count > 0) liste.SelectedIndex = 0;
                liste.EndUpdate();
            };
            Action sec = () => { var o = liste.SelectedItem as Oge; if (o == null) return; f.Close(); Kod = o.Kod; };
            kutu.TextChanged += (o, e) => suz();
            f.KeyDown += (o, e) =>
            {
                if (e.KeyCode == Keys.Escape) { e.SuppressKeyPress = true; f.Close(); }
                else if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; sec(); }
                else if ((e.KeyCode == Keys.Down || e.KeyCode == Keys.Up) && kutu.Focused && liste.Items.Count > 0)
                { e.SuppressKeyPress = true; liste.SelectedIndex = Math.Max(0, Math.Min(liste.Items.Count - 1, liste.SelectedIndex + (e.KeyCode == Keys.Down ? 1 : -1))); }
            };
            liste.MouseClick += (o, e) => { if (liste.IndexFromPoint(e.Location) >= 0) sec(); };
            f.Deactivate += (o, e) => { if (!f.IsDisposed) f.Close(); };
            f.FormClosed += (o, e) => { arama = null; f.Dispose(); };
            suz(); Tema.Uygula(f);
            var yer = PointToScreen(new Point(0, Height)); var ekran = Screen.FromControl(this).WorkingArea; int boy = Font.Height * 14;
            f.Bounds = new Rectangle(yer.X, yer.Y + boy > ekran.Bottom ? yer.Y - Height - boy : yer.Y, Math.Max(Width, Font.Height * 18), boy);
            f.Show(FindForm()); kutu.Focus();
        }
        internal Form Arama { get { return arama; } }
    }
}
