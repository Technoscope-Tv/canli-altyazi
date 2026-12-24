// Dil öğrenenler için: fare orijinal metindeki bir kelimenin üstünde durunca o cümledeki anlamı küçük bir kutuda gösterilir.
// Anlamı bu bilgisayardaki çeviri modeli verir.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Technoscope
{
    // Ekrandaki bir orijinal metin ve içindeki bir kelime
    class YaziBlogu { public int Ust, Alt; public Satir S; public string Yazi, Tip; public float Punto; public bool Kalin, Sol; public RectangleF Yer; }
    class SeciliKelime
    {
        public Satir S; public string Metin; public int Bas, Boy; public Rectangle Yer, Cumle; // Metin: ekranda yazan · Yer, Cumle: kelimenin ve cümlesinin (çevirisiyle) ekrandaki yeri
        public string Yazi { get { return Metin.Substring(Bas, Boy); } }
        public bool Ayni(SeciliKelime k) { return k != null && k.S == S && k.Bas == Bas; }
    }

    static class KelimeAnlami
    {
        const string Talimat =
            "You are a {0} teacher. The learner speaks {1}. The learner points at one word of a {0} sentence, marked with [ ]. Explain only that word.\n" +
            "Answer with exactly two lines, nothing else:\n" +
            "Line 1: what the word means in this sentence, in {1}, one to four words. If it belongs to a separable verb, a reflexive verb or a fixed phrase, give the meaning of the whole verb or phrase.\n" +
            "Line 2: the {0} dictionary form. Noun: singular with its article, if {0} has articles, then a comma and the plural. Verb: infinitive. Other words: the word itself.";
        // Örnekler Almanca → Türkçe içindir; başka dillerde yönerge tek başına verilir
        static readonly string[][] Ornek =
        {
            new[] { "Sie freut [sich] auf den Urlaub.", "Tatili dört gözle bekliyor.", "dört gözle beklemek\nsich freuen auf" },
            new[] { "Sie [macht] das Fenster zu.", "Pencereyi kapatıyor.", "kapatmak\nzumachen" },
            new[] { "Die [Bücher] liegen auf dem Tisch.", "Kitaplar masanın üzerinde.", "kitaplar\ndas Buch, die Bücher" },
            new[] { "Wir treffen uns [trotzdem] heute.", "Yine de bugün buluşuyoruz.", "yine de\ntrotzdem" }
        };
        static readonly JavaScriptSerializer js = new JavaScriptSerializer();

        internal static string Istek(string kaynakMetin, int bas, int boy, string ceviri, string kaynak, string hedef)
        {
            var ileti = new List<object>(); Action<string, string> ekle = (rol, y) => ileti.Add(new Dictionary<string, object> { { "role", rol }, { "content", y } });
            Func<string, string, string> soru = (m, c) => "Sentence: " + m + "\nTranslation: " + c;
            ekle("system", string.Format(Talimat, Diller.Ingilizce(kaynak), Diller.Ingilizce(hedef)));
            if (kaynak == "de" && hedef == "tr") foreach (var o in Ornek) { ekle("user", soru(o[0], o[1])); ekle("assistant", o[2]); }
            ekle("user", soru(kaynakMetin.Substring(0, bas) + "[" + kaynakMetin.Substring(bas, boy) + "]" + kaynakMetin.Substring(bas + boy), ceviri));
            return js.Serialize(new Dictionary<string, object> { { "messages", ileti }, { "temperature", 0 }, { "max_tokens", 60 }, { "cache_prompt", true }, { "chat_template_kwargs", new Dictionary<string, object> { { "enable_thinking", false } } } });
        }

        // İlk satır anlam, ikincisi sözlük hâli (yoksa boş)
        internal static string[] Oku(string j)
        {
            var d = js.Deserialize<Dictionary<string, object>>(j); var c = (Dictionary<string, object>)((System.Collections.IList)d["choices"])[0];
            var l = (((Dictionary<string, object>)c["message"])["content"] as string ?? "").Split('\n').Select(x => x.Trim().Trim('*', '"')).Where(x => x != "").ToArray();
            return new[] { l.Length > 0 ? l[0] : "", l.Length > 1 ? l[1] : "" };
        }

        public static string[] Bak(Motor m, SeciliKelime k, string kaynak, string hedef)
        {
            return Oku(Http.Gonder("http://127.0.0.1:" + m.Port + "/v1/chat/completions", "application/json", Encoding.UTF8.GetBytes(Istek(k.Metin, k.Bas, k.Boy, k.S.Turkce, kaynak, hedef)), 20000));
        }
    }

    // Kelimenin yanındaki küçük kutu; fareyi ve odağı almaz
    class KelimeKutusu : Form
    {
        string kelime = "", anlam = "", sozluk = ""; Rectangle yer;
        readonly Font buyuk = new Font("Segoe UI Semibold", 15f), kucuk = new Font("Segoe UI", 11f);
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams { get { var c = base.CreateParams; c.ExStyle |= 0x08000000 | 0x00000080 | 0x00000008 | 0x20 | 0x00080000; return c; } } // NOACTIVATE | TOOLWINDOW | TOPMOST | TRANSPARENT | LAYERED
        public KelimeKutusu() { FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; DoubleBuffered = true; StartPosition = FormStartPosition.Manual; BackColor = Color.FromArgb(18, 26, 42); Opacity = 0.97; }
        protected override void Dispose(bool d) { if (d) { buyuk.Dispose(); kucuk.Dispose(); } base.Dispose(d); }

        public void Goster(Rectangle kelimeYeri, Rectangle cumle, string k, string a, string s)
        {
            yer = kelimeYeri; kelime = k; anlam = a; sozluk = s;
            int w, h; using (var g = CreateGraphics()) { var o = Olc(g); w = o.Width; h = o.Height; }
            var e = Screen.FromRectangle(yer).WorkingArea; int y = cumle.Top - h - 4; if (y < e.Top) y = cumle.Bottom + 4; // çeviriyi de kapatmaz
            Bounds = new Rectangle(Math.Max(e.Left, Math.Min(e.Right - w, yer.X + yer.Width / 2 - w / 2)), y, w, h);
            if (!Visible) Show(); Invalidate();
        }
        string Alt { get { return sozluk != "" ? sozluk : kelime; } }
        Size Olc(Graphics g) { var a = g.MeasureString(anlam, buyuk, 460); var b = g.MeasureString(Alt, kucuk, 460); return new Size((int)Math.Max(a.Width, b.Width) + 30, (int)(a.Height + b.Height) + 18); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit; float h = g.MeasureString(anlam, buyuk, 460).Height;
            using (var p = new Pen(Color.FromArgb(0, 130, 255))) g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
            using (var b = new SolidBrush(Color.White)) g.DrawString(anlam, buyuk, b, new RectangleF(14, 8, 460, 300));
            using (var b = new SolidBrush(Color.FromArgb(150, 195, 255))) g.DrawString(Alt, kucuk, b, new RectangleF(15, 9 + h, 460, 300));
        }
    }

    partial class AltyaziForm
    {
        public Action<SeciliKelime> KelimeSecildi; // fare bir kelimenin üstünde durdu; null: yazıdan ayrıldı
        readonly List<YaziBlogu> bloklar = new List<YaziBlogu>(); Satir yazilan;
        bool donuk; int duran, disarida; bool oynadi; Point sonFare; SeciliKelime secili; System.Windows.Forms.Timer kelimeSaati;
        public bool Donuk { get { return donuk; } } // fare kelimedeyken yazı değişmez

        void KelimeBasla() { kelimeSaati = new System.Windows.Forms.Timer { Interval = 50 }; kelimeSaati.Tick += (o, e) => KelimeTik(Control.MousePosition, Control.MouseButtons != MouseButtons.None); kelimeSaati.Start(); }

        internal void KelimeTik(Point ekran, bool basili)
        {
            var p = PointToClient(ekran); bool icinde = !sakli && Visible && bloklar.Count > 0 && RectangleF.Inflate(kap, 12, 8).Contains(p);
            if (!icinde) { oynadi = false; sonFare = ekran; if (donuk && ++disarida > 6) KelimeBirak(); return; }
            disarida = 0;
            if (ekran != sonFare) { oynadi = true; duran = 0; sonFare = ekran; } else duran++;
            if (basili || !oynadi || duran < 4) return; // yazı duran farenin altına geldiyse bir şey yapılmaz
            var k = KelimeBul(p); if (k == null || k.Ayni(secili)) return;
            donuk = true; secili = k; if (KelimeSecildi != null) KelimeSecildi(k);
        }
        void KelimeBirak() { donuk = false; secili = null; disarida = 0; if (KelimeSecildi != null) KelimeSecildi(null); Yenile(); }

        internal SeciliKelime KelimeBul(Point p)
        {
            foreach (var b in bloklar)
            {
                if (!b.Yer.Contains(p)) continue;
                var l = Kelimeler(b.Yazi); 
                using (var bm = new Bitmap(1, 1)) using (var e = Graphics.FromHwnd(IntPtr.Zero))
                {
                    bm.SetResolution(e.DpiX, e.DpiY);
                    using (var g = Graphics.FromImage(bm)) using (var f = Gorunum.Font_(b.Tip, b.Punto, b.Kalin)) using (var bic = new StringFormat { Alignment = b.Sol ? StringAlignment.Near : StringAlignment.Center })
                    {
                        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                        for (int i = 0; i < l.Count; i += 32) // GDI+ bir kerede en çok 32 aralık ölçer
                        {
                            var d = l.Skip(i).Take(32).ToArray(); bic.SetMeasurableCharacterRanges(d); var r = g.MeasureCharacterRanges(b.Yazi, f, b.Yer, bic);
                            for (int j = 0; j < r.Length; j++) { var k = r[j].GetBounds(g); r[j].Dispose(); if (RectangleF.Inflate(k, 2, 2).Contains(p)) return new SeciliKelime { S = b.S, Metin = b.Yazi, Cumle = RectangleToScreen(new Rectangle(0, b.Ust, Width, b.Alt - b.Ust)), Bas = d[j].First, Boy = d[j].Length, Yer = RectangleToScreen(Rectangle.Ceiling(k)) }; }
                        }
                    }
                }
            }
            return null;
        }

        // Noktalama işaretleri kelimeye katılmaz; tireli ve kesmeli kelime bölünmez
        internal static List<CharacterRange> Kelimeler(string s)
        {
            var l = new List<CharacterRange>(); int i = 0;
            while (i < s.Length)
            {
                if (!char.IsLetterOrDigit(s[i])) { i++; continue; }
                int b = i; while (i < s.Length && (char.IsLetterOrDigit(s[i]) || char.GetUnicodeCategory(s[i]) == System.Globalization.UnicodeCategory.NonSpacingMark || i + 1 < s.Length && "-'’".IndexOf(s[i]) >= 0 && char.IsLetterOrDigit(s[i + 1]))) i++;
                l.Add(new CharacterRange(b, i - b));
            }
            return l;
        }
    }

    partial class AnaForm
    {
        KelimeKutusu kutu; readonly Dictionary<string, string[]> anlamlar = new Dictionary<string, string[]>(); SeciliKelime bakilan; bool videoyuDurdurdu;

        void KelimeGoster(SeciliKelime k)
        {
            bakilan = k; var v = video;
            if (k == null)
            {
                if (kutu != null) kutu.Hide();
                if (videoyuDurdurdu && v != null) v.Komut("oynat()"); videoyuDurdurdu = false; return;
            }
            // Okumaya vakit kalsın: programın tarayıcısındaki video durur
            if (v != null && !videoyuDurdurdu && v.A != null && !v.A.Dur && !v.E.Bekliyor) { videoyuDurdurdu = true; v.Komut("dur()"); }
            // Sahibi şerit olan pencere hep onun önünde durur
            if (kutu == null || kutu.IsDisposed) kutu = new KelimeKutusu(); if (kutu.Owner != serit) kutu.Owner = serit;
            string hedef = cmbHedef.Kod, kaynak = k.S.DilKodu, ad = kaynak + ">" + hedef + "|" + k.Metin + "|" + k.Bas; string[] a;
            if (anlamlar.TryGetValue(ad, out a)) { kutu.Goster(k.Yer, k.Cumle, k.Yazi, a[0], a[1]); return; }
            kutu.Goster(k.Yer, k.Cumle, k.Yazi, "…", ""); var m = motorlar; if (m == null || m.Llama == null) return;
            new Thread(() =>
            {
                string[] c; bool iyi = true; try { c = KelimeAnlami.Bak(m.Llama, k, kaynak, hedef); if (c[0] == "") throw new Exception(); } catch { iyi = false; c = new[] { Dil.T("Anlamı alınamadı", "No meaning available", "Keine Bedeutung verfügbar"), "" }; }
                Ui(() => { if (iyi) { if (anlamlar.Count > 2000) anlamlar.Clear(); anlamlar[ad] = c; } if (bakilan == k && kutu != null) kutu.Goster(k.Yer, k.Cumle, k.Yazi, c[0], c[1]); });
            }) { IsBackground = true }.Start();
        }
    }
}
