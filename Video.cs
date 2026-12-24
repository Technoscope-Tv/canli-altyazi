// Program içindeki video penceresi: izlenen videonun ikinci bir kopyası birkaç saniye önden, sessizce oynar. Altyazı onun sesinden
// hazırlanır ve izlenen video o ana gelince yazılır; böylece yazı gecikmez. Canlı yayında önden oynatılacak bir şey olmadığından çalışmaz.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Technoscope
{
    // Sayfadaki videonun son bildirdiği durum
    class VideoYeri { public double An, Sure = -1, Hiz = 1; public bool Dur, Ara, Reklam; public int Hazir; public string Url = ""; public DateTime Zaman; }

    // İki videoyu eşler. Yalnız karar verir, pencere bilmez (kendi kendine testte ayrıca denenir).
    class Esgudum
    {
        public const double Onde = 8, Az = 4, Cok = 20; // öndeki kopya: başlamak için, yeniden beklemek için, durup beklemesi için (saniye)
        public Action<string> Asil, On;   // videoya komut
        public Action<double> YeniAkis;   // öndeki kopya yeni bir yerden dinlemeye başlıyor
        public bool Bekliyor; public double Fark; public double Bas = double.NaN; DateTime gitti;
        static string S(double x) { return x.ToString("0.###", CultureInfo.InvariantCulture); }

        public void Sifirla() { Bas = double.NaN; Bekliyor = false; }

        // isSn: tanınmayı bekleyen ses (yavaş bilgisayarda öndeki kopya yetmez, yazının hazır olması gerekir)
        public void Adim(VideoYeri a, VideoYeri o, double isSn, DateTime simdi)
        {
            if (a == null || a.Reklam || a.Ara || a.Hazir < 1) return;
            if (a.Sure < 0) { if (Bekliyor) { Bekliyor = false; Asil("oynat()"); } return; } // canlı yayın
            if (o == null || o.Hazir < 1 || o.Reklam) { Beklet(a); if (o != null) On("oynat()"); return; }
            if (double.IsNaN(Bas) || a.An < Bas - 1 || a.An > o.An + 1 && (simdi - gitti).TotalSeconds > 3)
            {
                Bas = a.An; gitti = simdi; YeniAkis(Bas); On("git(" + S(Bas) + ")"); On("oynat()"); Beklet(a); return;
            }
            if (o.Ara || o.An < Bas - 0.5 || (simdi - gitti).TotalSeconds < 0.5) { Beklet(a); return; }
            bool bitti = o.An >= o.Sure - 0.3; Fark = o.An - a.An;
            if (!bitti) { if (o.Dur && Fark < Cok - 5) On("oynat()"); else if (!o.Dur && Fark > Cok) On("dur()"); }
            if (Math.Abs(o.Hiz - a.Hiz) > 0.01) On("hiz(" + S(a.Hiz) + ")");
            double hazir = Fark - isSn;
            if (Bekliyor) { if (hazir >= Onde || bitti && isSn < 0.1) { Bekliyor = false; Asil("oynat()"); } else if (!a.Dur) Asil("dur()"); }
            else if (hazir < Az && !bitti) Beklet(a);
        }
        // Kullanıcının durdurduğu videoya dokunulmaz
        void Beklet(VideoYeri a) { if (!a.Dur) { Bekliyor = true; Asil("dur()"); } }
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
        public Action<double> YeniAkis; public Action<string> Hata; public Func<double> IsSn = () => 0;
        public VideoYeri A, O; public readonly Esgudum E = new Esgudum();
        readonly WebView2 asil = new WebView2(), on = new WebView2(); string onUrl = "", ilk;
        readonly System.Windows.Forms.Timer saat = new System.Windows.Forms.Timer { Interval = 100 };
        readonly JavaScriptSerializer js = new JavaScriptSerializer();

        // İzlenen videonun şu anki saniyesi (bildirimler arasında ilerletilir)
        public double An { get { var a = A; return a == null || a.Reklam ? -1 : a.Dur || a.Ara ? a.An : a.An + (DateTime.UtcNow - a.Zaman).TotalSeconds * a.Hiz; } }

        public VideoForm(string adres)
        {
            ilk = adres; Text = "Video"; ClientSize = new Size(960, 540); StartPosition = FormStartPosition.CenterScreen;
            asil.Dock = DockStyle.Fill; on.Bounds = new Rectangle(0, 0, 426, 240);
            Controls.Add(asil); Controls.Add(on); // öndeki kopya izlenenin arkasında kalır
            E.Asil = k => Calistir(asil, k); E.On = k => Calistir(on, k); E.YeniAkis = s => { if (YeniAkis != null) YeniAkis(s); };
            saat.Tick += (o, e) => E.Adim(A, O, IsSn(), DateTime.UtcNow);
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
                if (Ses != null && !double.IsNaN(E.Bas) && n("an") >= E.Bas - 0.5) Ses(f, n("an") - 0.1); return; // 0,1 s: ses, sayfaya bu kadar geç ulaşır
            }
            var y = new VideoYeri { An = n("an"), Sure = n("sure"), Hiz = n("hiz"), Hazir = (int)n("hazir"), Dur = (bool)k["dur"], Ara = (bool)k["ara"], Reklam = (bool)k["reklam"], Url = (string)k["url"], Zaman = DateTime.UtcNow };
            if (onde) { O = y.Url == onUrl ? y : null; return; }
            if (y.Url != onUrl) { onUrl = y.Url; O = null; E.Sifirla(); on.CoreWebView2.Navigate(onUrl); }
            A = y;
        }

        public void Komut(string k) { Calistir(asil, k); }

        // --video-dene <çıktı> <video>: gerçek Windows'ta pencereyi açar, iki kopyanın farkını ve gelen sesi ölçer
        public static int Dene(string cikti, string adres)
        {
            var sb = new StringBuilder(); var ses = new List<float>(); double fark = 0, enCok = 0; int parca = 0; bool ilkOynadi = false; var sw = System.Diagnostics.Stopwatch.StartNew();
            Action<string> yaz = s => sb.AppendLine(sw.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture) + "  " + s);
            var f = new VideoForm(adres); double bas = 0, hazirSn = 0;
            f.Hata = s => yaz("HATA " + s); f.YeniAkis = s => { yaz("yeni akış " + s); bas = s; ses.Clear(); };
            f.Ses = (v, an) => { ses.AddRange(v); parca++; fark = an - bas - ses.Count / 16000.0; enCok = Math.Max(enCok, Math.Abs(fark)); };
            var t = new System.Windows.Forms.Timer { Interval = 500 }; int adim = 0;
            t.Tick += (o, e) =>
            {
                adim++; var a = f.A; var n = f.O;
                yaz("izlenen " + (a == null ? "yok" : a.An.ToString("0.00") + (a.Dur ? " duruyor" : " oynuyor")) + "  önde " + (n == null ? "yok" : n.An.ToString("0.00") + (n.Dur ? " duruyor" : " oynuyor")) + "  ses " + (ses.Count / 16000.0).ToString("0.00") + "  kayma " + fark.ToString("0.00") + (f.E.Bekliyor ? "  bekletiyor" : ""));
                if (!ilkOynadi && a != null && !a.Dur && a.An > 0.3 && !f.E.Bekliyor && f.E.Fark > 5) { ilkOynadi = true; hazirSn = sw.Elapsed.TotalSeconds; yaz("İZLENEN BAŞLADI, öndeki fark " + f.E.Fark.ToString("0.00")); }
                if (adim == 6) f.Komut("oynat()");
                if (adim == 40) { using (var m = new Bitmap(f.Width, f.Height)) { using (var g = Graphics.FromImage(m)) g.CopyFromScreen(f.Location, Point.Empty, m.Size); m.Save(cikti + ".png"); } yaz("başa sarma"); f.Komut("git(2)"); }
                if (adim == 60) f.Close();
            };
            t.Start(); Application.Run(f);
            double e2 = ses.Sum(x => (double)x * x), rms = ses.Count == 0 ? 0 : Math.Sqrt(e2 / ses.Count);
            yaz("parça " + parca + "  ses gücü " + rms.ToString("0.000") + "  en büyük kayma " + enCok.ToString("0.00") + "  " + (ilkOynadi && rms > 0.005 ? "BAŞARILI" : "BAŞARISIZ"));
            File.WriteAllText(cikti, sb.ToString(), Encoding.UTF8); return ilkOynadi && rms > 0.005 ? 0 : 1;
        }
    }
}
