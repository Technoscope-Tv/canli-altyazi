// Technoscope Canlı Altyazı · ana pencerenin sekmeleri, ayar kayıtları, kısayollar ve video takibi
// by Kamil Özgen · Technoscope — MIT License
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Technoscope
{
    partial class AnaForm
    {
        // ---- Sekmeler ----
        const int SekmeBoy = 550;
        readonly Panel[] sekme = new Panel[4]; readonly Button[] sekmeDugme = new Button[4]; int acikSekme; bool onde;
        TextBox txtTerim;

        void SekmeleriKur()
        {
            string[] ad = { Dil.T("Altyazı", "Subtitles", "Untertitel"), Dil.T("Görünüm", "Appearance", "Aussehen"), Dil.T("Kısayollar", "Shortcuts", "Tastenkürzel"), Dil.T("Genel", "General", "Allgemein") };
            for (int i = 0; i < 4; i++)
            {
                int k = i;
                sekme[i] = new Panel { Location = new Point(12, 157), Size = new Size(956, SekmeBoy), BorderStyle = BorderStyle.FixedSingle, Visible = i == 0 }; Controls.Add(sekme[i]);
                var b = sekmeDugme[i] = new Button { Text = ad[i], Location = new Point(12 + i * 112, 126), Size = new Size(110, 32), FlatStyle = FlatStyle.Flat, Tag = "sabit", Cursor = Cursors.Hand };
                b.FlatAppearance.BorderSize = 0; b.Click += (o, e) => SekmeAc(k); Controls.Add(b);
            }
            KayitSatiriniKur();
        }

        // Önde olmak, bu programın herhangi bir penceresinin önde olmasıdır: şeridin kendisi ya da soru penceresi açılınca çerçeve kapanmaz
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern int GetWindowThreadProcessId(IntPtr h, out int pid);
        static readonly int benim = System.Diagnostics.Process.GetCurrentProcess().Id;
        void OndeMi()
        {
            bool o; try { int pid; GetWindowThreadProcessId(GetForegroundWindow(), out pid); o = pid == benim; } catch (Exception) { o = ActiveForm != null; }
            if (o != onde) { onde = o; SeritGuncelle(); }
        }

        void SekmeyeKoy(int i, Control c) { c.Location = Point.Empty; c.Size = new Size(954, SekmeBoy - 2); sekme[i].Controls.Add(c); }

        internal void SekmeAc(int k)
        {
            acikSekme = k;
            for (int i = 0; i < 4; i++)
            {
                sekme[i].Visible = i == k; var b = sekmeDugme[i];
                b.BackColor = i == k ? Tema.Mavi : Tema.Koyu ? Tema.Dugme : Color.FromArgb(225, 231, 240); b.ForeColor = i == k ? Color.White : Tema.Metin;
                b.Font = new Font(i == k ? "Segoe UI Semibold" : "Segoe UI", 9.5f);
            }
            SeritGuncelle();
        }

        // ---- Diller, terimler, ses kaynağı: altyazı çalışırken de değişir ----
        void DilDegisti()
        {
            if (hat != null) { hat.KaynakDil = cmbKaynak.Kod; hat.HedefDil = cmbHedef.Kod; hat.DilDegisti(); if (video != null) video.E.Sifirla(); }
            if (!yukleniyor) AyarDegisti();
        }

        void TerimUygula()
        {
            var h = hat; if (h == null) return;
            h.T.Terimler = MetinIsi.TanimaTerimleri(G.Terim); h.C.Terimler = G.Terim;
        }

        string acikSes;
        void SesAc()
        {
            var h = hat; if (!calisiyor || h == null) return;
            if (video != null) { SesKapat(); acikSes = "video"; video.E.Sifirla(); return; } // ses video penceresinden gelir
            int k = rbGiris.Checked ? 1 : 0; string cihaz = SeciliCihaz(k), ad = k + "|" + cihaz;
            if (ses[k] != null && acikSes == ad) return;
            SesKapat(); acikSes = ad; sesHata[0] = sesHata[1] = null;
            SesYakalayici y = null;
            y = new SesYakalayici { Giris = k == 1, CihazId = cihaz == "" ? null : cihaz, Hata = x => { if (ses[k] == y) sesHata[k] = x; }, Veri = v => { if (ses[k] == y) h.B.Ekle(v); } };
            ses[k] = y; y.Baslat();
        }

        void SesKapat()
        {
            for (int i = 0; i < 2; i++)
            {
                var s = ses[i]; ses[i] = null; db[i] = -90; seviye[i].Invalidate();
                if (s != null) new Thread(s.Durdur) { IsBackground = true }.Start();
            }
        }

        // ---- Dosyaları denetle ----
        void DosyalariDenetle(int kalite)
        {
            indiriyor = true; iptal = false; cubuk.Value = 0; cubuk.Visible = true; btnIndir.Text = Dil.T("İptal", "Cancel", "Abbrechen"); BaslatYazisi();
            lblDosya.Text = Dil.T("Denetleniyor…", "Checking…", "Wird geprüft…");
            var l = Depo.Gerekli(kalite);
            new Thread(() =>
            {
                List<Dosya> bozuk = null; string hata = null; long son = 0; var saat = Stopwatch.StartNew();
                try
                {
                    bozuk = Depo.Denetle(l, (n, t) =>
                    {
                        if (saat.ElapsedMilliseconds - son < 200) return; son = saat.ElapsedMilliseconds;
                        Ui(() => { if (!indiriyor) return; cubuk.Value = (int)Math.Min(1000, n * 1000 / Math.Max(1, t)); lblDosya.Text = Dil.T("Denetleniyor: ", "Checking: ", "Wird geprüft: ") + Boyut(n) + " / " + Boyut(t); });
                    }, () => iptal);
                }
                catch (OperationCanceledException) { }
                catch (Exception ex) { hata = ex.Message; }
                Ui(() =>
                {
                    indiriyor = false; cubuk.Visible = false; DosyaDurumu(); BaslatYazisi();
                    if (hata != null) lblDosya.Text = "✕ " + hata;
                    else if (bozuk != null && bozuk.Count == 0) lblDosya.Text = Dil.T("✓ Dosyalar sağlam", "✓ All files are fine", "✓ Alle Dateien in Ordnung");
                    else if (bozuk != null) lblDosya.Text = Dil.T("Bozuk ya da eksik: ", "Damaged or missing: ", "Beschädigt oder fehlend: ") + string.Join(", ", bozuk.Select(d => d.Ad).ToArray());
                });
            }) { IsBackground = true }.Start();
        }

        // ---- Ayar kayıtları ----
        internal static readonly string KayitDosyasi = Path.Combine(Path.GetDirectoryName(AyarDosyasi), "CanliAltyazi-Kayitlar.txt");
        AyarKayitlari kayitlar; string seciliKayit = ""; ComboBox cmbKayit; Button btnGuncelle; Label lblDegisti; bool kayitKuruluyor;

        void KayitSatiriniKur()
        {
            kayitlar = Demo ? new AyarKayitlari("") : new AyarKayitlari(KayitDosyasi);
            if (Demo) { kayitlar.L.Add(new AyarKaydi { Ad = Dil.T("Teams toplantısı", "Teams meeting", "Teams-Besprechung"), Satirlar = new string[0] }); seciliKayit = kayitlar.L[0].Ad; }
            var tt = new ToolTip();
            lblDegisti = new Label { Location = new Point(470, 132), Size = new Size(74, 20), TextAlign = ContentAlignment.MiddleRight, ForeColor = Tema.Kirmizi, Tag = "sabit", Text = Dil.T("değişti", "changed", "geändert"), Visible = false };
            cmbKayit = new ComboBox { Location = new Point(548, 129), Size = new Size(176, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            tt.SetToolTip(cmbKayit, Dil.T("Kayıtlı ayarlar: seçince bütün ayarlar geri gelir", "Saved settings: choosing one restores everything", "Gespeicherte Einstellungen: Auswahl stellt alles wieder her"));
            cmbKayit.SelectedIndexChanged += (o, e) =>
            {
                if (kayitKuruluyor || cmbKayit.SelectedIndex < 0) return;
                if (cmbKayit.SelectedIndex == 0) { seciliKayit = ""; AyarDegisti(); } else KayitCagir(kayitlar.L[cmbKayit.SelectedIndex - 1].Ad, true);
            };
            btnGuncelle = new Button { Text = Dil.T("Güncelle", "Update", "Aktualisieren"), Location = new Point(730, 127), Size = new Size(100, 28), FlatStyle = FlatStyle.System, Enabled = false };
            tt.SetToolTip(btnGuncelle, Dil.T("Şimdiki ayarları seçili kaydın üstüne yazar", "Writes the current settings to the selected entry", "Überschreibt den gewählten Eintrag mit den aktuellen Einstellungen"));
            btnGuncelle.Click += (o, e) => KayitGuncelle();
            var btnSakla = new Button { Text = Dil.T("Sakla…", "Save…", "Speichern…"), Location = new Point(834, 127), Size = new Size(96, 28), FlatStyle = FlatStyle.System };
            btnSakla.Click += (o, e) => KayitSakla();
            var btnDiger = new Button { Text = "⋯", Location = new Point(934, 127), Size = new Size(34, 28), FlatStyle = FlatStyle.System };
            var menu = new ContextMenuStrip();
            var ad = menu.Items.Add(Dil.T("Yeniden adlandır…", "Rename…", "Umbenennen…"), null, (o, e) =>
            {
                string y = Soru.Ad(this, Dil.T("Yeni ad:", "New name:", "Neuer Name:"), seciliKayit); if (y == null || y == seciliKayit) return;
                var v = kayitlar.Bul(y); if (v != null && v.Ad != seciliKayit) { MessageBox.Show(this, Dil.T("Bu adda bir kayıt var.", "This name is already used.", "Dieser Name ist schon vergeben."), Baslik); return; }
                KayitIsle(() => { kayitlar.Adlandir(seciliKayit, y); seciliKayit = y; });
            });
            var sil = menu.Items.Add(Dil.T("Sil", "Delete", "Löschen"), null, (o, e) =>
            {
                if (MessageBox.Show(this, Dil.T("“" + seciliKayit + "” silinsin mi?", "Delete “" + seciliKayit + "”?", "„" + seciliKayit + "“ löschen?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                KayitIsle(() => { kayitlar.Sil(seciliKayit); seciliKayit = ""; });
            });
            btnDiger.Click += (o, e) => { ad.Enabled = sil.Enabled = seciliKayit != ""; menu.Show(btnDiger, new Point(0, btnDiger.Height)); };
            Controls.AddRange(new Control[] { lblDegisti, cmbKayit, btnGuncelle, btnSakla, btnDiger });
        }

        bool KayitDegisti { get { var k = seciliKayit == "" ? null : kayitlar.Bul(seciliKayit); return k != null && !AyarKayitlari.Ayni(k.Satirlar.Any(x => x.StartsWith("N|servis|")) ? k.Satirlar : k.Satirlar.Concat(new[] { "N|servis|0" }).ToArray(), AyarSatirlari()); } }

        void KayitlariGoster()
        {
            if (kayitlar.Bul(seciliKayit) == null) seciliKayit = "";
            kayitKuruluyor = true; cmbKayit.Items.Clear(); cmbKayit.Items.Add(Dil.T("(kayıtlı ayar yok)", "(no saved settings)", "(kein Eintrag)"));
            foreach (var k in kayitlar.L) cmbKayit.Items.Add(k.Ad);
            cmbKayit.SelectedIndex = 1 + kayitlar.L.FindIndex(k => k.Ad == seciliKayit); kayitKuruluyor = false;
            AyarDegisti();
        }

        // Herhangi bir ayar değişince: "değişti" yazısı ve Güncelle düğmesi
        void AyarDegisti()
        {
            if (yukleniyor || Demo || btnGuncelle == null) return;
            bool d = KayitDegisti; if (lblDegisti.Visible != d) lblDegisti.Visible = d; if (btnGuncelle.Enabled != (seciliKayit != "")) btnGuncelle.Enabled = seciliKayit != "";
        }

        void KayitIsle(Action a)
        {
            try { a(); } catch (Exception ex) { MessageBox.Show(this, Dil.T("Kaydedilemedi: ", "Could not save: ", "Speichern fehlgeschlagen: ") + ex.Message, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            KayitlariGoster(); AyarlariKaydet();
        }
        void KayitGuncelle() { if (seciliKayit != "") KayitIsle(() => kayitlar.Yaz(seciliKayit, AyarSatirlari())); }
        void KayitSakla()
        {
            string ad = Soru.Ad(this, Dil.T("Şimdiki ayarlar hangi adla saklansın?", "Save the current settings under which name?", "Unter welchem Namen speichern?"), ""); if (ad == null) return;
            var v = kayitlar.Bul(ad);
            if (v != null && MessageBox.Show(this, Dil.T("Bu adda bir kayıt var. Üstüne yazılsın mı?", "This name is already used. Overwrite it?", "Dieser Name ist schon vergeben. Überschreiben?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            KayitIsle(() => { kayitlar.Yaz(ad, AyarSatirlari()); seciliKayit = kayitlar.Bul(ad).Ad; });
        }

        // Güncellenmemiş değişiklik varsa sorar; false: vazgeçildi
        bool KayitSorulsun()
        {
            if (Demo || !KayitDegisti) return true;
            var s = Soru.Guncelle(this, seciliKayit); if (s == DialogResult.Yes) KayitGuncelle();
            return s == DialogResult.Yes || s == DialogResult.No;
        }

        void KayitCagir(string ad, bool sor)
        {
            var k = kayitlar.Bul(ad); if (k == null) return;
            if (sor && k.Ad != seciliKayit && !KayitSorulsun()) { KayitlariGoster(); return; }
            // Eski kayıtta çevirinin yeri yazmıyorsa internetsize dönülür: gizli bir toplantının metni farkında olunmadan dışarı gitmesin
            if (!k.Satirlar.Any(x => x.StartsWith("N|servis|"))) { bool y0 = yukleniyor; yukleniyor = true; cmbServis.SelectedIndex = 0; yukleniyor = y0; }
            AyarlariUygula(k.Satirlar); seciliKayit = k.Ad; ServisGoster(); ServisUygula();
            if (serit != null && !G.Takip) SeritiYerineKoy();
            DilDegisti(); TerimUygula(); BaslatYazisi(); SesAc(); GorunumDegisti(); KayitlariGoster(); AyarlariKaydet();
        }

        // ---- Videoyu takip et ----
        VideoTakip gorunen; VideoTakip takip; bool takipte, takipSirada; Rectangle? takipYer; readonly object takipKilit = new object();

        void TakipGuncelle()
        {
            // Şerit yalnız video görünürken: ses bir giriş aygıtından (mikrofon) geliyorsa izlenecek pencere yoktur
            bool izle = video == null && G.YalnizVideo && calisiyor && rbCikis.Checked && serit != null && !kapaniyor && !Demo; string prg = rbCikis.Checked ? SeciliCihaz(0) ?? "" : ""; prg = prg.StartsWith(ProgramSesi.On) ? prg.Substring(ProgramSesi.On.Length) : "";
            if (gorunen != null && (!izle || gorunen.Program != prg)) { gorunen.Durdur(); gorunen = null; if (serit != null) serit.Sakli = false; }
            if (izle && gorunen == null) { var s = gorunen = new VideoTakip { Program = prg }; s.Gorunur = x => Ui(() => { if (gorunen == s && serit != null) serit.Sakli = !x; }); s.GorunurlukBaslat(); }
            bool gerek = video == null && G.Takip && serit != null && !kapaniyor && !Demo;
            if (gerek && takip == null)
            {
                var t = takip = new VideoTakip();
                t.Yer = (r, v) =>
                {
                    lock (takipKilit) { takipYer = r; if (takipSirada) return; takipSirada = true; }
                    Ui(() => { lock (takipKilit) takipSirada = false; if (takip == t) TakipYerlestir(); });
                };
                t.Baslat();
            }
            else if (!gerek && takip != null) { takip.Durdur(); takip = null; takipYer = null; takipSirada = false; if (serit != null) SeritiYerineKoy(); }
            if (takip != null) { string c = rbCikis.Checked ? SeciliCihaz(0) : ""; takip.Program = c.StartsWith(ProgramSesi.On) ? c.Substring(ProgramSesi.On.Length) : ""; TakipYerlestir(); }
            if (serit == null) takipte = false;
        }

        void SeritiYerineKoy()
        {
            takipte = false; serit.Video = Rectangle.Empty; serit.Olcek = 1;
            bool gecerli = seritYer.Width >= 300 && Screen.AllScreens.Any(x => { var k = Rectangle.Intersect(x.WorkingArea, seritYer); return k.Width > 100 && k.Height > 40; });
            serit.Bounds = gecerli ? seritYer : SeritYeri(this, false);
        }

        void TakipYerlestir()
        {
            if (serit == null || takip == null || serit.Surukleniyor) return;
            Rectangle? r; lock (takipKilit) r = takipYer;
            if (!r.HasValue) { if (takipte) SeritiYerineKoy(); return; }
            var ekran = Screen.FromRectangle(r.Value).Bounds; var v = Rectangle.Intersect(r.Value, ekran); if (v.Width < 150) return;
            takipte = true; serit.Video = v; serit.Olcek = VideoTakip.Olcek(v.Width);
            var y = VideoTakip.SeritYeri(v, serit.TakipBoyu(), G.TakipIc, ekran, G.Bosluk); if (serit.Bounds != y) serit.Bounds = y;
        }

        // ---- Komutlar: klavye kısayolu ve Stream Deck aynı işi yapar ----
        static string Sonraki(string[] l, string simdi) { return l[(Array.IndexOf(l, simdi) + 1) % l.Length]; }

        void KomutIsle(string ad, string deger)
        {
            switch (ad)
            {
                case "baslat": if (indiriyor) return; if (deger == "ac" && (calisiyor || basliyor)) return; if (calisiyor || basliyor) Durdur(); else Baslat(); return;
                case "serit": G.Goster = !G.Goster; break;
                case "ara": G.Mod = G.Mod == 1 ? 2 : 1; break;
                case "orijinal": G.Orijinal.Goster = !G.Orijinal.Goster; break;
                case "kilit": G.Kilit = !G.Kilit; break;
                case "takip": G.Takip = !G.Takip; break;
                case "buyut": G.Buyut(2); break;
                case "kucult": G.Buyut(-2); break;
                case "alt": case "ust": if (G.Takip || video != null) return; if (serit != null) serit.Bounds = SeritYeri(serit, ad == "ust"); else seritYer = SeritYeri(this, ad == "ust"); break;
                case "temizle": if (serit != null) serit.Temizle(); return;
                case "dil": cmbKaynak.Kod = deger != "" ? deger : Sonraki(cmbKaynak.Kisa, cmbKaynak.Kod); return;
                case "hedef": cmbHedef.Kod = deger != "" ? deger : Sonraki(cmbHedef.Kisa, cmbHedef.Kod); return;
                case "kaynak": if (rbGiris.Checked) rbCikis.Checked = true; else rbGiris.Checked = true; return;
                case "kayit": KayitCagir(deger, false); return;
                case "servis": int n; if (int.TryParse(deger, out n) && n >= 0 && n < cmbServis.Items.Count) { cmbServis.SelectedIndex = n; DeckDenetle(); KopruBildir(true); } return;
                case "servisdene": DeckDenetle(); return;
                case "servisbaglan": DeckBaglan(); KopruBildir(true); return;
                default: return;
            }
            GorunumDegisti();
        }

        // ---- Kısayollar sekmesi ----
        readonly Dictionary<string, Keys> tuslar = new Dictionary<string, Keys>(); readonly Dictionary<string, TusKutusu> tusKutulari = new Dictionary<string, TusKutusu>();
        Label lblTus, lblDeck; bool tusAliniyor;

        void KisayollariKur(Panel p)
        {
            var l = Komutlar.Hepsi; int y = 12;
            p.Controls.Add(new Label { Text = Dil.T("Klavye kısayolları", "Keyboard shortcuts", "Tastenkürzel"), Location = new Point(12, y), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            p.Controls.Add(new Label { Text = Dil.T("Kutuya tıklayıp tuşlara basın. Başka programdayken de çalışır. Sil tuşu kutuyu boşaltır.", "Click a box and press the keys. Works in other programs too. Delete clears the box.", "In ein Feld klicken und Tasten drücken. Wirkt auch in anderen Programmen. Entf leert das Feld."), Location = new Point(12, y + 24), Size = new Size(930, 22), ForeColor = Color.FromArgb(60, 70, 85) });
            y += 56;
            for (int i = 0; i < l.Length; i++)
            {
                int s = i % 7, x = i < 7 ? 12 : 486; var b = l[i];
                p.Controls.Add(Et(b.Yazi, x, y + s * 34 + 3));
                var t = new TusKutusu { Location = new Point(x + 236, y + s * 34), Size = new Size(190, 26) }; tusKutulari[b.Ad] = t; p.Controls.Add(t);
                t.Enter += (o, e) => { tusAliniyor = true; TuslariBirak(); };
                t.Leave += (o, e) => { tusAliniyor = false; TuslariAl(); };
                t.Degisti += () =>
                {
                    if (t.Tus != Keys.None) foreach (var d in tusKutulari) if (d.Value != t && d.Value.Tus == t.Tus) { d.Value.Koy(Keys.None); tuslar.Remove(d.Key); } // aynı tuş iki işe verilmez
                    tuslar[b.Ad] = t.Tus; AyarlariKaydet();
                };
            }
            y += 7 * 34 + 4;
            lblTus = new Label { Location = new Point(12, y), Size = new Size(930, 22), Tag = "sabit", ForeColor = Tema.Kirmizi }; p.Controls.Add(lblTus);
            y += 28; p.Controls.Add(new Panel { Location = new Point(12, y), Size = new Size(930, 1), BackColor = Tema.Kenar, Tag = "sabit" }); y += 14;
            p.Controls.Add(new Label { Text = "Stream Deck", Location = new Point(12, y), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            lblDeck = new Label { Location = new Point(130, y + 2), Size = new Size(500, 22), Tag = "sabit", ForeColor = Tema.Ikincil }; p.Controls.Add(lblDeck); DeckYaz(0);
            p.Controls.Add(new Label { Text = Dil.T("Eklentide yukarıdaki işlerin hepsi, dil seçme ve kayıtlı ayarları geri çağırma için ayrı tuşlar vardır. Tuşlar o anki durumu gösterir. Program kapalıyken Başlat tuşu programı da açar.", "The plugin has keys for everything above, for choosing a language and for restoring saved settings. The keys show the current state. If the program is closed, the Start key opens it.", "Das Plug-in hat Tasten für alles oben, für die Sprachwahl und für gespeicherte Einstellungen. Die Tasten zeigen den aktuellen Zustand. Ist das Programm geschlossen, öffnet es die Start-Taste."), Location = new Point(12, y + 28), Size = new Size(930, 44), ForeColor = Color.FromArgb(60, 70, 85) });
            var btn = new Button { Text = Dil.T("Stream Deck eklentisini kur", "Install the Stream Deck plugin", "Stream-Deck-Plug-in installieren"), Location = new Point(12, y + 78), Size = new Size(260, 32), FlatStyle = FlatStyle.System };
            btn.Click += (o, e) => EklentiKur(); p.Controls.Add(btn);
            foreach (var t in tuslar) KutuyaKoy(t.Key, t.Value);
        }
        void KutuyaKoy(string ad, Keys k) { TusKutusu t; if (tusKutulari.TryGetValue(ad, out t)) t.Koy(k); }

        void TuslariBirak() { if (IsHandleCreated) for (int i = 0; i < tusKutulari.Count; i++) SistemTusu.Birak(Handle, 100 + i); }
        void TuslariAl()
        {
            if (!IsHandleCreated || Demo || kapaniyor) return;
            TuslariBirak(); var olmayan = new List<string>(); int i = 0;
            foreach (var b in Komutlar.Hepsi) { Keys k; if (tuslar.TryGetValue(b.Ad, out k) && k != Keys.None && !SistemTusu.Al(Handle, 100 + i, k)) olmayan.Add(Komutlar.Yaz(k)); i++; }
            lblTus.Text = olmayan.Count == 0 ? "" : Dil.T("Başka bir program kullanıyor, çalışmaz: ", "Used by another program, will not work: ", "Von einem anderen Programm belegt, wirkt nicht: ") + string.Join(", ", olmayan.ToArray());
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); if (lblTus != null) { foreach (var t in tuslar) KutuyaKoy(t.Key, t.Value); TuslariAl(); } }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == SistemTusu.Ileti && !tusAliniyor) { int i = m.WParam.ToInt32() - 100; var l = Komutlar.Hepsi; if (i >= 0 && i < l.Length) { KomutIsle(l[i].Ad, ""); return; } }
            base.WndProc(ref m);
        }

        // ---- Stream Deck ----
        Kopru kopru; int bildirSayac;
        void DeckYaz(int n) { lblDeck.Text = n > 0 ? Dil.T("✓ Eklenti bağlı", "✓ Plugin connected", "✓ Plug-in verbunden") : Dil.T("Eklenti bağlı değil", "Plugin not connected", "Plug-in nicht verbunden"); lblDeck.ForeColor = n > 0 ? Tema.Yesil : Tema.Ikincil; }

        void KopruyeBaglan()
        {
            if (Demo || Environment.OSVersion.Platform != PlatformID.Win32NT) return;
            try { Directory.CreateDirectory(Path.GetDirectoryName(AyarDosyasi)); File.WriteAllText(Path.Combine(Path.GetDirectoryName(AyarDosyasi), "CanliAltyazi-yol.txt"), Application.ExecutablePath, new UTF8Encoding(false)); } catch { } // eklenti programı buradan açar
            kopru = new Kopru { Komut = (k, d) => Ui(() => KomutIsle(k, d)), Bagli = n => Ui(() => DeckYaz(n)) }; KopruBildir(true); kopru.Baslat();
        }
        void KoprudenAyril() { if (kopru != null) { kopru.Durdur(); kopru = null; } }

        void KopruBildir(bool hemen = false)
        {
            if (kopru == null || !hemen && ++bildirSayac % 3 != 0) return;
            Func<string, object> dl = k => new { kod = k, ad = Diller.Ad(k) };
            kopru.Bildir(new
            {
                surum = 1, arayuz = Dil.Kodlar[Dil.K], calisiyor, basliyor = (bool)basliyor, serit = G.Goster, ara = G.AraGerek, orijinal = G.Orijinal.Goster, kilit = G.Kilit, takip = G.Takip,
                kaynak = rbGiris.Checked ? "giris" : "cikis", dil = dl(cmbKaynak.Kod), hedef = dl(cmbHedef.Kod), kayit = seciliKayit, degisti = lblDegisti.Visible, servis = Servis, servisDurum = DeckDurumu(), servisBilgi = DeckDurumu() == "bagli" ? deckBilgi : "",
                kayitlar = kayitlar.L.Select(k => k.Ad).ToArray(), diller = Diller.Hepsi.Select(d => dl(d.Kod)).ToArray()
            });
        }

        void EklentiKur()
        {
            try
            {
                string y = Path.Combine(Path.GetTempPath(), "com.technoscope.canlialtyazi.streamDeckPlugin");
                using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("eklenti.streamDeckPlugin")) using (var f = File.Create(y)) s.CopyTo(f);
                Process.Start(new ProcessStartInfo(y) { UseShellExecute = true });
                lblAltDurum.Text = Dil.T("Stream Deck kurulum penceresini açtı; orada Yükle'ye basın.", "Stream Deck opened its installer; press Install there.", "Stream Deck hat die Installation geöffnet; dort auf Installieren klicken.");
            }
            catch (System.ComponentModel.Win32Exception)
            {
                MessageBox.Show(this, Dil.T("Stream Deck programı bulunamadı. Önce Elgato'nun Stream Deck programını kurun (6.4 ya da yenisi).", "The Stream Deck software was not found. Install Elgato's Stream Deck software first (6.4 or later).", "Die Stream-Deck-Software wurde nicht gefunden. Bitte zuerst installieren (ab 6.4)."), Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }

    static partial class Program
    {
        // Video durup devam edince: boşta kalan bağlantı ölmüşse ya da hizmet "yavaşla" derse çeviri yerel modele düşmemeli
        static void BaglantiSinama(Action<bool, string> k)
        {
            var d = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0); d.Start(); int baglanti = 0, istek = 0; Func<int, int, string> davran = (b, i) => "200 OK";
            new System.Threading.Thread(() =>
            {
                try
                {
                    while (true)
                    {
                        var c = d.AcceptTcpClient(); int no = ++baglanti;
                        new System.Threading.Thread(() =>
                        {
                            try
                            {
                                using (c) using (var a = c.GetStream()) for (int sira = 1; ; sira++)
                                {
                                    string u = ""; int bas = -1, boy = 0; var t = new byte[8192];
                                    while (bas < 0 || u.Length < bas + boy)
                                    {
                                        int n = a.Read(t, 0, t.Length); if (n <= 0) return; u += System.Text.Encoding.GetEncoding(28591).GetString(t, 0, n);
                                        if (bas < 0 && u.Contains("\r\n\r\n")) { bas = u.IndexOf("\r\n\r\n") + 4; boy = int.Parse(System.Text.RegularExpressions.Regex.Match(u, @"Content-Length: (\d+)").Groups[1].Value); }
                                    }
                                    istek++; string s = davran(no, sira);
                                    if (s == "sus") { System.Threading.Thread.Sleep(15000); return; }
                                    if (s == "kapat") return;
                                    var g = System.Text.Encoding.UTF8.GetBytes(s == "200 OK" ? "{\"translations\":[{\"text\":\"Tamam\"}]}" : "{}");
                                    var h = System.Text.Encoding.ASCII.GetBytes("HTTP/1.1 " + s + "\r\nContent-Type: application/json\r\nContent-Length: " + g.Length + "\r\n\r\n"); a.Write(h, 0, h.Length); a.Write(g, 0, g.Length);
                                }
                            }
                            catch { }
                        }) { IsBackground = true }.Start();
                    }
                }
                catch { }
            }) { IsBackground = true }.Start();
            string yer = "http://127.0.0.1:" + ((System.Net.IPEndPoint)d.LocalEndpoint).Port;
            Func<string> cevir = null; Action yeni = () => { var x = new InternetCeviri(InternetCeviri.DeepL, "abc:fx") { DeepLAdres = yer }; cevir = () => x.Dene("Hallo", new Satir[0], "de", "tr", ""); };
            foreach (var olu in new[] { "sus", "kapat" })
            {
                yeni(); int ilk = baglanti + 1; davran = (b, i) => b <= ilk && i > 1 ? olu : "200 OK"; var sa = System.Diagnostics.Stopwatch.StartNew();
                bool bir = cevir() == "Tamam", iki = cevir() == "Tamam"; k(bir && iki && sa.ElapsedMilliseconds < 5000, "Ölü bağlantıdan sonra internetli çeviri sürer (" + olu + ", " + sa.ElapsedMilliseconds + " ms)");
            }
            foreach (var kod in new[] { "429 Too Many Requests", "503 Service Unavailable", "403 Forbidden" })
            {
                yeni(); davran = (b, i) => "200 OK"; bool bir = cevir() == "Tamam"; int bas = istek; davran = (b, i) => istek - bas <= 2 ? kod : "200 OK";
                k(bir && cevir() == "Tamam", "Geçici hatada internetli çeviri sürer (" + kod + ")");
            }
            d.Stop();
        }

        // v2.0 ile gelenlerin denemesi
        // Sahte hizmetle: istek biçimi, yanıt, hata ve yerel modele dönüş
        static void InternetSinama(Action<bool, string> k)
        {
            BaglantiSinama(k);
            var d = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0); d.Start(); string gelen = "", durum = "200 OK", yanit = "";
            var is_ = new System.Threading.Thread(() =>
            {
                try
                {
                    while (true) using (var c = d.AcceptTcpClient()) using (var a = c.GetStream())
                    {
                        var b = new List<byte>(); var t = new byte[8192]; int bas = -1, boy = 0;
                        while (bas < 0 || b.Count < bas + boy)
                        {
                            int n = a.Read(t, 0, t.Length); if (n <= 0) break; b.AddRange(t.Take(n)); string u = System.Text.Encoding.UTF8.GetString(b.ToArray());
                            if (bas < 0 && u.Contains("\r\n\r\n")) { bas = u.IndexOf("\r\n\r\n") + 4; boy = int.Parse(System.Text.RegularExpressions.Regex.Match(u, @"Content-Length: (\d+)").Groups[1].Value.PadLeft(1, '0')); }
                        }
                        gelen = System.Text.RegularExpressions.Regex.Unescape(System.Text.Encoding.UTF8.GetString(b.ToArray()).Replace("\\\"", "'")); var g = System.Text.Encoding.UTF8.GetBytes(yanit);
                        var h = System.Text.Encoding.ASCII.GetBytes("HTTP/1.1 " + durum + "\r\nContent-Type: application/json\r\nContent-Length: " + g.Length + "\r\nConnection: close\r\n\r\n"); a.Write(h, 0, h.Length); a.Write(g, 0, g.Length);
                    }
                }
                catch { }
            }) { IsBackground = true }; is_.Start();
            string yer = "http://127.0.0.1:" + ((System.Net.IPEndPoint)d.LocalEndpoint).Port; var once = new[] { new Satir { Kaynak = "Guten Tag.", Turkce = "İyi günler." } };
            var dl = new InternetCeviri(InternetCeviri.DeepL, " abc:fx ") { DeepLAdres = yer }; yanit = "{\"translations\":[{\"detected_source_language\":\"DE\",\"text\":\"Nasılsın?\"}]}";
            string s = dl.Dene("Wie geht's?", once, "de", "tr", "");
            k(s == "Nasılsın?" && gelen.StartsWith("POST /v2/translate ") && gelen.Contains("DeepL-Auth-Key abc:fx\r\n") && gelen.Contains("\"text\":[\"Wie geht's?\"]") && gelen.Contains("\"source_lang\":\"DE\",\"target_lang\":\"TR\"") && gelen.Contains("\"context\":\"Guten Tag.\""), "DeepL isteği ve yanıtı");
            yanit = "{\"character_count\":180118,\"character_limit\":1000000}"; string hak = dl.Hak(3000); k(gelen.StartsWith("GET /v2/usage ") && System.Text.RegularExpressions.Regex.Replace(hak, "[^0-9/]", "") == "819882/1000000", "DeepL kalan hak: " + hak);
            hak = InternetCeviri.HakOku("{\"character_count\":5947223,\"character_limit\":1000000000000,\"api_key_character_count\":636,\"api_key_character_limit\":1000}"); k(System.Text.RegularExpressions.Regex.Replace(hak, "[^0-9/]", "") == "364/1000", "DeepL anahtar sınırı: " + hak);
            yanit = "{\"character_count\":180118,\"character_limit\":1000000}"; string y1 = dl.Yokla(3000); k(gelen.StartsWith("GET /v2/usage ") && System.Text.RegularExpressions.Regex.Replace(y1, "[^0-9]", "") == "819882", "DeepL yoklaması: " + y1);
            var gy = new InternetCeviri(InternetCeviri.Gemini, "xyz") { GeminiAdres = yer }; yanit = "{}"; gy.Yokla(3000); k(gelen.StartsWith("GET /v1beta/models/gemini") && gelen.Contains("x-goog-api-key: xyz"), "Gemini yoklaması istek harcamaz");
            durum = "456 Quota"; yanit = "{\"message\":\"Quota exceeded\"}"; bool bitti = dl.Dene("Hallo", once, "de", "tr", "") == null && dl.Sorun != ""; durum = "200 OK"; gelen = "";
            k(bitti && dl.Dene("Hallo", once, "de", "tr", "") == null && gelen == "", "Hak bitince yerel çeviriye dönülür, yeniden sorulmaz");
            var ge = new InternetCeviri(InternetCeviri.Gemini, "xyz") { GeminiAdres = yer }; yanit = "{\"candidates\":[{\"content\":{\"role\":\"model\",\"parts\":[{\"text\":\"düşünce\",\"thought\":true},{\"text\":\"Nasılsın?\\n\"}]}}]}";
            string once1 = ge.Hak(0); s = ge.Dene("Wie geht's?", once, "de", "tr", "Yönerge"); string sonra1 = ge.Hak(0); k(once1 != sonra1 && System.Text.RegularExpressions.Regex.IsMatch(sonra1, "[1-9]"), "Gemini istek sayacı: " + sonra1);
            k(s == "Nasılsın?" && gelen.Contains(":generateContent ") && gelen.Contains("x-goog-api-key: xyz\r\n") && gelen.Contains("\"system_instruction\":{\"parts\":[{\"text\":\"Yönerge\"}]}") && gelen.Contains("{\"role\":\"model\",\"parts\":[{\"text\":\"İyi günler.\"}]}"), "Gemini isteği ve yanıtı");
            durum = "429 Too Many"; yanit = "{}"; k(ge.Dene("Hallo", once, "de", "tr", "") == null && ge.Sorun != "", "Hizmet sınırında yerel çeviriye dönülür"); d.Stop();
            k(InternetCeviri.DeepLKodu("en", true) == "EN-US" && InternetCeviri.DeepLKodu("en", false) == "EN" && InternetCeviri.DeepLKodu("no", true) == "NB" && InternetCeviri.DeepLYeri("a") == "https://api.deepl.com", "DeepL dil kodları ve adresi");
            string gizli = InternetCeviri.Sifrele("anahtar-1"); k(!gizli.Contains("anahtar") && InternetCeviri.Coz(gizli) == "anahtar-1", "Anahtar şifreli saklanır");
        }

        static void EkSinama(Action<bool, string> k)
        {
            int once = Dil.K; Dil.K = 0;
            var i1 = Diller.Ara("i"); k(i1.Any(d => d.Kod == "it") && i1.Any(d => d.Kod == "es") && i1.All(d => Diller.Duz(d.Tr)[0] == 'i') && !i1.Any(d => Diller.Sabit.Contains(d.Kod)), "Dil arama: \"i\" → " + string.Join(", ", i1.Select(d => d.Tr).ToArray()));
            k(Diller.Ara("İT")[0].Kod == "it" && Diller.Ara("french")[0].Kod == "fr" && Diller.Ara("españ")[0].Kod == "es" && Diller.Ara("cince")[0].Kod == "zh" && Diller.Ara("xyz").Count == 0, "Dil arama: ad, İngilizce ad, kendi adı");
            k(Diller.Hepsi.Select(d => d.Kod).Distinct().Count() == Diller.Hepsi.Count() && Diller.Hepsi.All(d => d.Tr != "" && d.En != "" && d.De != "" && d.Oz != ""), Diller.Hepsi.Count() + " dil");
            Dil.K = once;

            string tam, yarim; MetinIsi.Ayir("今日は天気です。明日は", out tam, out yarim); bool ok = tam == "今日は天気です。" && yarim == "明日は";
            MetinIsi.Ayir("यह काम करता है। और फिर", out tam, out yarim); k(ok && tam.EndsWith("।") && yarim != "", "Başka yazılarda cümle sonu");
            var c = new Ceviri { Terimler = AnaForm.VarsayilanTerim };
            InternetSinama(k);
            var kl = AltyaziForm.Kelimeler("Die Audio-Kreuzschiene, geht's?"); var ks = "Die Audio-Kreuzschiene, geht's?"; k(string.Join("|", kl.Select(x => ks.Substring(x.First, x.Length)).ToArray()) == "Die|Audio-Kreuzschiene|geht's", "Kelimelere ayırma");
            var gk = new Gorunum { Tek = true }; gk.Orijinal.Goster = true; using (var f = new AltyaziForm(gk) { Bounds = new Rectangle(0, 0, 900, 170) })
            {
                f.KesinEkle(new Satir { Kaynak = "Der neue Wagen wird morgen geliefert.", Turkce = "Yeni araç yarın teslim edilecek.", DilKodu = "de" }); f.Resim().Dispose();
                var gor = new List<string>(); for (int yy = 0; yy < 170; yy += 4) for (int x = 0; x < 900; x += 4) { var q = f.KelimeBul(new Point(x, yy)); if (q != null && !gor.Contains(q.Yazi)) gor.Add(q.Yazi); }
                SeciliKelime sk = null; for (int yy = 0; yy < 170 && sk == null; yy += 4) sk = f.KelimeBul(new Point(450, yy));
                using (var ku = new KelimeKutusu()) { ku.Goster(sk.Yer, sk.Cumle, "Wagen", "araç", "der Wagen, die Wagen"); k(!ku.Bounds.IntersectsWith(sk.Cumle) && sk.Cumle.Contains(sk.Yer) && sk.Cumle.Height > sk.Yer.Height * 2, "Anlam kutusu cümleyi ve çevirisini kapatmaz: " + ku.Bounds + " " + sk.Cumle); }
                f.KesinEkle(new Satir { Kaynak = "Das Zimmer hat 11 Quadratmeter.", Turkce = "Oda 11 metrekare.", DilKodu = "de" }); f.Resim().Dispose(); bool elf = false; for (int yy = 0; yy < 170; yy += 4) for (int x = 0; x < 900; x += 4) { var q = f.KelimeBul(new Point(x, yy)); if (q != null && q.Yazi == "elf") elf = true; }
                string sd = SayiYazi.Dene(); k(elf && sd == "", "Almanca sayılar yazıyla " + sd);
                k(gor.Count == 6 && gor.Contains("Wagen") && gor.Contains("geliefert"), "Farenin altındaki kelime bulunur: " + string.Join(" ", gor.ToArray()));
            }
            k(KelimeAnlami.Oku("{\"choices\":[{\"message\":{\"content\":\"teslim edilmek\\nausliefern\"}}]}").SequenceEqual(new[] { "teslim edilmek", "ausliefern" }) && KelimeAnlami.Istek("Er kommt an.", 3, 5, "Geliyor.", "de", "tr").Contains("Er [kommt] an."), "Kelime anlamı isteği ve cevabı");
            k(Hat.Cumleler("Good morning. PTP failed, so two cameras stopped. And then").SequenceEqual(new[] { "Good morning.", "PTP failed, so two cameras stopped.", "And then" }), "Birlikte tanınan cümleler ayrılır");
            var ss = new SesSaati(); var pp = new float[4096]; bool so = ss.Duzelt(pp, 10.256) == pp && ss.Duzelt(pp, 10.512) == pp && ss.Duzelt(pp, 10.512) == pp && ss.Duzelt(pp, 10.512) == null; // takılınca fazlası atılır
            var sg = ss.Duzelt(pp, 11.768); k(so && sg != null && Math.Abs(sg.Length - 4096 - 12000) < 4200, "Video takılınca sesin saati kaymaz");
            var kk = Tanima.Oku("{\"language\":\"german\",\"segments\":[{\"text\":\" Das\",\"start\":0.1,\"end\":0.4,\"avg_logprob\":-2,\"words\":[{\"word\":\" Das\",\"start\":0.1,\"end\":0.4}]},{\"text\":\" Quadratmeter.\",\"start\":3.1,\"end\":4.0,\"avg_logprob\":-0.1,\"words\":[{\"word\":\" Quadrat\",\"start\":0.5,\"end\":0.9},{\"word\":\"meter\",\"start\":0.9,\"end\":1.3},{\"word\":\".\",\"start\":1.3,\"end\":1.4}]}]}", true);
            k(kk.Metin == "Das Quadratmeter." && kk.Kelimeler.Count == 2 && kk.Kelimeler[1].Bitis == 4.0 && (Hat.Basladi(new List<DateTime> { AnaForm.VideoSifir, AnaForm.VideoSifir.AddSeconds(3) }, 2) - AnaForm.VideoSifir).TotalSeconds > 2, "Sessizlikten sonraki kelime öne kaymaz");
            k(Hat.Cumleler("Ich arbeite morgen von 8 bis 12 und das Training ist von 2 bis 4. Und du, Navin, wann hast du morgen Uni? Am 3. Mai im 4. Stock bis 5. Juni.").SequenceEqual(new[] { "Ich arbeite morgen von 8 bis 12 und das Training ist von 2 bis 4.", "Und du, Navin, wann hast du morgen Uni?", "Am 3. Mai im 4. Stock bis 5. Juni." }), "Sayıyla biten cümle sonrakinden ayrılır");
            var ug = new Gorunum { Tek = true }; ug.Ceviri.Punto = 34; ug.Orijinal.Punto = 26; ug.Orijinal.Goster = true; ug.Ceviri.Renk = Color.Red; using (var f = new AltyaziForm(ug) { Bounds = new Rectangle(0, 0, 900, 170), Esli = true })
            {
                string uzun = "Yarın sekizden on ikiye kadar çalışacağım ve öğle yemeğinden sonra voleybol antrenmanım var, antrenman da ikiden dörde kadar sürüyor."; f.KesinEkle(new Satir { Kaynak = "Ich arbeite morgen von 8 bis 12 und nach dem Mittagessen habe ich Volleyballtraining und das Training ist von 2 bis 4.", Turkce = uzun, DilKodu = "de" });
                f.Height = f.TakipBoyu(); using (var b = f.Resim()) { int ilk = -1; for (int yy = 0; yy < b.Height && ilk < 0; yy++) for (int x = 0; x < b.Width; x += 2) { var c1 = b.GetPixel(x, yy); if (c1.R > 150 && c1.G < 60) { ilk = yy; break; } } k(ilk >= 4 || f.Height > 170 && ilk < 0, "Uzun cümle şeride sığar: boy " + f.Height + ", ilk yazı pikseli " + ilk); }
            }
            k(VideoForm.EsgudumDene() && VideoForm.Anahtar("https://www.youtube.com/watch?t=5&v=aB-1&list=x") == "yt:aB-1" && VideoForm.Adres("youtu.be/abc") == "https://youtu.be/abc" && VideoForm.Adres("tagesschau heute").EndsWith("=tagesschau%20heute") && AnaForm.Siradaki(new List<Satir> { new Satir { Bas = AnaForm.VideoSifir.AddSeconds(2) }, new Satir { Bas = AnaForm.VideoSifir.AddSeconds(9) } }, 8) == 0, "Video penceresi: iki kopyanın eşlenmesi, adres kutusu");
            k(Hat.Sakin("", "", "Ona dün") == "" && Hat.Sakin("", "Ona dün söyledim,", "Ona dün söyledim ki biz") == "Ona dün söyledim" && Hat.Sakin("Ona dün söyledim", "Ona dün söyledim ki", "Ona dün yeni aracı") == "Ona dün söyledim" && Hat.Sakin("Ona dün söyledim", "Ona dün yeni aracı ancak", "Ona dün yeni aracı ancak haftaya") == "Ona dün yeni aracı ancak", "Ara çeviri yalnız kesinleşen kelimeleri yazar");
            var tg = new Gorunum { Tek = true, Opak = 0 }; using (var f = new AltyaziForm(tg) { Bounds = new Rectangle(0, 0, 900, 170) })
            {
                tg.Ceviri.Renk = Color.Red; tg.Ara.Renk = tg.Orijinal.Renk = Color.Lime;
                Func<int[]> sat = () => { using (var b = f.Resim()) { int en = 0, bas = -1, ye = 0, sol = 900; for (int yy = 0; yy < b.Height; yy++) { bool dolu = false; for (int x = 0; x < b.Width; x++) { var px = b.GetPixel(x, yy); if (px.A < 120) continue; if (px.G > 150) ye++; if (px.R > 150) { dolu = true; sol = Math.Min(sol, x); } } if (dolu && bas != yy - 1) en++; if (dolu) bas = yy; } return new[] { en, ye, sol }; } };
                var eski = new Satir { Kaynak = "AAAA", Turkce = "HHHH" }; var son = new Satir { Kaynak = "BBBB", Turkce = "HHHHHHHHHHHHHHHHHHHHHHHH" }; f.KesinEkle(eski); f.KesinEkle(son); eski.Yazildi = DateTime.MinValue; var s1 = sat();
                f.GeciciKoy(new Satir { Kaynak = "CC", Turkce = "" }); var s2 = sat(); f.GeciciKoy(new Satir { Kaynak = "CC", Turkce = "HH" }); var s3 = sat(); son.Yazildi = DateTime.MinValue; var s4 = sat(); f.GeciciKoy(null); var s5 = sat();
                k(s1[0] == 1 && s2.SequenceEqual(s1) && s3[0] == 2 && s4[0] == 1 && s4[1] == 0 && s4[2] > s1[2] + 50 && s5.SequenceEqual(s1), "Yalnız şu anki cümle: önceki, süresi dolunca kaybolur");
            }
            foreach (var f in new[] { Soru.AdPenceresi("Ad?", "Kamil"), Soru.GuncellePenceresi("Kamil") }) using (f)
            {
                f.CreateControl(); var l = f.Controls.Cast<Control>().ToList();
                k(l.All(a => f.ClientRectangle.Contains(a.Bounds) && l.All(b => a == b || !a.Bounds.IntersectsWith(b.Bounds))), "Soru penceresinde öğeler birbirini kapatmaz");
            }
            Func<string, Taninan> tan = m => { var t = new Taninan { Metin = m, DilKodu = "de" }; double z = 0; foreach (var w in m.Split(' ')) t.Kelimeler.Add(new Kelime { Yazi = " " + w, Bitis = z += 0.4 }); return t; };
            double bt; var yc = tan("Ich habe ihm gesagt, dass wir morgen nicht kommen können und dass er allein fahren muss");
            k(yc.SonYanCumle(99, false, out bt) == "Ich habe ihm gesagt," && Math.Abs(bt - 1.6) < 0.01 && yc.SonYanCumle(99, true, out bt) == "Ich habe ihm gesagt, dass wir morgen nicht kommen können" && yc.SonYanCumle(1, true, out bt) == null && tan("Ja, das ist so gut").SonYanCumle(99, true, out bt) == null, "Uzun cümle yan cümlesinden bölünür");
            k(c.Sistem("fr", "de").Contains("from French into natural, idiomatic German") && !c.Sistem("en", "de").Contains("=router") && c.Sistem("en", "tr").Contains("=router"), "Çeviri yönergesi dile göre");

            string g = Path.Combine(Path.GetTempPath(), "technoscope-kayit-" + Guid.NewGuid().ToString("N") + ".txt");
            try
            {
                var a = new AyarKayitlari(g); a.Yaz("Teams toplantısı", new[] { "N|opak|10", "N|terim|a|b", "N|serit|1,2,3,4" }); a.Yaz("YouTube", new[] { "N|opak|20" }); a.Adlandir("YouTube", "Film");
                var b = new AyarKayitlari(g); var s = b.Bul("teams toplantısı");
                k(b.L.Count == 2 && s != null && s.Satirlar[1] == "N|terim|a|b" && b.Bul("Film") != null, "Ayar kaydı saklanıp geri okunur");
                k(AyarKayitlari.Ayni(s.Satirlar, new[] { "N|opak|10", "N|terim|a|b", "N|serit|9,9,9,9", "N|yeni|1" }) && !AyarKayitlari.Ayni(s.Satirlar, new[] { "N|opak|11", "N|terim|a|b" }), "Değişiklik fark edilir, şeridi taşımak sayılmaz");
                b.Sil("Film"); k(new AyarKayitlari(g).L.Count == 1, "Ayar kaydı silinir");
            }
            finally { if (File.Exists(g)) File.Delete(g); }

            var tus = Keys.Control | Keys.Alt | Keys.D5;
            k(Komutlar.Yaz(tus) == "Ctrl+Alt+5" && Komutlar.Oku("Ctrl+Alt+5") == tus && Komutlar.Oku("F13") == Keys.F13 && !Komutlar.Gecerli(Keys.A) && Komutlar.Gecerli(Keys.F9) && !Komutlar.Gecerli(Keys.Control | Keys.ControlKey), "Kısayol yazılıp okunur");

            var bk = new DilBekcisi(); var an = DateTime.UtcNow;
            bool dIlk = bk.Zamani(an, 6) && bk.Bak(an, "de", "en", 0.97, 0.01) == null, erken = !bk.Zamani(an.AddSeconds(1), 6) && bk.Zamani(an.AddSeconds(2), 6);
            k(dIlk && erken && bk.Bak(an, "de", "en", 0.95, 0.02) == "en" && bk.Bak(an, "de", "en", 0.95, 0.02) == null && bk.Bak(an, "de", "nl", 0.5, 0.3) == null && bk.Bak(an, "de", "de", 0.9, 0.9) == "" && bk.Bak(an, "de", "de", 0.9, 0.9) == null, "Yanlış dil iki bakışta uyarılır, doğru dil dönünce kalkar");
            var yd = Tanima.Oku("{\"language\":\"german\",\"language_probabilities\":{\"de\":0.02,\"en\":0.96},\"segments\":[]}", false, "de");
            k(yd.DuyulanDil == "en" && yd.DuyulanPay > 0.9 && yd.SeciliPay < 0.05, "Dil olasılıkları okunur");

            var ek = new Rectangle(0, 0, 1920, 1080);
            var alt = VideoTakip.SeritYeri(new Rectangle(100, 100, 800, 450), 100, false, ek, 12); var tamEkran = VideoTakip.SeritYeri(ek, 150, false, ek, 12); var ic = VideoTakip.SeritYeri(new Rectangle(100, 100, 800, 450), 100, true, ek, 12);
            k(alt == new Rectangle(100, 550, 800, 100) && tamEkran.Bottom == 1080 - 129 && tamEkran.Width == 1920 && ic.Bottom == 550 - 54 && ic.Y > 100, "Şerit videonun altına, tam ekranda içine oturur");
            k(VideoTakip.Bosluk(ek, tamEkran.Bottom) == 12 && VideoTakip.Bosluk(ek, 1200) == 0 && VideoTakip.Bosluk(ek, 100) == 70, "Sürüklenen şeridin yeri yüzde olarak saklanır");

            if (Environment.OSVersion.Platform != PlatformID.Win32NT) return;
            string boru = "technoscope-deneme-" + Guid.NewGuid().ToString("N"); string gelen = null; var bekle = new ManualResetEvent(false); var kp = new Kopru(boru) { Komut = (x, d) => { gelen = x + "=" + d; bekle.Set(); } };
            kp.Bildir(new { a = 1 }); kp.Baslat();
            try
            {
                using (var p = new System.IO.Pipes.NamedPipeClientStream(".", boru, System.IO.Pipes.PipeDirection.InOut, System.IO.Pipes.PipeOptions.Asynchronous))
                {
                    p.Connect(5000); var r = new StreamReader(p, Encoding.UTF8); string s1 = r.ReadLine(); kp.Bildir(new { a = 2 }); string s2 = r.ReadLine();
                    var v = Encoding.UTF8.GetBytes("bozuk\n{\"komut\":\"dil\",\"deger\":\"it\"}\n"); p.Write(v, 0, v.Length); p.Flush();
                    k(s1 == "{\"a\":1}" && s2 == "{\"a\":2}" && bekle.WaitOne(5000) && gelen == "dil=it", "Stream Deck köprüsü iki yönlü çalışır");
                }
            }
            finally { kp.Durdur(); }
        }
    }
}
