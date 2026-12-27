// Saatin yanında çalışma ve Windows ile başlatma (Technoscope Deck'teki ile aynı)
using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Technoscope
{
    // Açılış ve kapanış seçimleri: ayar kayıtlarına girmez, "değişti" sayılmaz
    static class Acilis
    {
        public static bool Tepsi;   // çarpıya basınca saatin yanında çalışsın
        public static bool Saat;    // Windows açılışında saatin yanında başlasın
        public static void Yukle(string dosya)
        {
            try
            {
                if (!File.Exists(dosya)) return;
                foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                {
                    if (s == "AYAR|tepsi|1") Tepsi = true;
                    if (s == "AYAR|acilistepsi|1") Saat = true;
                }
            }
            catch { }
        }
    }

    static class WindowsBaslat
    {
        const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run", Onayli = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
        internal static string Ad = Guncelleme.KisayolAdi;
        public const string Arg = "--acilis";   // programı Windows'un açtığını belli eder
        static string Kayitli() { using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Run)) return k == null ? null : k.GetValue(Ad) as string; }
        public static bool Acik { get { try { return Kayitli() != null; } catch { return false; } } }
        internal static string Yol(string v) { v = v.Trim(); int i = v.StartsWith("\"") ? v.IndexOf('"', 1) : -1; return i > 0 ? v.Substring(1, i - 1) : v; }
        public static void Ayarla(bool ac)
        {
            using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(Run))
                if (ac) k.SetValue(Ad, "\"" + Application.ExecutablePath + "\" " + Arg); else k.DeleteValue(Ad, false);
            // Görev Yöneticisi'nden kapatılmışsa işaret yeniden açar
            if (ac) using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Onayli, true)) if (k != null) k.DeleteValue(Ad, false);
        }
        // Güncelleme exe'nin adını değiştirir: kayıt eski ya da artık olmayan dosyayı gösteriyorsa bu exe'ye çevrilir
        public static void Duzelt(string eski = null)
        {
            try
            {
                var v = Kayitli(); if (v == null) return;
                var yol = Yol(v);
                if (!File.Exists(yol) || eski != null && string.Equals(yol, eski, StringComparison.OrdinalIgnoreCase)) Ayarla(true);
            }
            catch { }
        }
    }

    partial class AnaForm
    {
        NotifyIcon tepsi; EventWaitHandle goster; System.Windows.Forms.Timer gosterSaat; bool cikiliyor;
        const string GosterAdi = "TechnoscopeCanliAltyazi.Goster";
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int pid);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr GetLastActivePopup(IntPtr h);

        // Program açıkken ikinci kez çalıştırılırsa ikinci kopya açılmaz, bu pencere öne gelir
        void IkinciAcilisiDinle()
        {
            goster = new EventWaitHandle(false, EventResetMode.AutoReset, GosterAdi);
            gosterSaat = new System.Windows.Forms.Timer { Interval = 300 };
            gosterSaat.Tick += (o, e) => { if (goster != null && goster.WaitOne(0)) AnaGoster(); };
            gosterSaat.Start();
            FormClosed += (o, e) => { gosterSaat.Dispose(); goster.Close(); goster = null; };
        }

        void AcilisKutulari()
        {
            IkinciAcilisiDinle();
            Func<string, int, bool, CheckBox> kutu = (yazi, y, secili) =>
            {
                var c = new CheckBox { Text = yazi, Location = new Point(16, y), AutoSize = true, Checked = secili, ForeColor = Tema.Metin };
                Controls.Add(c); return c;
            };
            var chkTepsi = kutu(Dil.T("Çarpıya basınca kapanmasın, saatin yanında çalışsın", "Close button keeps it running next to the clock", "Schließen: neben der Uhr weiterlaufen"), 732, Acilis.Tepsi);
            var chkBaslat = kutu(Dil.T("Windows ile başlat", "Start with Windows", "Mit Windows starten"), 751, !Demo && WindowsBaslat.Acik);
            var chkSaat = kutu(Dil.T("Windows açılışında saatin yanında başlasın", "At Windows start, stay next to the clock", "Beim Windows-Start neben der Uhr starten"), 770, Acilis.Saat);
            chkTepsi.CheckedChanged += (o, e) => { Acilis.Tepsi = chkTepsi.Checked; AyarlariKaydet(); };
            chkBaslat.CheckedChanged += (o, e) =>
            {
                try { WindowsBaslat.Ayarla(chkBaslat.Checked); }
                catch (Exception ex) { lblAltDurum.Text = Dil.T("Ayarlanamadı: ", "Could not set: ", "Konnte nicht eingestellt werden: ") + ex.Message; }
            };
            chkSaat.CheckedChanged += (o, e) => { Acilis.Saat = chkSaat.Checked; AyarlariKaydet(); };
            if (Program.Acilista)
            {
                Program.Acilista = false; Opacity = 0; // pencere görünüp kaybolmasın
                Shown += (o, e) => BeginInvoke((Action)(() => { TepsiyeKucult(); Opacity = 1; }));
            }
        }

        // Yalnız kullanıcının çarpısı gizler: güncelleme, Windows'un kapanması ve dil / tema yenilemesi kapatır
        internal static bool TepsiyeGider(CloseReason neden, bool secili, bool yeniliyor, bool cikis) { return secili && neden == CloseReason.UserClosing && !yeniliyor && !cikis; }

        void TepsiyeKucult()
        {
            Hide(); SeritGuncelle();
            if (tepsi == null)
            {
                var menu = new ContextMenuStrip();
                menu.Items.Add(Dil.T("Programı aç", "Open", "Öffnen"), null, (o, e) => AnaGoster());
                menu.Items.Add(Dil.T("Çıkış", "Exit", "Beenden"), null, (o, e) => TepsidenCik());
                tepsi = new NotifyIcon { Icon = Icon ?? SystemIcons.Application, Text = Guncelleme.KisayolAdi, ContextMenuStrip = menu, Visible = true };
                tepsi.MouseClick += (o, e) => { if (e.Button == MouseButtons.Left) AnaGoster(); };
            }
        }

        void TepsiKaldir()
        {
            if (tepsi != null)
            {
                var menu = tepsi.ContextMenuStrip; tepsi.Visible = false; tepsi.Dispose(); tepsi = null;
                if (menu != null && IsHandleCreated && !IsDisposed) BeginInvoke((Action)menu.Dispose); // menü kendi tıklaması bitmeden atılmasın
            }
        }

        void AnaGoster()
        {
            Show(); if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate(); TepsiKaldir(); SeritGuncelle();
            SetForegroundWindow(GetLastActivePopup(Handle)); // açık bir soru penceresi varsa o gelir
        }

        // Kaydedilmemiş ayar varsa pencere gelir ve sorulur
        void TepsidenCik()
        {
            if (!Demo && KayitDegisti) AnaGoster();
            cikiliyor = true; Close();
        }

        // Açık program varsa onu öne getirir. Öne geçme hakkı yeni başlatılan bu kopyadadır, açık olana devredilir
        internal static bool TepsidekiniGoster()
        {
            try { using (var h = EventWaitHandle.OpenExisting(GosterAdi)) { AllowSetForegroundWindow(-1); h.Set(); } return true; }
            catch { return false; }
        }

        // Derlemedeki otomatik test
        internal static void TepsiSina(Action<bool, string> k)
        {
            k(TepsiyeGider(CloseReason.UserClosing, true, false, false) && !TepsiyeGider(CloseReason.UserClosing, false, false, false)
                && !TepsiyeGider(CloseReason.WindowsShutDown, true, false, false) && !TepsiyeGider(CloseReason.ApplicationExitCall, true, false, false)
                && !TepsiyeGider(CloseReason.UserClosing, true, true, false) && !TepsiyeGider(CloseReason.UserClosing, true, false, true), "Çarpı yalnız seçiliyse saatin yanına küçültür");
            string ad = WindowsBaslat.Ad; WindowsBaslat.Ad = "Altyazı-deneme";
            try
            {
                WindowsBaslat.Ayarla(true); bool acik = WindowsBaslat.Acik; WindowsBaslat.Ayarla(false);
                k(acik && !WindowsBaslat.Acik && WindowsBaslat.Yol("\"C:\\a b\\x.exe\" --acilis") == "C:\\a b\\x.exe", "Windows ile başlat açılıp kapanır");
            }
            finally { WindowsBaslat.Ad = ad; }
            bool demo = Demo, tepsiydi = Acilis.Tepsi; Demo = true; Acilis.Tepsi = true;
            try
            {
                using (var f = new AnaForm { ShowInTaskbar = false })
                {
                    f.Show(); Application.DoEvents(); f.Close(); Application.DoEvents();
                    bool gizli = !f.IsDisposed && !f.Visible && f.tepsi != null && f.tepsi.Text == "Altyazı";
                    bool bulundu = TepsidekiniGoster(); var sa = System.Diagnostics.Stopwatch.StartNew();
                    while (!f.Visible && sa.ElapsedMilliseconds < 3000) { Application.DoEvents(); Thread.Sleep(20); }
                    k(gizli && bulundu && f.Visible && f.tepsi == null, "Çarpı gizler, ikinci açılış pencereyi geri getirir");
                    f.WindowState = FormWindowState.Minimized; Application.DoEvents();
                    bulundu = TepsidekiniGoster(); sa.Restart();
                    while (f.WindowState == FormWindowState.Minimized && sa.ElapsedMilliseconds < 3000) { Application.DoEvents(); Thread.Sleep(20); }
                    k(bulundu && f.WindowState == FormWindowState.Normal, "İkinci açılış simge durumundaki pencereyi geri getirir");
                    f.Close(); Application.DoEvents(); f.TepsidenCik(); Application.DoEvents();
                    k(f.IsDisposed, "Saatin yanından Çıkış programı kapatır");
                }
            }
            finally { Demo = demo; Acilis.Tepsi = tepsiydi; }
        }
    }
}
