// Technoscope Canlı Altyazı · videoyu takip et
// by Kamil Özgen · Technoscope — MIT License
// Tarayıcı / oynatıcı penceresini ve içindeki videonun yerini Windows'un erişilebilirlik arayüzünden (UI Automation) öğrenir. Ekran görüntüsü almaz.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Technoscope
{
    // Yalnız kullanılan yöntemler; sıra UIAutomationClient.h ile aynı olmalı
    [ComImport, Guid("30cbe57d-d9d0-452a-ab13-7ac5ac4825ee"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IUIAutomation
    {
        void CompareElements(); void CompareRuntimeIds(); void GetRootElement();
        [PreserveSig] int ElementFromHandle(IntPtr h, out IUIAutomationElement e);
        void ElementFromPoint(); void GetFocusedElement(); void GetRootElementBuildCache(); void ElementFromHandleBuildCache(); void ElementFromPointBuildCache(); void GetFocusedElementBuildCache();
        void CreateTreeWalker(); void ControlViewWalker(); void ContentViewWalker(); void RawViewWalker(); void RawViewCondition(); void ControlViewCondition(); void ContentViewCondition();
        void CreateCacheRequest(); void CreateTrueCondition(); void CreateFalseCondition();
        [PreserveSig] int CreatePropertyCondition(int ozellik, [MarshalAs(UnmanagedType.Struct)] object deger, [MarshalAs(UnmanagedType.IUnknown)] out object kosul);
    }

    [ComImport, Guid("d22108aa-8ac5-49a5-837b-37bbb3d7591e"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IUIAutomationElement
    {
        void SetFocus(); void GetRuntimeId();
        [PreserveSig] int FindFirst(int kapsam, [MarshalAs(UnmanagedType.IUnknown)] object kosul, out IUIAutomationElement e);
        [PreserveSig] int FindAll(int kapsam, [MarshalAs(UnmanagedType.IUnknown)] object kosul, out IUIAutomationElementArray l);
        void FindFirstBuildCache(); void FindAllBuildCache(); void BuildUpdatedCache();
        [PreserveSig] int GetCurrentPropertyValue(int ozellik, [MarshalAs(UnmanagedType.Struct)] out object deger);
    }

    [ComImport, Guid("14314595-b4bc-4055-95f2-58f2e42c9855"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IUIAutomationElementArray
    {
        [PreserveSig] int GetLength(out int n);
        [PreserveSig] int GetElement(int i, out IUIAutomationElement e);
    }

    [ComImport, Guid("ff48dba4-60ef-4201-aa87-54103eef594e")] class CUIAutomation { }

    class VideoTakip
    {
        [StructLayout(LayoutKind.Sequential)] struct Dort { public int X, Y, X2, Y2; public Rectangle R { get { return Rectangle.FromLTRB(X, Y, X2, Y2); } } }
        delegate bool Gez(IntPtr h, IntPtr p);
        [DllImport("user32.dll")] static extern bool EnumWindows(Gez g, IntPtr p);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, int ne);
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Dort r);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
        [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr h, out int pid);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out Dort r, int boy);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int boy);

        static readonly HashSet<string> Bilinen = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "firefox", "chrome", "msedge", "brave", "opera", "vivaldi", "chromium", "vlc", "mpc-hc64", "mpc-hc", "mpc-be64", "PotPlayerMini64", "mpv", "Video.UI", "Microsoft.Media.Player", "wmplayer", "ms-teams", "Zoom", "smplayer" };

        public volatile string Program = "";            // ses tek programdan alınıyorsa yalnız onun penceresi izlenir
        public Action<Rectangle?, bool> Yer;            // izlenen alan, videonun kendisi mi; pencere yoksa null
        volatile bool dur; Thread is_;
        IUIAutomation oto; object cubuk, grup, hepsi; readonly List<object> kosullar = new List<object>();
        readonly Dictionary<int, string> adlar = new Dictionary<int, string>();

        public void Baslat() { is_ = new Thread(Calis) { IsBackground = true, Name = "Video takibi" }; is_.SetApartmentState(ApartmentState.MTA); is_.Start(); }
        public void Durdur() { dur = true; }

        // Önceki pencere öndeyken sıra değişse de aynı kalmaz: hep en öndeki uygun pencere seçilir (resim içinde resim de ayrı ve en önde bir penceredir)
        IntPtr PencereBul() { var l = Pencereler(true); return l.Count > 0 ? l[0] : IntPtr.Zero; }
        List<IntPtr> Pencereler(bool yalnizIlk)
        {
            var bulunan = new List<IntPtr>(); int ben = Process.GetCurrentProcess().Id; string yalniz = Program;
            EnumWindows((h, p) =>
            {
                if (!IsWindowVisible(h) || IsIconic(h) || GetWindow(h, 4) != IntPtr.Zero) return true; // sahibi olan: açılır kutu, ipucu
                int pid; GetWindowThreadProcessId(h, out pid); if (pid == ben) return true;
                string ad; if (!adlar.TryGetValue(pid, out ad)) { try { using (var i = Process.GetProcessById(pid)) ad = i.ProcessName; } catch { ad = ""; } adlar[pid] = ad; }
                if (yalniz != "" ? !string.Equals(ad, yalniz, StringComparison.OrdinalIgnoreCase) : !Bilinen.Contains(ad)) return true;
                var s = new StringBuilder(4); if (GetWindowText(h, s, 4) == 0) return true;
                int gizli; if (DwmGetWindowAttribute(h, 14, out gizli, 4) == 0 && gizli != 0) return true; // başka masaüstünde
                var r = Alan(h); if (r.Width < 240 || r.Height < 130) return true;
                bulunan.Add(h); return !yalnizIlk;
            }, IntPtr.Zero);
            return bulunan;
        }

        static Rectangle Alan(IntPtr h) { Dort r; if (DwmGetWindowAttribute(h, 9, out r, 16) != 0) GetWindowRect(h, out r); return r.R; }

        void Hazirla()
        {
            oto = (IUIAutomation)new CUIAutomation();
            Action<int, object> k = (oz, v) => { object c; if (oto.CreatePropertyCondition(oz, v, out c) == 0) kosullar.Add(c); };
            k(30011, "movie_player");                    // YouTube oynatıcısı (sayfada ve gömülü)
            k(30012, "html5-video-player");
            foreach (var ad in new[] { "video", "Video" }) k(30004, ad); // <video> öğesine tür adı veren programlar
            oto.CreatePropertyCondition(30003, 50015, out cubuk); oto.CreatePropertyCondition(30003, 50026, out grup); oto.CreatePropertyCondition(30016, true, out hepsi);
        }

        static object Ozellik(IUIAutomationElement e, int no) { object v; return e.GetCurrentPropertyValue(no, out v) == 0 ? v : null; }

        static Rectangle Kutu(IUIAutomationElement e)
        {
            var d = Ozellik(e, 30001) as double[]; if (d == null || d.Length < 4 || d.Any(x => double.IsNaN(x) || double.IsInfinity(x))) return Rectangle.Empty;
            if (true.Equals(Ozellik(e, 30022))) return Rectangle.Empty; // ekranda değil (başka sekme, kaydırılmış)
            return new Rectangle((int)d[0], (int)d[1], (int)d[2], (int)d[3]);
        }

        // Penceredeki en büyük görünür video
        IUIAutomationElement VideoBul(IntPtr h, Rectangle pencere, bool kesin = false)
        {
            IUIAutomationElement kok; if (oto.ElementFromHandle(h, out kok) != 0 || kok == null) return null;
            foreach (var c in kosullar)
            {
                IUIAutomationElementArray l; int n; if (kok.FindAll(4, c, out l) != 0 || l == null || l.GetLength(out n) != 0) continue;
                IUIAutomationElement en = null; long enb = 200 * 112;
                for (int i = 0; i < Math.Min(n, 40); i++)
                {
                    IUIAutomationElement e; if (l.GetElement(i, out e) != 0 || e == null) continue;
                    var k = Rectangle.Intersect(Kutu(e), pencere); if ((long)k.Width * k.Height > enb) { enb = (long)k.Width * k.Height; en = e; }
                }
                if (en != null) return en;
            }
            return Benzeyen(kok, pencere, kesin);
        }

        // Chrome, Edge ve Firefox <video> öğesine ad vermez, yalnız "grup" der. Video sayılan: süre çubuğunu taşıyan en küçük video biçimli grup;
        // denetimler gizliyse içi boş (yazısız, düğmesiz) en büyük video biçimli grup.
        IUIAutomationElement Benzeyen(IUIAutomationElement kok, Rectangle pencere, bool kesin)
        {
            var cubuklar = new List<Rectangle>(); IUIAutomationElementArray l; int n;
            if (kok.FindAll(4, cubuk, out l) == 0 && l != null && l.GetLength(out n) == 0)
                for (int i = 0; i < Math.Min(n, 60); i++) { IUIAutomationElement e; if (l.GetElement(i, out e) == 0 && e != null) { var k = Kutu(e); if (k.Width > 60) cubuklar.Add(k); } }
            if (kok.FindAll(4, grup, out l) != 0 || l == null || l.GetLength(out n) != 0) return null;
            IUIAutomationElement cubuklu = null, bosGrup = null; long enk = long.MaxValue, enb = 0;
            for (int i = 0; i < Math.Min(n, 1500) && !dur; i++)
            {
                IUIAutomationElement e; if (l.GetElement(i, out e) != 0 || e == null) continue;
                var k = Kutu(e); if (!VideoBicimi(k)) continue;
                var g = Rectangle.Intersect(k, pencere); if (g.Width < 200 || g.Height < 100) continue;
                long alan = (long)k.Width * k.Height;
                IUIAutomationElement ic;
                if (alan < enk && (cubuklar.Any(c => c.Width * 5 >= k.Width * 2 && c.Bottom > k.Y + k.Height / 2 && Rectangle.Inflate(k, 4, 4).Contains(c))
                    || (e.FindFirst(4, cubuk, out ic) == 0 && ic != null && Kutu(ic).IsEmpty))) { enk = alan; cubuklu = e; } // Firefox gizli denetimleri boyutsuz verir
                if (!kesin && alan > enb && IciBos(e)) { enb = alan; bosGrup = e; }
            }
            return cubuklu ?? bosGrup;
        }
        bool IciBos(IUIAutomationElement e)
        {
            IUIAutomationElementArray l; int n; if (e.FindAll(4, hepsi, out l) != 0 || l == null || l.GetLength(out n) != 0) return true;
            for (int i = 0; i < n; i++) { IUIAutomationElement c; if (i > 40 || l.GetElement(i, out c) == 0 && c != null && !Kutu(c).IsEmpty && !50026.Equals(Ozellik(c, 30003))) return false; }
            return true;
        }
        internal static bool VideoBicimi(Rectangle k) { return k.Width >= 240 && k.Height >= 130 && k.Width * 10 >= k.Height * 5 && k.Width * 10 <= k.Height * 27; }

        void Calis()
        {
            try { Hazirla(); } catch { oto = null; }
            IntPtr pencere = IntPtr.Zero; IUIAutomationElement video = null; long sonPencere = -10000, sonArama = -10000, sonKutu = -10000, ara = 1500; var saat = Stopwatch.StartNew();
            Rectangle fark = Rectangle.Empty, sonAlan = Rectangle.Empty; Rectangle? verilen = new Rectangle(-1, -1, 0, 0); bool verilenVideo = false; int bos = 0;
            while (!dur)
            {
                try
                {
                    long t = saat.ElapsedMilliseconds;
                    if (t - sonPencere > 400)
                    {
                        sonPencere = t; if (adlar.Count > 400) adlar.Clear();
                        var h = PencereBul();
                        if (h != pencere) { pencere = h; video = null; fark = Rectangle.Empty; sonArama = -10000; ara = 1500; }
                    }
                    Rectangle? r = null; bool vid = false;
                    if (pencere != IntPtr.Zero)
                    {
                        var a = Alan(pencere);
                        if (a.Size != sonAlan.Size) sonKutu = -10000;
                        sonAlan = a;
                        if (oto != null && video == null && t - sonArama > ara) { video = VideoBul(pencere, a); ara = video == null ? Math.Min(5000, ara + 500) : 1500; sonArama = saat.ElapsedMilliseconds; sonKutu = -10000; bos = 0; }
                        if (video != null && t - sonKutu > 150)
                        {
                            // Yer pencereye göre saklanır: pencere taşınırken video sorulmadan da birlikte gider
                            sonKutu = t; var k = Kutu(video); a = Alan(pencere); var kes = Rectangle.Intersect(k, a);
                            if (kes.Width >= 200 && kes.Height >= 100) { fark = new Rectangle(kes.X - a.X, kes.Y - a.Y, kes.Width, kes.Height); bos = 0; }
                            else if (++bos > 3) { fark = Rectangle.Empty; video = null; }
                        }
                        vid = !fark.IsEmpty;
                        r = vid ? Rectangle.Intersect(new Rectangle(a.X + fark.X, a.Y + fark.Y, fark.Width, fark.Height), a) : a;
                    }
                    if (!r.Equals(verilen) || vid != verilenVideo) { verilen = r; verilenVideo = vid; if (Yer != null) Yer(r, vid); }
                }
                catch (Exception) { video = null; fark = Rectangle.Empty; }
                Thread.Sleep(30);
            }
        }

        // ---- Altyazı yalnız video görünürken: başka sekmeye geçilince ya da videonun önüne başka pencere gelince şerit gizlenir ----
        public Action<bool> Gorunur; object seciliSekme;
        class Pencere { public string Baslik = "", Ev = "", Sekme = ""; public bool Video; public IUIAutomationElement Oge; public long Bakildi = -10000; }

        public void GorunurlukBaslat() { is_ = new Thread(GorunurlukCalis) { IsBackground = true, Name = "Sekme takibi" }; is_.SetApartmentState(ApartmentState.MTA); is_.Start(); }

        // Tarayıcının açık sekmesinin kimliği; başlık değişse de aynı kalır. Sekmesi olmayan pencerede boş.
        string SekmeKimligi(IUIAutomationElement kok)
        {
            IUIAutomationElementArray l; int n; if (kok.FindAll(4, seciliSekme, out l) != 0 || l == null || l.GetLength(out n) != 0) return "";
            for (int i = 0; i < Math.Min(n, 20); i++)
            {
                IUIAutomationElement e; if (l.GetElement(i, out e) != 0 || e == null || !50019.Equals(Ozellik(e, 30003))) continue;
                var no = Ozellik(e, 30000) as int[]; if (no != null) return string.Join(".", no.Select(x => x.ToString()).ToArray());
            }
            return "";
        }

        // Pencerenin (video biliniyorsa videonun) büyük bölümü tek bir pencerenin ardında mı
        internal static bool Ortulu(IntPtr pencere, Rectangle alan)
        {
            bool ortulu = false; ustte = ""; int ben = Process.GetCurrentProcess().Id;
            EnumWindows((h, p) =>
            {
                if (h == pencere) return false;
                int pid; if (!IsWindowVisible(h) || IsIconic(h)) return true; GetWindowThreadProcessId(h, out pid); if (pid == ben) return true;
                if ((GetWindowLong(h, -20) & 0x20) != 0) return true; // tıklama geçiren kaplama (ekran kaydı, overlay)
                int gizli; if (DwmGetWindowAttribute(h, 14, out gizli, 4) == 0 && gizli != 0) return true;
                var k = Rectangle.Intersect(Alan(h), alan); if (k.Width > 0) ustte += " " + h + Alan(h); if ((long)k.Width * k.Height * 10 < (long)alan.Width * alan.Height * 7) return true;
                ortulu = true; return false;
            }, IntPtr.Zero);
            return ortulu;
        }
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);

        void GorunurlukCalis()
        {
            try { Hazirla(); if (oto.CreatePropertyCondition(30079, true, out seciliSekme) != 0) return; } catch { return; } // öğrenilemiyorsa şerit hep görünür
            var p = new Dictionary<IntPtr, Pencere>(); bool verilen = true, ilk = true; var saat = Stopwatch.StartNew();
            while (!dur)
            {
                try
                {
                    var acik = Pencereler(false); bool gor = acik.Count == 0 && !p.Values.Any(x => x.Ev != "" || x.Video); // izlenecek pencere hiç olmadıysa gizlenmez
                    foreach (var h in p.Keys.ToList()) if (!IsWindow(h)) p.Remove(h);
                    foreach (var h in acik)
                    {
                        Pencere w; if (!p.TryGetValue(h, out w)) p[h] = w = new Pencere();
                        var sb = new StringBuilder(300); GetWindowText(h, sb, 300); var a = Alan(h); long t = saat.ElapsedMilliseconds;
                        if (sb.ToString() != w.Baslik || t - w.Bakildi > (w.Video ? 2000 : 1000))
                        {
                            w.Baslik = sb.ToString();
                            IUIAutomationElement kok; if (oto.ElementFromHandle(h, out kok) != 0 || kok == null) { gor = true; continue; }
                            w.Sekme = SekmeKimligi(kok); if (w.Sekme == "") w.Sekme = "-";
                            if (ilk) w.Ev = w.Sekme; // altyazı başlatıldığında açık olan sekme, içindeki video tanınmasa da izlenen sayılır
                            w.Oge = VideoBul(h, a, true); w.Video = w.Oge != null; w.Bakildi = saat.ElapsedMilliseconds;
                        }
                        if (!w.Video && w.Sekme != w.Ev) continue;
                        var alan = w.Video ? Rectangle.Intersect(Kutu(w.Oge), a) : a; if (alan.Width < 100 || alan.Height < 60) alan = a;
                        if (!Ortulu(h, alan)) gor = true;
                    }
                    gunluk = string.Join(" | ", acik.Select(h => h + " " + p[h].Baslik + " sekme " + p[h].Sekme + " ev " + p[h].Ev + " video " + p[h].Video).ToArray()) + " üstte" + ustte;
                    if (acik.Count > 0) ilk = false;
                    if (gor != verilen && !dur) { verilen = gor; if (Gorunur != null) Gorunur(gor); }
                }
                catch (Exception ex) { gunluk = ex.ToString(); }
                Thread.Sleep(200);
            }
        }
        [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);

        string gunluk = ""; static string ustte = ""; // yalnız --sekme denemesinde bakılır
        // Deneme için: şeridin görünüp görünmeyeceği (--sekme)
        internal static string SekmeDene(int sn, string program)
        {
            var sb = new StringBuilder(); var t = new VideoTakip { Program = program }; var saat = Stopwatch.StartNew();
            t.Gorunur = g => { lock (sb) sb.AppendLine((g ? "görünür" : "gizli") + " @" + saat.ElapsedMilliseconds); };
            t.GorunurlukBaslat();
            for (int i = 0; i < sn; i++) { Thread.Sleep(1000); lock (sb) sb.AppendLine("  " + saat.ElapsedMilliseconds + " " + t.gunluk); }
            t.Durdur(); lock (sb) return sb.ToString();
        }

        // Şeridin yeri: videonun hemen altı; ekranda yer yoksa (tam ekran) ya da istenirse videonun içinde altta
        internal static Rectangle SeritYeri(Rectangle v, int boy, bool ic, Rectangle ekran, int bosluk)
        {
            v = Rectangle.Intersect(v, ekran); boy = Math.Min(boy, Math.Max(60, ekran.Height / 2));
            int w = Math.Max(300, v.Width), x = Math.Max(ekran.X, Math.Min(ekran.Right - w, v.X + (v.Width - w) / 2));
            int y = ic || v.Bottom + boy > ekran.Bottom ? v.Bottom - boy - v.Height * bosluk / 100 : v.Bottom;
            return new Rectangle(x, Math.Max(ekran.Y, y), w, boy);
        }
        // Alt kenarı alt'ta duran şeridin, videonun altından yüzde uzaklığı
        internal static int Bosluk(Rectangle v, int alt) { return Math.Max(0, Math.Min(70, (int)Math.Round((v.Bottom - alt) * 100.0 / v.Height))); }
        // 1280 piksel genişlikte yazılar ayardaki boyunda
        internal static float Olcek(int genislik) { return Math.Max(0.45f, Math.Min(2f, genislik / 1280f)); }

        // Deneme için: pencerenin erişilebilirlik ağacı
        internal static string Dok(string program)
        {
            var sb = new StringBuilder(); var t = new VideoTakip { Program = program };
            try
            {
                t.Hazirla(); var h = t.PencereBul(); sb.AppendLine("koşul " + t.kosullar.Count + " pencere " + h + " " + Alan(h));
                IUIAutomationElement kok; int hr = t.oto.ElementFromHandle(h, out kok); sb.AppendLine("kök 0x" + hr.ToString("X") + " " + Ozellik(kok, 30012) + " " + Ozellik(kok, 30005));
                object c; hr = t.oto.CreatePropertyCondition(30016, true, out c); IUIAutomationElementArray l; int n = 0;
                for (int d = 0; d < 3; d++) { hr = kok.FindAll(4, c, out l); if (l != null) l.GetLength(out n); sb.AppendLine("öğe 0x" + hr.ToString("X") + " " + n); if (d < 2) { Thread.Sleep(1500); continue; }
                    for (int i = 0; i < Math.Min(n, 400); i++) { IUIAutomationElement e; l.GetElement(i, out e); var k = Kutu(e); if ((k.Width < 150 || k.Height < 80) && !50015.Equals(Ozellik(e, 30003))) continue; sb.AppendLine("  tür=" + Ozellik(e, 30003) + " yerel=" + Ozellik(e, 30004) + " id=" + Ozellik(e, 30011) + " sınıf=" + Ozellik(e, 30012) + " rol=" + Ozellik(e, 30101) + " ad=" + Ozellik(e, 30005) + " " + k + (VideoBicimi(k) ? " BİÇİM boş=" + t.IciBos(e) : "")); } }
            }
            catch (Exception ex) { sb.AppendLine(ex.ToString()); }
            return sb.ToString();
        }

        // Deneme için: pencerede bulunan alan (--takip)
        internal static string Dene(int sn, string program)
        {
            var sb = new StringBuilder(); var t = new VideoTakip { Program = program ?? "" }; var saat = Stopwatch.StartNew();
            t.Yer = (r, v) => { lock (sb) sb.AppendLine((v ? "video " : "pencere ") + (r.HasValue ? r.Value.X + "," + r.Value.Y + "," + r.Value.Width + "," + r.Value.Height : "yok") + " @" + saat.ElapsedMilliseconds); };
            t.Baslat(); Thread.Sleep(sn * 1000); t.Durdur(); Thread.Sleep(200); lock (sb) return sb.ToString();
        }
    }
}
