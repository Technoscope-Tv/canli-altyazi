// Technoscope Canlı Altyazı · isteğe bağlı internetli çeviri
// by Kamil Özgen · Technoscope — MIT License
// Yalnız kullanıcı seçerse çalışır. Ses hiçbir zaman gönderilmez; bu bilgisayarda tanınan cümlenin metni gönderilir.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Technoscope
{
    // Hizmetin döndürdüğü anlaşılır hata. Kalici: anahtar / kota sorunu, yeniden denemek işe yaramaz
    class ServisHatasi : Exception { public bool Kalici; public int Kod; public ServisHatasi(string s, bool kalici) : base(s) { Kalici = kalici; } }

    class InternetCeviri
    {
        public const int Yok = 0, DeepL = 1, Gemini = 2;
        public static readonly string[] Adlar = { "", "DeepL", "Google Gemini" };
        public static readonly string[] AnahtarSayfasi = { "", "https://www.deepl.com/pro-api", "https://aistudio.google.com/apikey" };
        const string GeminiModel = "gemini-3.5-flash-lite";

        public readonly int Tur; readonly string anahtar;
        public string DeepLAdres, GeminiAdres = "https://generativelanguage.googleapis.com"; // denemede sahte sunucu
        DateTime bekle = DateTime.MinValue; int ustUste, grup; volatile bool durdu, calisti; public volatile string Sorun = "";
        static readonly JavaScriptSerializer js = new JavaScriptSerializer();

        public InternetCeviri(int tur, string anahtar) { Tur = tur; this.anahtar = (anahtar ?? "").Trim(); DeepLAdres = DeepLYeri(this.anahtar); }
        public string Ad { get { return Adlar[Tur]; } }
        public static string DeepLYeri(string a) { return a.EndsWith(":fx") ? "https://api-free.deepl.com" : "https://api.deepl.com"; }

        // Çeviri olmazsa null döner; altyazı kesilmesin diye bu bilgisayardaki model kullanılır
        public string Dene(string metin, IList<Satir> onceki, string kaynak, string hedef, string yonerge)
        {
            if (durdu || DateTime.UtcNow < bekle) return null;
            // Video durunca bağlantı boşta kalır ve karşı taraf onu kapatır; ilk istek o ölü bağlantıya gidebilir.
            // Bu yüzden tek hatada yerel çeviriye geçilmez, yeni bağlantıyla yeniden denenir
            var sa = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; ; i++)
            {
                try
                {
                    string s = Cevir(metin, onceki, kaynak, hedef, yonerge, i == 0 ? 3000 : 4000); if (s == "") return null;
                    Sorun = ""; calisti = true; ustUste = 0; return s;
                }
                catch (ServisHatasi x)
                {
                    bool kalici = x.Kalici && !(calisti && x.Kod == 403); // az önce çalışan anahtar bir anda geçersiz olmaz
                    if (!kalici && i < 3 && sa.ElapsedMilliseconds < 4000) { Interlocked.Increment(ref grup); Thread.Sleep(x.Kod == 0 ? 50 : 400 << i); continue; }
                    Sorun = x.Message; if (kalici) durdu = true; else bekle = DateTime.UtcNow.AddSeconds(Math.Min(20, 2 << Math.Min(4, ustUste++)));
                    return null;
                }
            }
        }

        public string Cevir(string metin, IList<Satir> onceki, string kaynak, string hedef, string yonerge, int ms)
        {
            if (anahtar == "") throw new ServisHatasi(Dil.T("anahtar girilmemiş", "no key entered", "kein Schlüssel eingegeben"), true);
            return MetinIsi.TekSatir(Tur == DeepL ? DeepLCevir(metin, onceki, kaynak, hedef, ms) : GeminiCevir(metin, onceki, yonerge, ms));
        }

        // DeepL'de hedef olarak İngilizce ve Portekizcenin türü de yazılır; Norveççe "NB"dir
        internal static string DeepLKodu(string kod, bool hedef)
        {
            if (kod == "no" || kod == "nn") return "NB";
            if (hedef && kod == "en") return "EN-US"; if (hedef && kod == "pt") return "PT-PT";
            return kod.ToUpperInvariant();
        }

        string DeepLCevir(string metin, IList<Satir> onceki, string kaynak, string hedef, int ms)
        {
            var g = new Dictionary<string, object> { { "text", new[] { metin } }, { "source_lang", DeepLKodu(kaynak, false) }, { "target_lang", DeepLKodu(hedef, true) } };
            if (onceki.Count > 0) g["context"] = string.Join(" ", onceki.Select(o => o.Kaynak).ToArray()); // bağlam kotadan düşmez
            var b = new Dictionary<string, string> { { "Authorization", "DeepL-Auth-Key " + anahtar } };
            string j;
            try { j = Gonder(DeepLAdres + "/v2/translate", b, js.Serialize(g), ms); }
            catch (ServisHatasi x)
            {
                // Anahtarın hangi adrese ait olduğu her zaman yazısından anlaşılmaz
                if (calisti || !x.Kalici || x.Kod != 403 || !DeepLAdres.Contains(".deepl.com")) throw;
                DeepLAdres = DeepLAdres.Contains("api-free") ? "https://api.deepl.com" : "https://api-free.deepl.com";
                j = Gonder(DeepLAdres + "/v2/translate", b, js.Serialize(g), ms);
            }
            return DeepLOku(j);
        }
        internal static string DeepLOku(string j) { return Yol(js.DeserializeObject(j), "translations", 0, "text") as string ?? ""; }

        string GeminiCevir(string metin, IList<Satir> onceki, string yonerge, int ms)
        {
            var tur = new List<object>(); Action<string, string> ekle = (rol, s) => tur.Add(new { role = rol, parts = new[] { new { text = s } } });
            foreach (var o in onceki) { ekle("user", "<text>" + o.Kaynak + "</text>"); ekle("model", o.Turkce); }
            ekle("user", "<text>" + metin + "</text>");
            string g = js.Serialize(new { system_instruction = new { parts = new[] { new { text = yonerge } } }, contents = tur, generationConfig = new { maxOutputTokens = 1000, thinkingConfig = new { thinkingLevel = "minimal" } } });
            GeminiBugun(1);
            return GeminiOku(Gonder(GeminiAdres + "/v1beta/models/" + GeminiModel + ":generateContent", new Dictionary<string, string> { { "x-goog-api-key", anahtar } }, g, ms));
        }
        internal static string GeminiOku(string j)
        {
            var p = Yol(js.DeserializeObject(j), "candidates", 0, "content", "parts") as IEnumerable; if (p == null) return "";
            var sb = new StringBuilder(); foreach (var x in p) if (!true.Equals(Yol(x, "thought"))) sb.Append(Yol(x, "text") as string);
            return sb.ToString();
        }

        // Bağlantı ve anahtar denetimi: çeviri hakkı harcamaz. DeepL'de kalan karakteri, Gemini'de bugünkü istek sayısını döndürür
        public string Yokla(int ms)
        {
            if (anahtar == "") throw new ServisHatasi(Dil.T("anahtar girilmemiş", "no key entered", "kein Schlüssel eingegeben"), true);
            if (Tur == Gemini)
            {
                Gonder(GeminiAdres + "/v1beta/models/" + GeminiModel, new Dictionary<string, string> { { "x-goog-api-key", anahtar } }, null, ms);
                return GeminiBugun().ToString("N0", Dil.Kultur) + Dil.T(" istek", " requests", " Anfragen");
            }
            string h = Hak(ms); int i = h.IndexOf(": ", StringComparison.Ordinal); if (i < 0) return "";
            h = h.Substring(i + 2); int j = h.IndexOf(" / ", StringComparison.Ordinal); if (j < 0) j = h.IndexOf(' '); return j < 0 ? h : h.Substring(0, j);
        }

        // Kalan hak. DeepL bunu bildirir; Google bildirmez, yalnız bu programın gönderdiği istekler sayılabilir
        public string Hak(int ms)
        {
            if (Tur == Gemini) return Dil.T("Bu programdan bugün gönderilen istek: ", "Requests sent by this program today: ", "Heute gesendete Anfragen: ") + GeminiBugun().ToString("N0", Dil.Kultur) + Dil.T(". Kalan hak yalnız Google'ın sayfasında yazar.", ". Only Google's page shows what is left.", ". Den Rest zeigt nur die Seite von Google.");
            var b = new Dictionary<string, string> { { "Authorization", "DeepL-Auth-Key " + anahtar } };
            try { return HakOku(Gonder(DeepLAdres + "/v2/usage", b, null, ms)); }
            catch (ServisHatasi x)
            {
                if (x.Kod != 403 || !DeepLAdres.Contains(".deepl.com")) throw;
                return HakOku(Gonder((DeepLAdres.Contains("api-free") ? "https://api.deepl.com" : "https://api-free.deepl.com") + "/v2/usage", b, null, ms));
            }
        }
        internal static string HakOku(string j)
        {
            var o = js.DeserializeObject(j); Func<string, long> al = a => { var v = Yol(o, a); return v == null ? -1 : Convert.ToInt64(v); };
            long n = al("character_count"), s = al("character_limit"), an = al("api_key_character_count"), sinir = al("api_key_character_limit"); if (n < 0 || s < 0) return "";
            if (an >= 0 && sinir >= 0 && sinir - an < s - n) { n = an; s = sinir; } // anahtarın kendi sınırı daha önce dolacaksa o geçerlidir
            if (s >= 1000000000000) return Dil.T("Kullanılan: ", "Used: ", "Verbraucht: ") + n.ToString("N0", Dil.Kultur) + Dil.T(" karakter, sınır yok", " characters, no limit", " Zeichen, kein Limit");
            return Dil.T("Kalan hak: ", "Remaining: ", "Verbleibend: ") + Math.Max(0, s - n).ToString("N0", Dil.Kultur) + " / " + s.ToString("N0", Dil.Kultur) + Dil.T(" karakter", " characters", " Zeichen");
        }

        // Google günü Pasifik saatiyle gece yarısı başlatır
        public static string SayacDosyasi; static readonly object sayacKilit = new object(); static string sayacGun = ""; static int sayac;
        static string PasifikGun()
        {
            foreach (var ad in new[] { "Pacific Standard Time", "America/Los_Angeles" }) try { return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, ad).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture); } catch { }
            return DateTime.UtcNow.AddHours(-8).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }
        static int GeminiBugun(int ekle = 0)
        {
            lock (sayacKilit)
            {
                if (sayacGun == "" && SayacDosyasi != null) try { var p = File.ReadAllText(SayacDosyasi).Split('|'); sayac = int.Parse(p[1]); sayacGun = p[0]; } catch { }
                string g = PasifikGun(); if (g != sayacGun) { sayacGun = g; sayac = 0; }
                if (ekle != 0) { sayac += ekle; if (SayacDosyasi != null) try { File.WriteAllText(SayacDosyasi, g + "|" + sayac); } catch { } }
                return sayac;
            }
        }

        static object Yol(object o, params object[] yol)
        {
            foreach (var y in yol)
            {
                var d = o as Dictionary<string, object>; var l = o as object[];
                if (y is string && d != null) { if (!d.TryGetValue((string)y, out o)) return null; }
                else if (y is int && l != null && l.Length > (int)y) o = l[(int)y];
                else return null;
            }
            return o;
        }

        int son; // son HTTP durumu
        string Gonder(string adres, Dictionary<string, string> baslik, string govde, int ms)
        {
            son = 0;
            try
            {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
                var r = (HttpWebRequest)WebRequest.Create(adres); r.Method = govde == null ? "GET" : "POST"; if (govde != null) r.ContentType = "application/json"; r.Timeout = ms; r.ReadWriteTimeout = ms; r.ServicePoint.Expect100Continue = false;
                r.ServicePoint.MaxIdleTime = 10000; r.ConnectionGroupName = "c" + grup; // boşta kalan bağlantı yeniden kullanılmaz; hatadan sonra yenisi açılır
                if (r.Proxy != null) r.Proxy.Credentials = CredentialCache.DefaultCredentials;
                foreach (var b in baslik) r.Headers[b.Key] = b.Value;
                if (govde != null) { var v = Encoding.UTF8.GetBytes(govde); using (var s = r.GetRequestStream()) s.Write(v, 0, v.Length); }
                using (var y = r.GetResponse()) using (var s = new StreamReader(y.GetResponseStream(), Encoding.UTF8)) return s.ReadToEnd();
            }
            catch (WebException x)
            {
                var y = x.Response as HttpWebResponse; string ic = "";
                if (y != null) { son = (int)y.StatusCode; try { using (var s = new StreamReader(y.GetResponseStream(), Encoding.UTF8)) ic = s.ReadToEnd(); } catch { } y.Close(); }
                var h = Hata(son, ic, x.Message); h.Kod = son; throw h;
            }
            catch (IOException x) { throw new ServisHatasi(x.Message, false); }
        }

        internal static ServisHatasi Hata(int kod, string govde, string yedek)
        {
            if (kod == 401 || kod == 403 || kod == 400 && govde.Contains("API_KEY_INVALID") || kod == 400 && govde.Contains("API key not valid"))
                return new ServisHatasi(Dil.T("anahtar kabul edilmedi", "the key was not accepted", "der Schlüssel wurde nicht akzeptiert"), true);
            if (kod == 456) return new ServisHatasi(Dil.T("karakter hakkı bitti", "the character quota is used up", "das Zeichenkontingent ist aufgebraucht"), true);
            if (kod == 429 || kod == 529) return new ServisHatasi(Dil.T("hizmetin sınırına ulaşıldı", "the limit of the service was reached", "das Limit des Dienstes ist erreicht"), false);
            if (kod == 0) return new ServisHatasi(Dil.T("bağlantı yok", "no connection", "keine Verbindung") + " (" + yedek + ")", false);
            string m = ""; try { var o = js.DeserializeObject(govde); m = Yol(o, "message") as string ?? Yol(o, "error", "message") as string ?? ""; } catch { }
            return new ServisHatasi("HTTP " + kod + (m == "" ? "" : ": " + (m.Length > 120 ? m.Substring(0, 120) + "…" : m)), kod >= 400 && kod < 500 && kod != 400 && kod != 408);
        }

        // Anahtarlar Windows hesabına bağlı şifreyle saklanır; ayar kayıtlarına ve ayar dosyasına yazılmaz
        static string AnahtarDosyasi { get { return Path.Combine(Path.GetDirectoryName(AnaForm.AyarDosyasi), "CanliAltyazi-Anahtar.txt"); } }
        public static string[] AnahtarOku()
        {
            var a = new[] { "", "", "" };
            try { foreach (var s in File.ReadAllLines(AnahtarDosyasi)) { var p = s.Split('|'); int n = int.Parse(p[0]); a[n] = Coz(p[1]); } } catch { }
            return a;
        }
        public static void AnahtarYaz(string[] a)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(AnahtarDosyasi));
            File.WriteAllLines(AnahtarDosyasi, Enumerable.Range(1, 2).Where(i => a[i] != "").Select(i => i + "|" + Sifrele(a[i])).ToArray());
        }
        internal static string Sifrele(string s) { return Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(s), null, DataProtectionScope.CurrentUser)); }
        internal static string Coz(string s) { return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(s), null, DataProtectionScope.CurrentUser)); }
    }

    // Genel sekmesindeki "Çeviri nerede yapılsın" bölümü
    partial class AnaForm
    {
        ComboBox cmbServis; TextBox txtAnahtar; Button btnAnahtarDene; LinkLabel lnkAnahtar, lnkHak; Label lblServis, lblHak, lblTanitim; string[] anahtarlar = { "", "", "" };
        int Servis { get { return cmbServis == null ? 0 : Math.Max(0, cmbServis.SelectedIndex); } }

        void ServisKur(Panel p, int x, int y)
        {
            if (!Demo) { anahtarlar = InternetCeviri.AnahtarOku(); InternetCeviri.SayacDosyasi = Path.Combine(Path.GetDirectoryName(AyarDosyasi), "CanliAltyazi-Gemini.txt"); }
            p.Controls.Add(Et(Dil.T("Çeviri nerede", "Where to translate", "Wo übersetzen"), 12, y + 3));
            cmbServis = new ComboBox { Location = new Point(x, y), Size = new Size(320, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbServis.Items.AddRange(new object[] { Dil.T("Bu bilgisayarda · internetsiz", "On this computer · offline", "Auf diesem Computer · offline"), Dil.T("DeepL · internet", "DeepL · internet", "DeepL · Internet"), Dil.T("Google Gemini · internet", "Google Gemini · internet", "Google Gemini · Internet") });
            txtAnahtar = new TextBox { Location = new Point(x + 330, y), Size = new Size(240, 26), UseSystemPasswordChar = true };
            btnAnahtarDene = new Button { Text = Dil.T("Dene", "Test", "Testen"), Location = new Point(x + 578, y - 1), Size = new Size(80, 28), FlatStyle = FlatStyle.System };
            lnkAnahtar = new LinkLabel { Text = Dil.T("Anahtar al", "Get a key", "Schlüssel holen"), Location = new Point(x + 666, y + 4), AutoSize = true, LinkColor = Tema.Koyu ? AcikMavi : Tema.Mavi };
            lblServis = new Label { Location = new Point(x, y + 32), Size = new Size(752, 40), Tag = "sabit" };
            lblHak = new Label { Location = new Point(x, y + 74), AutoSize = true };
            lnkHak = new LinkLabel { Text = Dil.T("Sayfayı aç", "Open the page", "Seite öffnen"), Location = new Point(x, y + 74), AutoSize = true, Visible = false, LinkColor = Tema.Koyu ? AcikMavi : Tema.Mavi };
            lnkHak.LinkClicked += (o, e) => { try { System.Diagnostics.Process.Start("https://aistudio.google.com/rate-limit"); } catch { } };
            p.Controls.Add(lblHak); p.Controls.Add(lnkHak);
            // Yalnız bu bölüm ekrandayken sorulur; anahtar yazılırken her harfte sorulmaz
            var tHak = new System.Windows.Forms.Timer { Interval = 1000, Enabled = !Demo }; tHak.Tick += (o, e) => { if (p.Visible && Visible && WindowState != FormWindowState.Minimized) HakTik(); }; Disposed += (o, e) => tHak.Dispose();
            new ToolTip().SetToolTip(txtAnahtar, Dil.T("Hizmetin verdiği anahtar. Bu bilgisayarda şifreli saklanır.", "The key from the service. Stored encrypted on this computer.", "Der Schlüssel des Dienstes. Wird verschlüsselt auf diesem Computer gespeichert."));
            cmbServis.SelectedIndex = 0;
            cmbServis.SelectedIndexChanged += (o, e) => { ServisGoster(); ServisUygula(); if (!yukleniyor) AyarDegisti(); };
            txtAnahtar.TextChanged += (o, e) => { if (servisYaziyor || Servis == 0) return; anahtarlar[Servis] = txtAnahtar.Text.Trim(); try { if (!Demo) InternetCeviri.AnahtarYaz(anahtarlar); } catch (Exception x2) { ServisYaz(x2.Message, true); } ServisUygula(); };
            btnAnahtarDene.Click += (o, e) => AnahtarDene();
            lnkAnahtar.LinkClicked += (o, e) => { try { System.Diagnostics.Process.Start(InternetCeviri.AnahtarSayfasi[Servis]); } catch { } };
            p.Controls.AddRange(new Control[] { cmbServis, txtAnahtar, btnAnahtarDene, lnkAnahtar, lblServis }); ServisGoster();
        }

        string hakAnahtar = ""; DateTime hakZaman; bool hakSoruluyor;
        void HakTik()
        {
            string a = Servis == 0 ? "" : Servis + "|" + anahtarlar[Servis];
            if (a != hakAnahtar) { hakAnahtar = a; hakZaman = DateTime.UtcNow.AddSeconds(Servis == InternetCeviri.DeepL ? 1 : 0); HakYaz(""); }
            if (hakSoruluyor || Servis == 0 || anahtarlar[Servis] == "" || DateTime.UtcNow < hakZaman) return;
            var s = YeniServis(); hakSoruluyor = true; hakZaman = DateTime.UtcNow.AddSeconds(Servis == InternetCeviri.Gemini ? 2 : 30);
            new Thread(() =>
            {
                string y; try { y = s.Hak(8000); } catch (Exception x) { y = Dil.T("Kalan hak alınamadı: ", "Could not get the remaining quota: ", "Restkontingent nicht abrufbar: ") + x.Message; }
                hakSoruluyor = false; Ui(() => { if (a == hakAnahtar) HakYaz(y); });
            }) { IsBackground = true }.Start();
        }
        void HakYaz(string s) { if (lblHak.Text != s) lblHak.Text = s; lnkHak.Visible = s != "" && Servis == InternetCeviri.Gemini; lnkHak.Left = lblHak.Right + 6; }

        bool servisYaziyor;
        void ServisGoster()
        {
            if (lblTanitim != null) lblTanitim.Text = Dil.T("Konuşmayı seçtiğin dilde altyazıya çevirir", "Turns speech into subtitles in your language", "Macht aus Sprache Untertitel in Ihrer Sprache") + (Servis == 0 ? Dil.T(" · internetsiz", " · offline", " · offline") : Dil.T(" · çeviri: ", " · translation: ", " · Übersetzung: ") + InternetCeviri.Adlar[Servis]);
            bool var = Servis != 0; txtAnahtar.Visible = btnAnahtarDene.Visible = lnkAnahtar.Visible = var;
            servisYaziyor = true; txtAnahtar.Text = anahtarlar[Servis]; servisYaziyor = false;
            if (!var) ServisYaz(Dil.T("Ses ve metin bu bilgisayardan çıkmaz.", "Sound and text stay on this computer.", "Ton und Text bleiben auf diesem Computer."), false);
            else ServisYaz(Dil.T("Konuşmanın metni internetteki " + InternetCeviri.Adlar[Servis] + " hizmetine gönderilir, ses gönderilmez. Gizli toplantılarda kullanmayın. Bağlantı yoksa ya da hak biterse çeviri bu bilgisayarda sürer.",
                "The text of the speech is sent to " + InternetCeviri.Adlar[Servis] + ", the sound is not. Do not use it for confidential meetings. Without a connection or quota, translation continues on this computer.",
                "Der Text der Rede wird an " + InternetCeviri.Adlar[Servis] + " gesendet, der Ton nicht. Nicht für vertrauliche Besprechungen verwenden. Ohne Verbindung oder Kontingent wird auf diesem Computer übersetzt."), true);
        }
        void ServisYaz(string s, bool uyari) { lblServis.Text = s; lblServis.ForeColor = uyari ? (Tema.Koyu ? Color.FromArgb(255, 190, 90) : Color.FromArgb(170, 90, 0)) : Tema.Ikincil; }

        void ServisUygula() { var h = hat; if (h != null) h.C.Internet = YeniServis(); }
        InternetCeviri YeniServis() { return Servis == 0 ? null : new InternetCeviri(Servis, anahtarlar[Servis]); }

        void AnahtarDene()
        {
            var s = YeniServis(); if (s == null) return; int t = Servis; btnAnahtarDene.Enabled = false;
            string k = cmbKaynak.Kod == cmbHedef.Kod ? "en" : cmbKaynak.Kod, h = cmbHedef.Kod == k ? "tr" : cmbHedef.Kod;
            new System.Threading.Thread(() =>
            {
                string sonuc; bool ok = false; var sa = System.Diagnostics.Stopwatch.StartNew();
                try { sonuc = s.Cevir(k == "de" ? "Guten Morgen, schön, dass ihr da seid." : "Good morning, it's great to have you here.", new Satir[0], k == "de" ? "de" : "en", h == "en" && k != "de" ? "tr" : h, new Ceviri().Sistem(k == "de" ? "de" : "en", h == "en" && k != "de" ? "tr" : h), 10000); ok = sonuc != ""; if (!ok) sonuc = Dil.T("boş yanıt", "empty answer", "leere Antwort"); }
                catch (Exception x) { sonuc = x.Message; }
                double sn = sa.Elapsed.TotalSeconds;
                Ui(() => { btnAnahtarDene.Enabled = true; if (Servis != t) return; ServisYaz(ok ? "✓ " + Dil.T("Çalışıyor", "It works", "Funktioniert") + " (" + sn.ToString("0.0", Dil.Kultur) + " s): " + sonuc : "✕ " + sonuc, !ok); if (ok) ServisUygula(); });
            }) { IsBackground = true }.Start();
        }

        // ---- Stream Deck: çeviri yeri ve bağlantı durumu ----
        string deckDurum = "", deckBilgi = "", deckAnahtar = ""; bool deckSoruluyor;
        string DeckAnahtar { get { return Servis == 0 ? "" : Servis + "|" + anahtarlar[Servis]; } }

        // "yok": internetsiz, "": henüz denetlenmedi, "denetleniyor", "bagli", "hata", "anahtarsiz"
        string DeckDurumu()
        {
            if (Servis == 0) return "yok";
            if (anahtarlar[Servis] == "") return "anahtarsiz";
            var h = hat; if (h != null && h.C.Internet != null && h.C.Internet.Sorun != "") return "hata";
            return deckAnahtar == DeckAnahtar ? deckDurum : "";
        }

        void DeckDenetle()
        {
            if (Servis == 0 || anahtarlar[Servis] == "" || deckSoruluyor) return;
            var s = YeniServis(); string a = DeckAnahtar; deckSoruluyor = true;
            if (a != deckAnahtar) { deckBilgi = ""; deckDurum = "denetleniyor"; deckAnahtar = a; }
            new System.Threading.Thread(() =>
            {
                string y = "", d = "bagli"; try { y = s.Yokla(8000); } catch (Exception) { d = "hata"; }
                Ui(() => { deckSoruluyor = false; if (a == deckAnahtar) { deckDurum = d; deckBilgi = y; } KopruBildir(true); });
            }) { IsBackground = true }.Start();
        }

        // Encoder'a basınca: bağlantı yeniden kurulur; anahtar yoksa girilsin diye pencere açılır
        void DeckBaglan()
        {
            if (Servis == 0) return;
            if (anahtarlar[Servis] == "")
            {
                if (!Visible) AnaGoster(); if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                SekmeAc(3); Activate(); txtAnahtar.Focus(); return;
            }
            deckAnahtar = ""; ServisUygula(); DeckDenetle();
        }

        // Ana sekmede hep görünür: metnin dışarı gittiği unutulmasın
        string ServisDurumu(Hat h)
        {
            var i = h.C.Internet; if (i == null) return "";
            return "  ·  " + Dil.T("internet: ", "internet: ", "Internet: ") + i.Ad + (i.Sorun == "" ? "" : " ✕ " + i.Sorun + Dil.T(", bu bilgisayarda çevriliyor", ", translating on this computer", ", wird auf diesem Computer übersetzt"));
        }
    }
}
