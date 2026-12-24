// Technoscope Canlı Altyazı · klavye kısayolları ve Stream Deck köprüsü
// by Kamil Özgen · Technoscope — MIT License
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Technoscope
{
    class KomutBilgi { public string Ad, Yazi; }

    static class Komutlar
    {
        // Ad: kısayol ayarında ve Stream Deck eklentisinde kullanılan değişmez ad
        public static KomutBilgi[] Hepsi
        {
            get
            {
                return new[]
                {
                    new KomutBilgi { Ad = "baslat", Yazi = Dil.T("Başlat / durdur", "Start / stop", "Start / Stopp") },
                    new KomutBilgi { Ad = "serit", Yazi = Dil.T("Şeridi göster / gizle", "Show / hide the bar", "Leiste ein / aus") },
                    new KomutBilgi { Ad = "ara", Yazi = Dil.T("Ara çeviri", "Preview", "Vorschau") },
                    new KomutBilgi { Ad = "orijinal", Yazi = Dil.T("Orijinal metin", "Original text", "Originaltext") },
                    new KomutBilgi { Ad = "dil", Yazi = Dil.T("Sonraki konuşulan dil", "Next spoken language", "Nächste gesprochene Sprache") },
                    new KomutBilgi { Ad = "hedef", Yazi = Dil.T("Sonraki altyazı dili", "Next subtitle language", "Nächste Untertitelsprache") },
                    new KomutBilgi { Ad = "kaynak", Yazi = Dil.T("Ses çıkışı / girişi", "Audio output / input", "Audioausgabe / -eingang") },
                    new KomutBilgi { Ad = "buyut", Yazi = Dil.T("Yazıyı büyüt", "Larger text", "Größere Schrift") },
                    new KomutBilgi { Ad = "kucult", Yazi = Dil.T("Yazıyı küçült", "Smaller text", "Kleinere Schrift") },
                    new KomutBilgi { Ad = "alt", Yazi = Dil.T("Alta yerleştir", "Move to bottom", "Nach unten") },
                    new KomutBilgi { Ad = "ust", Yazi = Dil.T("Üste yerleştir", "Move to top", "Nach oben") },
                    new KomutBilgi { Ad = "takip", Yazi = Dil.T("Videoyu takip et", "Follow the video", "Video folgen") },
                    new KomutBilgi { Ad = "kilit", Yazi = Dil.T("Şeridi kilitle", "Lock the bar", "Leiste sperren") },
                    new KomutBilgi { Ad = "temizle", Yazi = Dil.T("Altyazıyı temizle", "Clear subtitles", "Untertitel löschen") }
                };
            }
        }

        // ---- Tuş adları ----
        public static string Yaz(Keys k)
        {
            var l = new List<string>();
            if ((k & Keys.Control) != 0) l.Add("Ctrl"); if ((k & Keys.Alt) != 0) l.Add("Alt"); if ((k & Keys.Shift) != 0) l.Add("Shift");
            var t = k & Keys.KeyCode; l.Add(t >= Keys.D0 && t <= Keys.D9 ? ((char)t).ToString() : t.ToString()); return string.Join("+", l.ToArray());
        }
        public static Keys Oku(string s)
        {
            Keys k = Keys.None;
            foreach (var p in (s ?? "").Split('+'))
            {
                Keys t;
                if (p == "Ctrl") k |= Keys.Control; else if (p == "Alt") k |= Keys.Alt; else if (p == "Shift") k |= Keys.Shift;
                else if (p.Length == 1 && p[0] >= '0' && p[0] <= '9') k |= (Keys)p[0];
                else if (Enum.TryParse(p, out t)) k |= t;
            }
            return (k & Keys.KeyCode) == Keys.None ? Keys.None : k;
        }
        // Tek başına harf ya da rakam her yerde yazmayı bozardı: Ctrl / Alt ister; F tuşları tek başına olur
        public static bool Gecerli(Keys k)
        {
            var t = k & Keys.KeyCode;
            if (t == Keys.None || t == Keys.ControlKey || t == Keys.ShiftKey || t == Keys.Menu || t == Keys.LWin || t == Keys.RWin) return false;
            if (k == Keys.F1 || k == (Keys.Alt | Keys.F4) || k == (Keys.Alt | Keys.Tab)) return false;
            return t >= Keys.F1 && t <= Keys.F24 || (k & (Keys.Control | Keys.Alt)) != 0;
        }
    }

    // Tuşa basılınca kaydeden kutu; Sil / Geri tuşu boşaltır
    class TusKutusu : TextBox
    {
        public Keys Tus; public event Action Degisti;
        public TusKutusu() { ReadOnly = true; TextAlign = HorizontalAlignment.Center; Cursor = Cursors.Hand; ShortcutsEnabled = false; }
        public void Koy(Keys k) { Tus = k; Text = k == Keys.None ? "" : Komutlar.Yaz(k); }
        protected override bool ProcessCmdKey(ref Message m, Keys k)
        {
            if (k == Keys.Tab || k == (Keys.Shift | Keys.Tab) || k == Keys.F1 || k == (Keys.Alt | Keys.F4)) return base.ProcessCmdKey(ref m, k);
            if (k == Keys.Escape || k == Keys.Enter) { Parent.Focus(); return true; }
            if (k == Keys.Delete || k == Keys.Back) { Koy(Keys.None); if (Degisti != null) Degisti(); return true; }
            if (Komutlar.Gecerli(k)) { Koy(k); if (Degisti != null) Degisti(); }
            return true;
        }
    }

    static class SistemTusu
    {
        [DllImport("user32.dll", SetLastError = true)] static extern bool RegisterHotKey(IntPtr h, int no, int ek, int tus);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int no);
        public const int Ileti = 0x0312;
        public static bool Al(IntPtr h, int no, Keys k)
        {
            int ek = ((k & Keys.Alt) != 0 ? 1 : 0) | ((k & Keys.Control) != 0 ? 2 : 0) | ((k & Keys.Shift) != 0 ? 4 : 0) | 0x4000; // basılı tutunca tekrarlama
            try { return RegisterHotKey(h, no, ek, (int)(k & Keys.KeyCode)); } catch { return false; }
        }
        public static void Birak(IntPtr h, int no) { try { UnregisterHotKey(h, no); } catch { } }
    }

    // Stream Deck eklentisiyle konuşur. Yalnız bu bilgisayarda açık bir Windows borusu (named pipe): ağa kapı açmaz, tarayıcıdan ulaşılamaz.
    // Her satır bir JSON: gelen {"komut":"baslat","deger":""}, giden program durumu.
    class Kopru
    {
        internal const string BoruAdi = "technoscope-canli-altyazi";
        public Action<string, string> Komut; public Action<int> Bagli;
        readonly string ad; readonly List<Baglanti> l = new List<Baglanti>(); string son = "{}"; volatile bool dur; NamedPipeServerStream bekleyen;
        static readonly JavaScriptSerializer js = new JavaScriptSerializer();

        class Baglanti { public NamedPipeServerStream S; public readonly Queue<string> Q = new Queue<string>(); public readonly AutoResetEvent Var = new AutoResetEvent(false); public volatile bool Bitti; }

        public Kopru(string ad = BoruAdi) { this.ad = ad; }
        public void Baslat() { new Thread(Dinle) { IsBackground = true, Name = "Köprü" }.Start(); }

        void Dinle()
        {
            while (!dur)
            {
                try
                {
                    var s = bekleyen = new NamedPipeServerStream(ad, PipeDirection.InOut, 8, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 4096, 65536);
                    var i = s.BeginWaitForConnection(null, null); s.EndWaitForConnection(i);
                    if (dur) { s.Dispose(); return; }
                    var b = new Baglanti { S = s }; b.Q.Enqueue(son);
                    lock (l) l.Add(b); b.Var.Set(); Sayi();
                    new Thread(() => Oku(b)) { IsBackground = true }.Start(); new Thread(() => Yaz(b)) { IsBackground = true }.Start();
                }
                catch (Exception) { if (!dur) Thread.Sleep(500); }
            }
        }

        void Sayi() { int n; lock (l) n = l.Count; if (Bagli != null) Bagli(n); }

        void Oku(Baglanti b)
        {
            try
            {
                using (var r = new StreamReader(b.S, new UTF8Encoding(false), false, 1024, true))
                {
                    string s;
                    while (!dur && (s = r.ReadLine()) != null)
                    {
                        if (s.Length > 4000) break;
                        Dictionary<string, object> d; try { d = js.Deserialize<Dictionary<string, object>>(s); } catch { continue; }
                        object k, v; if (d == null || !d.TryGetValue("komut", out k) || !(k is string)) continue;
                        d.TryGetValue("deger", out v); if (Komut != null) Komut((string)k, v as string ?? "");
                    }
                }
            }
            catch { }
            b.Bitti = true; b.Var.Set(); lock (l) l.Remove(b); try { b.S.Dispose(); } catch { } if (!dur) Sayi();
        }

        void Yaz(Baglanti b)
        {
            try
            {
                while (!b.Bitti && !dur)
                {
                    b.Var.WaitOne();
                    while (true)
                    {
                        string s; lock (b.Q) { if (b.Q.Count == 0) break; s = b.Q.Dequeue(); }
                        var v = Encoding.UTF8.GetBytes(s + "\n"); b.S.Write(v, 0, v.Length); b.S.Flush();
                    }
                }
            }
            catch { }
        }

        // Değişen durumu bütün eklentilere yollar
        public void Bildir(object durum)
        {
            string s = js.Serialize(durum); if (s == son) return; son = s;
            lock (l) foreach (var b in l) { lock (b.Q) { b.Q.Clear(); b.Q.Enqueue(s); } b.Var.Set(); }
        }

        public void Durdur()
        {
            dur = true; lock (l) foreach (var b in l) { b.Bitti = true; b.Var.Set(); try { b.S.Dispose(); } catch { } }
            var s = bekleyen; try { if (s != null) s.Dispose(); } catch { }
        }
    }

    // ================= Ayar kayıtları =================
    class AyarKaydi { public string Ad; public string[] Satirlar; }

    // Adlandırılmış ayarlar; ana ayar dosyasının yanında
    class AyarKayitlari
    {
        readonly string dosya; public readonly List<AyarKaydi> L = new List<AyarKaydi>();
        public AyarKayitlari(string dosya) { this.dosya = dosya; Yukle(); }

        void Yukle()
        {
            try
            {
                if (!File.Exists(dosya)) return;
                AyarKaydi k = null; var s = new List<string>();
                Action bitir = () => { if (k != null) { k.Satirlar = s.ToArray(); L.Add(k); } s.Clear(); };
                foreach (var x in File.ReadAllLines(dosya, Encoding.UTF8))
                    if (x.StartsWith("KAYIT|")) { bitir(); k = new AyarKaydi { Ad = x.Substring(6) }; } else if (x.StartsWith("N|")) s.Add(x);
                bitir();
            }
            catch { }
        }
        void Kaydet()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dosya));
            string g = dosya + ".yeni"; File.WriteAllLines(g, L.SelectMany(k => new[] { "KAYIT|" + k.Ad }.Concat(k.Satirlar)).ToArray(), Encoding.UTF8);
            if (File.Exists(dosya)) File.Delete(dosya); File.Move(g, dosya);
        }

        public static string Temiz(string ad) { ad = (ad ?? "").Replace("\r", " ").Replace("\n", " ").Trim(); return ad.Length > 40 ? ad.Substring(0, 40).Trim() : ad; }
        public AyarKaydi Bul(string ad) { return L.FirstOrDefault(k => string.Equals(k.Ad, ad, StringComparison.CurrentCultureIgnoreCase)); }
        public void Yaz(string ad, string[] satirlar)
        {
            var k = Bul(ad); if (k == null) L.Add(k = new AyarKaydi { Ad = ad });
            k.Satirlar = satirlar; Kaydet();
        }
        public void Sil(string ad) { L.RemoveAll(k => k.Ad == ad); Kaydet(); }
        public void Adlandir(string ad, string yeni) { var k = Bul(ad); if (k == null) return; k.Ad = yeni; Kaydet(); }

        // Şeridi taşımak değişiklik sayılmaz; eski kayıtta olmayan yeni bir ayar da
        public static bool Ayni(string[] kayit, string[] simdi)
        {
            Func<string[], Dictionary<string, string>> s = l => { var d = new Dictionary<string, string>(); foreach (var x in l) { var a = x.Split(new[] { '|' }, 3); if (a.Length == 3 && a[1] != "serit" && a[1] != "bosluk") d[a[1]] = a[2]; } return d; };
            var k = s(kayit); var m = s(simdi); return k.All(x => !m.ContainsKey(x.Key) || m[x.Key] == x.Value);
        }
    }

    // Kısa soru penceresi: ad sorma ve üç düğmeli uyarı
    static class Soru
    {
        static Form Pencere(string metin, int boy, int yaziBoy = 40)
        {
            var f = new Form { Text = AnaForm.Baslik, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, Font = new Font("Segoe UI", 9.5f), AutoScaleMode = AutoScaleMode.Dpi, AutoScaleDimensions = new SizeF(96f, 96f), ClientSize = new Size(440, boy) };
            f.Controls.Add(new Label { Text = metin, Location = new Point(16, 16), Size = new Size(408, yaziBoy) }); return f;
        }
        static Button Dugme(Form f, string s, int x, int w, DialogResult r) { var b = new Button { Text = s, Location = new Point(x, f.ClientSize.Height - 44), Size = new Size(w, 30), DialogResult = r, FlatStyle = FlatStyle.System }; f.Controls.Add(b); return b; }

        public static string Ad(Form sahip, string metin, string ilk)
        {
            using (var f = AdPenceresi(metin, ilk))
                return f.ShowDialog(sahip) == DialogResult.OK && AyarKayitlari.Temiz(f.Controls["ad"].Text) != "" ? AyarKayitlari.Temiz(f.Controls["ad"].Text) : null;
        }
        internal static Form AdPenceresi(string metin, string ilk)
        {
            var f = Pencere(metin, 146, 32); var t = new TextBox { Name = "ad", Location = new Point(16, 54), Size = new Size(408, 26), Text = ilk, MaxLength = 40 }; f.Controls.Add(t);
            f.AcceptButton = Dugme(f, Dil.T("Tamam", "OK", "OK"), 218, 100, DialogResult.OK); f.CancelButton = Dugme(f, Dil.T("Vazgeç", "Cancel", "Abbrechen"), 324, 100, DialogResult.Cancel);
            Tema.Uygula(f); f.Shown += (o, e) => { t.Focus(); t.SelectAll(); }; return f;
        }

        // Yes: güncelle · No: güncelleme · Cancel: vazgeç
        public static DialogResult Guncelle(Form sahip, string ad)
        {
            using (var f = GuncellePenceresi(ad)) return f.ShowDialog(sahip);
        }
        internal static Form GuncellePenceresi(string ad)
        {
            var f = Pencere(Dil.T("“" + ad + "” kaydında değişiklik var. Güncellensin mi?", "“" + ad + "” has unsaved changes. Update it?", "„" + ad + "“ wurde geändert. Aktualisieren?"), 116);
            f.AcceptButton = Dugme(f, Dil.T("Güncelle", "Update", "Aktualisieren"), 16, 130, DialogResult.Yes);
            Dugme(f, Dil.T("Güncelleme", "Don't update", "Nicht aktualisieren"), 154, 150, DialogResult.No);
            f.CancelButton = Dugme(f, Dil.T("Vazgeç", "Cancel", "Abbrechen"), 312, 112, DialogResult.Cancel);
            Tema.Uygula(f); return f;
        }
    }
}
