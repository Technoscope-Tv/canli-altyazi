// Program içindeki video penceresi: izlenen videonun ikinci bir kopyası önden, hızla ve sessizce oynar. Altyazı onun sesinden
// hazırlanır ve izlenen video o ana gelince yazılır; böylece yazı gecikmez. Canlı yayında önden oynatılacak bir şey olmadığından çalışmaz.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Technoscope
{
    // Sayfadaki videonun son bildirdiği durum
    class VideoYeri { public Rectangle Kutu; public double An, Sure = -1, Hiz = 1; public bool Dur, Ara, Reklam; public int Hazir; public string Url = ""; public DateTime Zaman; }

    // İki videoyu eşler. Yalnız karar verir, pencere bilmez (kendi kendine testte ayrıca denenir).
    class Esgudum
    {
        public const double Onde = 6, Az = 0.3, Cok = 45; // hazır altyazı: başlamak için, yeniden beklemek için · öndeki kopya: durup beklemesi için (saniye)
        public Action<string> Asil, On;   // videoya komut
        public Action<double> YeniAkis;   // öndeki kopya yeni bir yerden dinlemeye başlıyor
        public bool Bekliyor, Canli, Bitti; public double Fark; public double Bas = double.NaN; DateTime gitti;
        static string S(double x) { return x.ToString("0.###", CultureInfo.InvariantCulture); }

        public void Sifirla() { Bas = double.NaN; Bitti = false; Fark = 0; }

        // hazirKadar: altyazısı tamamlanmış olan saniye (yavaş bilgisayarda öndeki kopya yetmez, yazının hazır olması gerekir)
        // hazir: 0 altyazı kapalı (video serbest) · 1 altyazı açılıyor (video bekler) · 2 çalışıyor
        public void Adim(VideoYeri a, VideoYeri o, double hazirKadar, DateTime simdi, int hazir = 2)
        {
            Canli = a != null && a.Sure < 0 && a.Hazir > 0 && !a.Reklam;
            if (hazir == 0) { if (Bekliyor) { Bekliyor = false; Asil("oynat()"); } if (o != null && !o.Dur) On("dur()"); return; }
            if (a == null || a.Reklam || a.Ara || a.Hazir < 1) return;
            if (a.Sure < 0) { if (Bekliyor) { Bekliyor = false; Asil("oynat()"); } return; } // canlı yayın
            if (hazir == 1) { Beklet(a); return; }
            if (o == null || o.Hazir < 1 || o.Reklam) { Beklet(a); if (o != null) On("oynat()"); return; }
            if (double.IsNaN(Bas) || a.An < Bas - 1 || a.An > o.An + 1 && (simdi - gitti).TotalSeconds > 3)
            {
                Bas = a.An; Bitti = false; gitti = simdi; YeniAkis(Bas); On("git(" + S(Bas) + ")"); On("oynat()"); Beklet(a); return;
            }
            if (o.Ara || o.An < Bas - 0.5 || (simdi - gitti).TotalSeconds < 0.5) { Beklet(a); return; }
            bool bitti = o.An >= o.Sure - 0.5; Bitti = bitti && o.Dur; Fark = o.An - a.An;
            if (!bitti) { if (o.Dur && Fark < Cok - 10) On("oynat()"); else if (!o.Dur && Fark > Cok) On("dur()"); }
            double yeter = hazirKadar - a.An; bool hepsi = Bitti && hazirKadar >= o.An;
            if (Bekliyor) { if (yeter >= Onde || hepsi) { Bekliyor = false; Asil("oynat()"); } else if (!a.Dur) Asil("dur()"); }
            else if (yeter < Az && !hepsi) Beklet(a);
        }
        // Kullanıcının durdurduğu videoya dokunulmaz
        void Beklet(VideoYeri a) { if (!a.Dur) { Bekliyor = true; Asil("dur()"); } }
    }

    // Gelen sesin uzunluğu videonun saatiyle aynı kalsın: video takılıp ses sessizlik olarak akarsa fazlası atılır, ses eksik gelirse yeri sessizlikle dolar.
    // Yoksa kelimelerin saniyesi kayar, altyazı erken ya da geç çıkar.
    class SesSaati
    {
        public double Bas = double.NaN; long sayi;
        public float[] Duzelt(float[] f, double an)
        {
            if (double.IsNaN(Bas)) { Bas = an - f.Length / 16000.0; sayi = 0; }
            double eksik = an - Bas - (sayi + f.Length) / 16000.0; if (eksik < -0.3 && f.All(x => Math.Abs(x) < 0.003) || eksik < -1) return null; // konuşma küçük kaymada atılmaz
            if (eksik > 0.5 && eksik < 5) { var y = new float[(int)(eksik * 16000) + f.Length]; f.CopyTo(y, y.Length - f.Length); f = y; } else if (eksik >= 5) { Bas = an - f.Length / 16000.0; sayi = 0; }
            sayi += f.Length; return f;
        }
    }

    static class VideoKitap
    {
        public static byte[] Kaynak(string ad) { using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(ad)) { var b = new byte[s.Length]; int n = 0; while (n < b.Length) n += s.Read(b, n, b.Length - n); return b; } }
        // WebView2 kitaplıkları exe'nin içindedir; VideoForm'a dokunulmadan önce çağrılır
        public static void Hazirla()
        {
            AppDomain.CurrentDomain.AssemblyResolve += (o, e) => { string ad = new AssemblyName(e.Name).Name; return ad.StartsWith("Microsoft.Web.WebView2.") && !ad.EndsWith(".resources") ? Assembly.Load(Kaynak(ad + ".dll")) : null; };
        }
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        public static int Dene(string cikti, string adres) { return VideoForm.Dene(cikti, adres); }
    }

    class VideoForm : Form
    {
        public Action<float[], double> Ses;   // öndeki kopyanın sesi (16 kHz) ve videodaki saniyesi (parçanın sonu)
        public Action<double> YeniAkis; public Action<string> Hata; public Func<double> HazirKadar; public Func<int> Hazir = () => 2;
        public VideoYeri A, O; public readonly Esgudum E = new Esgudum();
        readonly WebView2 asil = new WebView2(), on = new WebView2(); string onUrl = "", ilk;
        readonly System.Windows.Forms.Timer saat = new System.Windows.Forms.Timer { Interval = 100 };
        readonly JavaScriptSerializer js = new JavaScriptSerializer();

        public const string YouTube = "https://www.youtube.com/";
        readonly Panel ust = new Panel(), govde = new Panel(); readonly TextBox adresKutu = new TextBox(); readonly Label durum = new Label(); readonly ToolTip ipuc = new ToolTip();
        // Videonun ekranda görünen bölümü; video yoksa ya da kaydırılıp gittiyse boş
        public Rectangle VideoAlani
        {
            get
            {
                var a = A; if (a == null || WindowState == FormWindowState.Minimized) return Rectangle.Empty;
                var s = govde.RectangleToScreen(govde.ClientRectangle); var k = a.Kutu; k.Offset(s.Location); k = Rectangle.Intersect(k, s);
                return k.Width >= 200 && k.Height >= 100 ? k : Rectangle.Empty;
            }
        }
        // Şerit videonun hemen altına ya da içine, altta oturur
        int ortuTur; bool ortulu;
        public void SeritKoy(AltyaziForm serit, bool ic)
        {
            if (serit.Surukleniyor) return;
            var a = VideoAlani; serit.Video = a; if (a.IsEmpty) { serit.Sakli = true; return; }
            if (ortuTur++ % 6 == 0) ortulu = VideoTakip.Ortulu(Handle, a);
            serit.Olcek = VideoTakip.Olcek(a.Width); var y = VideoTakip.SeritYeri(a, serit.TakipBoyu(), ic, Screen.FromRectangle(a).Bounds, serit.Bosluk); if (serit.Bounds != y) serit.Bounds = y;
            serit.Sakli = ortulu;
        }

        internal static string Adres(string s)
        {
            s = s.Trim(); if (Regex.IsMatch(s, @"^https?://", RegexOptions.IgnoreCase)) return s;
            return Regex.IsMatch(s, @"^[\w-]+(\.[\w-]+)+(/\S*)?$") ? "https://" + s : YouTube + "results?search_query=" + Uri.EscapeDataString(s);
        }
        // Aynı videonun adresi başka eklerle de yazılabilir (başlangıç saniyesi, oynatma listesi)
        internal static string Anahtar(string u)
        {
            var m = Regex.Match(u, @"^https?://(?:[\w-]+\.)*youtube\.com/watch\?(?:.*&)?v=([\w-]+)"); if (m.Success) return "yt:" + m.Groups[1].Value;
            int i = u.IndexOf('#'); return i < 0 ? u : u.Substring(0, i);
        }
        void DosyaSec()
        {
            using (var d = new OpenFileDialog { Filter = "Video, Audio|*.mp4;*.m4v;*.webm;*.mov;*.mkv;*.mp3;*.m4a;*.wav;*.ogg;*.flac|*.*|*.*" }) if (d.ShowDialog(this) == DialogResult.OK) Git(d.FileName);
        }
        void DurumYaz()
        {
            int h = Hazir(); string s = A == null || A.Hazir < 1 ? "" : h == 0 ? Dil.T("Altyazı kapalı", "Subtitles are off", "Untertitel sind aus")
                : h == 1 ? Dil.T("Altyazı açılıyor…", "Starting subtitles…", "Untertitel starten…")
                : E.Canli ? Dil.T("Canlı yayın: burada altyazı olmaz", "Live stream: no subtitles here", "Livestream: hier keine Untertitel")
                : E.Bekliyor && O != null && O.Reklam ? Dil.T("Altyazı kopyasında reklam oynuyor, bekleniyor…", "An ad is playing in the subtitle copy, waiting…", "In der Untertitel-Kopie läuft Werbung, bitte warten…")
                : E.Bekliyor ? Dil.T("Altyazı hazırlanıyor… ", "Preparing subtitles… ", "Untertitel werden erstellt… ") + Math.Max(0, Math.Min(99, (int)((HazirKadar() - A.An) / Esgudum.Onde * 100))) + " %"
                : Dil.T("✓ Altyazı hazır", "✓ Subtitles ready", "✓ Untertitel bereit");
            if (durum.Text != s) durum.Text = s;
        }
        // Sayfa tam ekran isterse pencere de tam ekran olur
        FormBorderStyle eskiKenar; FormWindowState eskiDurum;
        void TamEkran(bool tam)
        {
            if (tam) { eskiKenar = FormBorderStyle; eskiDurum = WindowState; ust.Visible = false; WindowState = FormWindowState.Normal; FormBorderStyle = FormBorderStyle.None; WindowState = FormWindowState.Maximized; }
            else { ust.Visible = true; FormBorderStyle = eskiKenar; WindowState = eskiDurum; }
        }

        // İzlenen videonun şu anki saniyesi (bildirimler arasında ilerletilir)
        public double An { get { var a = A; return a == null || a.Reklam ? -1 : a.Dur || a.Ara ? a.An : a.An + (DateTime.UtcNow - a.Zaman).TotalSeconds * a.Hiz; } }

        public VideoForm(string adres)
        {
            ilk = adres; HazirKadar = () => O == null ? 0 : O.An; Text = AnaForm.Baslik + " · " + Dil.T("Tarayıcı", "Browser", "Browser"); ClientSize = new Size(1120, 690); MinimumSize = new Size(640, 420); StartPosition = FormStartPosition.CenterScreen; BackColor = Color.FromArgb(10, 16, 28);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            ust.Dock = DockStyle.Top; ust.Height = 40; ust.BackColor = BackColor;
            int x = 8; Action<string, string, int, Action> d = (ad, ipucu, w, a) =>
            {
                var b = new Button { Text = ad, Location = new Point(x, 7), Size = new Size(w, 27), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(28, 40, 60), TabStop = false };
                b.FlatAppearance.BorderColor = Color.FromArgb(70, 90, 120); b.Click += (o, e) => { if (asil.CoreWebView2 != null) a(); }; ust.Controls.Add(b); ipuc.SetToolTip(b, ipucu); x += w + 6;
            };
            d("←", Dil.T("Geri", "Back", "Zurück"), 34, () => { if (asil.CoreWebView2.CanGoBack) asil.CoreWebView2.GoBack(); });
            d("YouTube", "youtube.com", 76, () => Git(YouTube));
            d(Dil.T("Dosya…", "File…", "Datei…"), Dil.T("Bilgisayardaki bir videoyu aç (mp4, webm, mp3…)", "Open a video from this computer (mp4, webm, mp3…)", "Video von diesem Computer öffnen (mp4, webm, mp3…)"), 70, DosyaSec);
            adresKutu.Location = new Point(x, 9); adresKutu.Width = 470; adresKutu.KeyDown += (o, e) => { if (e.KeyCode != Keys.Enter) return; e.SuppressKeyPress = true; if (adresKutu.Text.Trim() != "") Git(Adres(adresKutu.Text)); };
            ipuc.SetToolTip(adresKutu, Dil.T("Video adresi yapıştırın ya da YouTube'da aranacak sözü yazın, Enter'a basın", "Paste a video address or type something to search on YouTube, then press Enter", "Videoadresse einfügen oder YouTube-Suchbegriff eingeben, dann Enter")); ust.Controls.Add(adresKutu);
            durum.Location = new Point(x + 482, 12); durum.AutoSize = true; durum.ForeColor = Color.FromArgb(140, 190, 255); ust.Controls.Add(durum);
            govde.Dock = DockStyle.Fill; asil.Dock = DockStyle.Fill; on.Bounds = new Rectangle(0, 0, 426, 240);
            govde.Controls.Add(asil); govde.Controls.Add(on); // öndeki kopya izlenenin arkasında kalır
            Controls.Add(govde); Controls.Add(ust);
            E.Asil = k => Calistir(asil, k); E.On = k => Calistir(on, k); E.YeniAkis = s => { if (YeniAkis != null) YeniAkis(s); };
            saat.Tick += (o, e) => { E.Adim(A, O, HazirKadar(), DateTime.UtcNow, Hazir()); DurumYaz(); };
            FormClosed += (o, e) => saat.Dispose();
        }

        static void Calistir(WebView2 w, string k) { if (w.CoreWebView2 != null) w.CoreWebView2.ExecuteScriptAsync("window.__tca&&__tca." + k); }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try { await Ac(); } catch (Exception ex) { if (Hata != null) Hata(ex.Message); }
        }

        async Task Ac()
        {
            string y = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Technoscope"), "CanliAltyaziVideo"); Directory.CreateDirectory(y);
            string dll = Path.Combine(y, "WebView2Loader.dll"); var b = VideoKitap.Kaynak("WebView2Loader.dll");
            if (!File.Exists(dll) || new FileInfo(dll).Length != b.Length) File.WriteAllBytes(dll, b);
            CoreWebView2Environment.SetLoaderDllFolderPath(y);
            var ort = await CoreWebView2Environment.CreateAsync(null, Path.Combine(y, "profil"), new CoreWebView2EnvironmentOptions(
                "--autoplay-policy=no-user-gesture-required --disable-background-timer-throttling --disable-renderer-backgrounding --disable-backgrounding-occluded-windows --disable-features=CalculateNativeWinOcclusion"));
            string kod = Encoding.UTF8.GetString(VideoKitap.Kaynak("video.js"));
            foreach (var w in new[] { asil, on })
            {
                bool onde = w == on;
                await w.EnsureCoreWebView2Async(ort);
                if (onde) w.CoreWebView2.IsMuted = true;
                await w.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(kod.Replace("(ROL)", onde ? "(\"on\")" : "(\"asil\")"));
                w.CoreWebView2.WebMessageReceived += (o, e) => Geldi(onde, e.TryGetWebMessageAsString());
                w.CoreWebView2.NewWindowRequested += (o, e) => { e.Handled = true; if (!onde) asil.CoreWebView2.Navigate(e.Uri); };
            }
            asil.CoreWebView2.ContainsFullScreenElementChanged += (o, e) => TamEkran(asil.CoreWebView2.ContainsFullScreenElement);
            asil.CoreWebView2.SourceChanged += (o, e) => { if (!adresKutu.Focused) adresKutu.Text = asil.CoreWebView2.Source; };
            saat.Start(); Git(ilk);
        }

        public void Git(string adres)
        {
            if (File.Exists(adres))
            {
                adres = Path.GetFullPath(adres);
                foreach (var w in new[] { asil, on }) w.CoreWebView2.SetVirtualHostNameToFolderMapping("video.technoscope", Path.GetDirectoryName(adres), CoreWebView2HostResourceAccessKind.Allow);
                adres = "https://video.technoscope/" + Uri.EscapeDataString(Path.GetFileName(adres));
            }
            asil.CoreWebView2.Navigate(adres);
        }

        void Geldi(bool onde, string m)
        {
            var k = (Dictionary<string, object>)js.DeserializeObject(m); string t = (string)k["t"];
            Func<string, double> n = x => Convert.ToDouble(k[x], CultureInfo.InvariantCulture);
            if (t == "hata") { if (Hata != null) Hata((onde ? "on: " : "asil: ") + k["m"]); return; }
            if (t == "ses")
            {
                var b = Convert.FromBase64String((string)k["b"]); var f = new float[b.Length / 2];
                for (int i = 0; i < f.Length; i++) f[i] = BitConverter.ToInt16(b, i * 2) / 32768f;
                if (Ses != null && !double.IsNaN(E.Bas) && n("an") >= E.Bas - 0.5) Ses(f, n("an")); return;
            }
            if (t == "yok") { if (onde) O = null; else { A = null; E.Sifirla(); } return; }
            var y = new VideoYeri { An = n("an"), Sure = n("sure"), Hiz = n("hiz"), Hazir = (int)n("hazir"), Dur = (bool)k["dur"], Ara = (bool)k["ara"], Reklam = (bool)k["reklam"], Url = (string)k["url"], Zaman = DateTime.UtcNow };
            var kt = (object[])k["kutu"]; y.Kutu = new Rectangle(Convert.ToInt32(kt[0]), Convert.ToInt32(kt[1]), Convert.ToInt32(kt[2]), Convert.ToInt32(kt[3]));
            if (onde) { O = Anahtar(y.Url) == Anahtar(onUrl) ? y : null; return; }
            if (Anahtar(y.Url) != Anahtar(onUrl)) { onUrl = y.Url; O = null; E.Sifirla(); on.CoreWebView2.Navigate(onUrl); }
            A = y;
        }

        // Kendi kendine test: iki videonun yerine sayılarla denenir
        internal static bool EsgudumDene()
        {
            var e = new Esgudum(); var l = new List<string>(); e.Asil = k => l.Add("a:" + k); e.On = k => l.Add("o:" + k); e.YeniAkis = s => l.Add("akis:" + s); var z = new DateTime(2020, 1, 1);
            Func<double, bool, VideoYeri> y = (an, dur) => new VideoYeri { An = an, Dur = dur, Sure = 100, Hazir = 4 };
            Func<string> al = () => { var s = string.Join(" ", l.ToArray()); l.Clear(); return s; };
            e.Adim(y(5, false), null, 0, z, 1); bool ok = al() == "a:dur()" && e.Bekliyor;                                              // altyazı açılana kadar video bekler
            e.Adim(y(5, true), y(0, true), 5, z); ok &= al() == "akis:5 o:git(5) o:oynat()";                                             // öndeki kopya aynı yere gider
            z = z.AddSeconds(4); e.Adim(y(5, true), y(12, false), 9, z); ok &= al() == "" && e.Bekliyor;                                // daha yeterince önde değil
            e.Adim(y(5, true), y(20, false), 8, z); ok &= al() == "" && e.Bekliyor; e.Adim(y(5, true), y(20, false), 20, z); ok &= al() == "a:oynat()"; // tanınmamış ses sayılmaz
            e.Adim(y(6, false), y(60, false), 60, z); ok &= al() == "o:dur()"; e.Adim(y(3.5, false), y(60, true), 60, z); ok &= al().StartsWith("akis:3.5");  // çok öndeyse durur; geriye atlanınca yeniden başlar
            z = z.AddSeconds(4); e.Adim(y(20, true), y(60, true), 60, z); al(); e.Bekliyor = false; e.Adim(y(20, true), y(60, true), 60, z); ok &= al() == "";        // kullanıcının durdurduğu video kendiliğinden başlamaz
            return ok;
        }

        public void Komut(string k) { Calistir(asil, k); }

        internal static void Resimle(string yol) { var b = Screen.PrimaryScreen.Bounds; using (var m = new Bitmap(b.Width, b.Height)) { using (var g = Graphics.FromImage(m)) g.CopyFromScreen(b.Location, Point.Empty, b.Size); m.Save(yol); } }
        // Şerit gerçekten görünüyor mu: yazı renginde yeterince piksel var mı
        internal static bool Gorunur(Rectangle r, Color renk) { using (var m = new Bitmap(r.Width, r.Height)) { using (var g = Graphics.FromImage(m)) g.CopyFromScreen(r.Location, Point.Empty, r.Size); int n = 0; for (int y = 0; y < m.Height; y++) for (int x = 0; x < m.Width; x++) { var c = m.GetPixel(x, y); if (Math.Abs(c.R - renk.R) + Math.Abs(c.G - renk.G) + Math.Abs(c.B - renk.B) < 30) n++; } return n > 150; } }
        // --video-dene <çıktı> <video>: gerçek Windows'ta pencereyi açar, iki kopyanın farkını ve gelen sesi ölçer
        public static int Dene(string cikti, string adres)
        {
            var sb = new StringBuilder(); var ses = new List<float>(); double fark = 0, enCok = 0; int parca = 0; bool ilkOynadi = false, oynatildi = false; var sw = System.Diagnostics.Stopwatch.StartNew();
            Action<string> yaz = s => sb.AppendLine(sw.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture) + "  " + s);
            var f = new VideoForm(adres) { TopMost = true }; double bas = 0, hazirSn = 0;
            f.Hata = s => yaz("HATA " + s); f.YeniAkis = s => { yaz("yeni akış " + s); bas = s; ses.Clear(); };
            f.Ses = (v, an) => { ses.AddRange(v); parca++; fark = an - bas - ses.Count / 16000.0; enCok = Math.Max(enCok, Math.Abs(fark)); };
            // Şeridin yeri: önce altta, başa sarınca içinde. Yazı, videonun altında bulunmayan bir renkte
            var sg = new Gorunum { Tek = true }; sg.Ceviri.Renk = Color.Magenta; var se = new AltyaziForm(sg); bool yer = true; int bakilan = 0;
            var t = new System.Windows.Forms.Timer { Interval = 500 }; int adim = 0;
            t.Tick += (o, e) =>
            {
                adim++; var a = f.A; var n = f.O;
                yaz("izlenen " + (a == null ? "yok" : a.An.ToString("0.00") + (a.Dur ? " duruyor" : " oynuyor")) + "  önde " + (n == null ? "yok" : n.An.ToString("0.00") + (n.Dur ? " duruyor" : " oynuyor")) + "  ses " + (ses.Count / 16000.0).ToString("0.00") + "  kayma " + fark.ToString("0.00") + (f.E.Bekliyor ? "  bekletiyor" : ""));
                if (!ilkOynadi && a != null && !a.Dur && a.An > 0.3 && !f.E.Bekliyor && f.E.Fark > 5) { ilkOynadi = true; hazirSn = sw.Elapsed.TotalSeconds; yaz("İZLENEN BAŞLADI, öndeki fark " + f.E.Fark.ToString("0.00")); }
                if (!oynatildi && a != null) { oynatildi = true; f.Komut("oynat()"); }
                if (adim == 39) { bool g1 = Gorunur(se.Bounds, Color.Magenta); yaz("altyazı ekranda " + (g1 ? "görünüyor" : "GÖRÜNMÜYOR")); yer &= g1; }
                if (adim == 40) { Resimle(cikti + ".png"); yaz("başa sarma"); f.Komut("git(2)"); }
                if (adim == 50) Resimle(cikti + ".ic.png"); if (adim == 60) f.Close();
            };
            f.Shown += (o, e) => se.Show(f);
            var t2 = new System.Windows.Forms.Timer { Interval = 50 }; t2.Tick += (o, e) => { if (se.Bos) se.KesinEkle(new Satir { Turkce = "Deneme altyazısı", Kaynak = "Test" }); f.SeritKoy(se, adim > 40); var a = f.VideoAlani; if (a.IsEmpty || adim % 10 != 5) return; bakilan++; yer &= !se.Sakli && Math.Abs(se.Left + se.Width / 2 - a.Left - a.Width / 2) < 3 && (adim > 40 ? se.Bottom <= a.Bottom : Math.Abs(se.Top - a.Bottom) < 3); if (adim == 35 && bakilan % 9 == 0) yaz("video " + a + " şerit " + se.Bounds); };
            f.Shown += (o, e) => t2.Start(); f.FormClosing += (o, e) => t2.Stop();
            t.Start(); Application.Run(f); yaz("şerit " + (yer && bakilan > 0 ? "videonun üzerinde" : "YANLIŞ YERDE")); if (!yer || bakilan == 0) ilkOynadi = false;
            double e2 = ses.Sum(x => (double)x * x), rms = ses.Count == 0 ? 0 : Math.Sqrt(e2 / ses.Count);
            yaz("parça " + parca + "  ses gücü " + rms.ToString("0.000") + "  en büyük kayma " + enCok.ToString("0.00") + "  " + (ilkOynadi && rms > 0.005 ? "BAŞARILI" : "BAŞARISIZ"));
            File.WriteAllText(cikti, sb.ToString(), Encoding.UTF8); return ilkOynadi && rms > 0.005 ? 0 : 1;
        }
    }
    // Ana pencerenin video penceresiyle ilgili bölümü: öndeki kopyanın sesinden cümleler hazırlanır, izlenen video o saniyeye gelince yazılır
    partial class AnaForm
    {
        internal static readonly DateTime VideoSifir = new DateTime(2000, 1, 1);
        VideoForm video; readonly List<Satir> zamanli = new List<Satir>(); int gosterilen = -1; double videoSes; readonly SesSaati sesSaati = new SesSaati(); bool videoBosaldi; System.Windows.Forms.Timer videoSaati;

        public void VideoAc(string adres = null)
        {
            if (video != null) { if (video.WindowState == FormWindowState.Minimized) video.WindowState = FormWindowState.Normal; video.Activate(); return; }
            if (!calisiyor && !basliyor) { Baslat(); if (!basliyor) return; } // model dosyaları eksik
            var v = video = new VideoForm(adres ?? VideoForm.YouTube);
            v.Hazir = () => calisiyor && hat != null ? 2 : basliyor ? 1 : 0; v.HazirKadar = () => hat == null ? -99 : (hat.HazirKadar - VideoSifir).TotalSeconds;
            v.Hata = m => { if (video == v) lblAltDurum.Text = m; };
            v.YeniAkis = s =>
            {
                if (hat != null) hat.Durdur(); zamanli.Clear(); gosterilen = -1; videoSes = s; sesSaati.Bas = double.NaN; videoBosaldi = false; if (serit != null) serit.Temizle();
                hat = HatKur(motorlar, h =>
                {
                    h.EnCokBekleyenSn = 9999; h.TekTek = h.T.KelimeKelime = true; h.Ara = false; h.Gecici = null; h.Gecikme = null; h.B.Saat = () => VideoSifir.AddSeconds(videoSes);
                    h.Kesin = x => Ui(() => { if (hat == h) zamanli.Add(x); });
                });
            };
            v.Ses = (f, an) => { if (hat == null || !calisiyor) return; f = sesSaati.Duzelt(f, an); if (f == null) return; videoSes = an; hat.B.Ekle(f); };
            v.FormClosed += (o, e) => { video = null; videoSaati.Dispose(); if (kapaniyor) return; if (serit != null) { serit.Esli = false; serit.Video = Rectangle.Empty; } Durdur(); TakipGuncelle(); TarayiciDurumu(); };
            videoSaati = new System.Windows.Forms.Timer { Interval = 50 }; videoSaati.Tick += (o, e) => VideoTik(); videoSaati.Start();
            TarayiciDurumu(); v.Show(); TakipGuncelle(); if (calisiyor) SesAc();
        }

        // Tarayıcı açıkken ses ondan gelir: ses seçimi ve "Videoyu takip et" beklemede kalır
        void TarayiciDurumu()
        {
            bool t = video != null; rbCikis.Enabled = rbGiris.Enabled = !t; gorunum.Tarayici = t; gorunum.Yukle(); BaslatYazisi();
        }

        void VideoTik()
        {
            var v = video; if (v == null || v.IsDisposed) return;
            if (serit != null)
            {
                serit.Esli = takipte = true;
                v.SeritKoy(serit, G.TakipIc); if (v.A != null && v.A.Dur) serit.Tut();
            }
            var h = hat; if (h == null || !calisiyor) return;
            if (v.E.Bitti && !videoBosaldi) { videoBosaldi = true; for (int i = 0; i < 100; i++) { videoSes += 0.03; h.B.Ekle(new float[Bolucu.Kare]); } } // video bitti: son cümle de yazılsın
            double an = v.An; if (an < 0) return;
            int s = Siradaki(zamanli, an); if (s == gosterilen) return;
            if (s < gosterilen || s > gosterilen + 1) { if (serit != null) serit.Temizle(); } // başka yere atlandı
            gosterilen = s; if (s < 0) return;
            if (zamanli[s].Yazildi == DateTime.MinValue) KesinGoster(zamanli[s]); else if (serit != null) serit.KesinEkle(zamanli[s]);
            if (serit != null) v.SeritKoy(serit, G.TakipIc); // uzun cümle sığsın
        }

        // --video-uctan <çıktı> <kalite> <dosyalar> <video>: gerçek modellerle, cümlelerin videonun hangi saniyesinde yazıldığı
        internal static int VideoUctan(string cikti, int kalite, string dosya)
        {
            var sb = new StringBuilder(); var sw = System.Diagnostics.Stopwatch.StartNew(); var c = CultureInfo.InvariantCulture; int resim = 0; double sonAn = -1; bool gec = false;
            Action<string> yaz = x => sb.AppendLine(sw.Elapsed.TotalSeconds.ToString("0.0", c) + "  " + x);
            var f = new AnaForm(); bool kelimeTamam = false; int kelimeTur = 0, durTur = 0; var t = new System.Windows.Forms.Timer { Interval = 20 }; int son = -1, tur = 0, durCumle = -1; double durAn = -1;
            f.Shown += (o, e) => { f.Kalite = kalite; f.G.Mod = 0; f.G.Orijinal.Goster = true; f.G.TakipIc = true; f.VideoAc(dosya); if (f.video == null) { yaz("HATA pencere açılmadı: " + f.lblDurum.Text); f.Close(); } else t.Start(); };
            t.Tick += (o, e) =>
            {
                var v = f.video; if (v == null) { t.Stop(); f.Close(); return; } if (!v.TopMost) { v.TopMost = true; if (f.serit != null) f.serit.BringToFront(); }
                // Fare bir kelimenin üstüne götürülür: kutu çıkmalı, video durmalı; çekilince sürmeli
                if (f.gosterilen == 1 && f.serit != null && !kelimeTamam)
                {
                    // Application.DoEvents bu saati yeniden çağırabilir: kelimeTamam ondan önce konur
                    kelimeTur++; var se = f.serit; if (kelimeTur == 1) sw.Stop();
                    if (kelimeTur == 20 || kelimeTur == 24) for (int y = se.Height - 1; y > 0 && f.bakilan == null; y -= 4) for (int x = 0; x < se.Width; x += 6) { var q = se.KelimeBul(new Point(x, y)); if (q != null && q.Yazi.Length > 6) { Cursor.Position = new Point(q.Yer.X + q.Yer.Width / 2 + (kelimeTur == 24 ? 1 : 0), q.Yer.Y + q.Yer.Height / 2); y = 0; break; } }
                    if (kelimeTur > 60 && f.anlamlar.Count > 0 && f.kutu != null) { kelimeTamam = true; var a = f.anlamlar.Values.First(); yaz("KELİME " + (f.bakilan == null ? "?" : f.bakilan.Yazi) + " → " + a[0] + " | " + a[1] + "  video " + (v.A.Dur ? "durdu" : "DURMADI")); Application.DoEvents(); VideoForm.Resimle(cikti + ".kelime.png"); bool kg = VideoForm.Gorunur(f.kutu.Bounds, f.kutu.BackColor) && f.bakilan != null && !f.kutu.Bounds.IntersectsWith(f.bakilan.Cumle); yaz("kutu " + f.kutu.Bounds + " şerit " + se.Bounds + (kg ? " görünüyor" : " GÖRÜNMÜYOR")); if (!v.A.Dur || !kg) gec = true; Cursor.Position = new Point(5, 5); sw.Start(); }
                    else if (kelimeTur > 1500) { yaz("HATA kelime anlamı gelmedi"); gec = kelimeTamam = true; Cursor.Position = new Point(5, 5); sw.Start(); }
                }
                // İzleyen videoyu durdurup yeniden başlatır: saat ilerlememeli, yazı ekranda kalmalı, sonraki cümle yine zamanında çıkmalı
                if (kelimeTamam && f.gosterilen >= 2 && durTur < 400 && v.A != null) { if (durTur++ == 0) { v.Komut("dur()"); sw.Stop(); durAn = -1; } if (durTur == 100) { durAn = v.An; durCumle = f.gosterilen; } if (durTur == 399) { yaz("DURDURULDU " + durAn.ToString("0.00", c) + " → " + v.An.ToString("0.00", c) + (f.serit != null && !f.serit.Bos && f.gosterilen == durCumle ? "  yazı duruyor" : "  YAZI DEĞİŞTİ")); if (Math.Abs(v.An - durAn) > 0.05 || f.gosterilen != durCumle) gec = true; v.Komut("oynat()"); sw.Start(); } }
                double an = v.An; if (tur++ % 250 == 0) yaz("an " + an.ToString("0.0", c) + " önde " + v.E.Fark.ToString("0.0", c) + " cümle " + f.zamanli.Count + (v.E.Bekliyor ? " bekliyor" : "") + "  " + f.lblDurum.Text);
                if (f.gosterilen != son && f.gosterilen >= 0)
                {
                    son = f.gosterilen; var s = f.zamanli[son]; double bas = (s.Bas - VideoSifir).TotalSeconds, fark = an - bas; if (fark > 0.3) gec = true;
                    yaz("YAZILDI " + an.ToString("0.00", c) + "  söz " + bas.ToString("0.00", c) + "-" + (s.Son - VideoSifir).TotalSeconds.ToString("0.00", c) + "  " + s.Kaynak + " → " + s.Turkce);
                    if (resim < 3) { Application.DoEvents(); var b = Screen.PrimaryScreen.Bounds; using (var m = new Bitmap(b.Width, b.Height)) { using (var g = Graphics.FromImage(m)) g.CopyFromScreen(b.Location, Point.Empty, b.Size); m.Save(cikti + "." + ++resim + ".png"); } }
                }
                if (v.A != null && v.A.Dur && v.A.Sure > 0 && v.A.An >= v.A.Sure - 0.3 || sw.Elapsed.TotalSeconds > 240) { if (sw.Elapsed.TotalSeconds > 240) { yaz("HATA video sonuna gelmedi"); gec = true; } sonAn = an; yaz("bitti"); t.Stop(); f.Close(); }
            };
            f.FormClosing += (o, e) => { File.WriteAllText(cikti, sb.ToString() + (son >= 0 && sonAn > 0 && !gec ? "BAŞARILI" : "BAŞARISIZ"), Encoding.UTF8); Environment.Exit(son >= 0 && !gec ? 0 : 1); };
            Application.Run(f); return 1;
        }

        // Bu saniyede söylenen cümle. Bas ilk kelimenin bittiği andır, cümle ondan biraz önce başlar
        internal static int Siradaki(List<Satir> l, double an) { int s = -1; while (s + 1 < l.Count && (l[s + 1].Bas - VideoSifir).TotalSeconds - 0.4 <= an) s++; return s; }
    }
}
