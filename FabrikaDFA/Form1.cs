using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Fabrikadfa
{
    public partial class Form1 : Form
    {
        static readonly Color Bg  = Color.FromArgb(7,  16, 31);    // #07101f
        static readonly Color Pnl = Color.FromArgb(13, 28, 53);    // #0d1c35
        static readonly Color Crd = Color.FromArgb(16, 24, 42);    // card bg
        static readonly Color Brd = Color.FromArgb(36, 52, 78);    // rgba(255,255,255,.08)
        static readonly Color Acc = Color.FromArgb(74, 222, 128);  // #4ade80 lime
        static readonly Color Prp = Color.FromArgb(139, 92, 246);  // #8b5cf6 purple
        static readonly Color Skb = Color.FromArgb(56, 189, 248);  // #38bdf8 sky
        static readonly Color Grn = Color.FromArgb(34, 197, 94);   // #22c55e emerald
        static readonly Color Rd  = Color.FromArgb(244, 63, 94);   // #f43f5e rose
        static readonly Color Ylw = Color.FromArgb(245, 158, 11);  // #f59e0b gold
        static readonly Color Txt = Color.FromArgb(240, 246, 255); // #f0f6ff
        static readonly Color Mtd = Color.FromArgb(148, 163, 184); // #94a3b8

        string mevcutDurum = "q0";
        List<string> girisDizisi = new();
        int toplamAdim, toplamTest, toplamKabul, toplamRed;
        HashSet<string> ziyaretEdilen = new() { "q0" };
        HashSet<string> gecisEdilen   = new();

        readonly Dictionary<string, string> durumAd = new()
        {
            {"q0","Sistem Bekleme"},{"q1","Stok Kontrolü"},{"q2","Tedarik Beklentisi"},
            {"q3","Hammadde Hazır"},{"q4","Hammadde Yüklendi"},{"q5","Aktif Üretim"},
            {"q6","Bakım Modu"},{"q7","Üretim Tamamlandı"},{"q8","Test Aşaması"},
            {"q9","Hata Değerlendirme"},{"q10","Yeniden İşleme"},{"q11","HURDA — RED"},
            {"q12","Kalite Onaylandı"},{"q13","Kutulama"},{"q14","Etiketleme & Kontrol"},
            {"q15","Hatalı Ambalaj"},{"q16","Sevkiyata Hazır"},{"q17","Depolama"},
            {"q18","Yükleme Hazırlığı"},{"q19","Evrak Bekleme"},{"q20","YOLA ÇIKTI — KABUL"},
            {"qERR","HATA DURUMU"}
        };

        readonly Dictionary<string, string> durumModul = new()
        {
            {"q0","Hammadde"},{"q1","Hammadde"},{"q2","Hammadde"},{"q3","Hammadde"},
            {"q4","Üretim"},{"q5","Üretim"},{"q6","Üretim"},{"q7","Üretim"},
            {"q8","Kalite"},{"q9","Kalite"},{"q10","Kalite"},{"q11","Kalite"},
            {"q12","Paketleme"},{"q13","Paketleme"},{"q14","Paketleme"},
            {"q15","Paketleme"},{"q16","Paketleme"},
            {"q17","Sevkiyat"},{"q18","Sevkiyat"},{"q19","Sevkiyat"},{"q20","Sevkiyat"},
            {"qERR","—"}
        };

        readonly Dictionary<string, string> harfAd = new()
        {
            {"a","üretim_talebi"},{"b","stok_var"},{"c","stok_yok"},{"d","tedarik_edildi"},
            {"e","hammadde_geldi"},{"f","uretim_basla"},{"g","ariza_tespit"},
            {"h","bakim_yapildi"},{"i","islem_bitti"},{"j","urun_geldi"},
            {"k","test_basarili"},{"l","test_basarisiz"},{"m","duzeltilebilir"},
            {"n","hurda"},{"o","yeniden_islem_bitti"},{"p","onayli_urun_geldi"},
            {"q","kutulama_yapildi"},{"r","ambalaj_hatasi"},{"s","etiketlendi"},
            {"t","paketlenmis_urun"},{"u","arac_yanasti"},{"v","irsaliye_hatali"},
            {"w","evrak_duzeltildi"},{"x","yukleme_tamam"}
        };

        readonly Dictionary<string, Dictionary<string, string>> delta = new()
        {
            {"q0",  new(){{"a","q1"}}},
            {"q1",  new(){{"b","q3"},{"c","q2"}}},
            {"q2",  new(){{"d","q3"}}},
            {"q3",  new(){{"e","q4"}}},
            {"q4",  new(){{"f","q5"}}},
            {"q5",  new(){{"g","q6"},{"i","q7"}}},
            {"q6",  new(){{"h","q4"}}},
            {"q7",  new(){{"j","q8"}}},
            {"q8",  new(){{"k","q12"},{"l","q9"}}},
            {"q9",  new(){{"m","q10"},{"n","q11"}}},
            {"q10", new(){{"o","q8"}}},
            {"q11", new()},
            {"q12", new(){{"p","q13"}}},
            {"q13", new(){{"q","q14"}}},
            {"q14", new(){{"r","q15"},{"s","q16"}}},
            {"q15", new(){{"q","q14"}}},
            {"q16", new(){{"t","q17"}}},
            {"q17", new(){{"u","q18"}}},
            {"q18", new(){{"v","q19"},{"x","q20"}}},
            {"q19", new(){{"w","q18"}}},
            {"q20", new()},
            {"qERR",new()}
        };

        readonly List<(string ad, string dizi, string sonuc)> senaryolar = new()
        {
            ("S1: Stok var (mutlu yol)",        "a b e f i j k p q s t u x",       "kabul"),
            ("S2: Stok yok & tedarik",          "a c d e f i j k p q s t u x",     "kabul"),
            ("S3: Üretim sorunsuz",             "a b e f i j k p q s t u x",       "kabul"),
            ("S4: Arıza & bakım döngüsü",       "a b e f g h f i j k p q s t u x", "kabul"),
            ("S5: Kalite kusursuz",             "a b e f i j k p q s t u x",       "kabul"),
            ("S6: Rework döngüsü",             "a b e f i j l m o k p q s t u x", "kabul"),
            ("S7: Hurda (RED)",                "a b e f i j l n",                  "red"),
            ("S8: Paketleme sorunsuz",         "a b e f i j k p q s t u x",       "kabul"),
            ("S9: Ambalaj hatası döngüsü",     "a b e f i j k p q r q s t u x",   "kabul"),
            ("S10: Sevkiyat sorunsuz",         "a b e f i j k p q s t u x",       "kabul"),
            ("S11: Evrak hatası döngüsü",      "a b e f i j k p q s t u v w x",   "kabul"),
            ("H1: Bekleme'de yanlış girdi",    "b",                                "hata"),
            ("H2: Malzeme yokken üretim",      "a f",                              "hata"),
            ("H3: Onaylı ürünü kusurlu sayma", "a b e f i j k l",                  "hata"),
            ("H4: Ürün gelmeden kutulama",     "a b e f i j k q",                  "hata"),
            ("H5: Araç yokken yükleme",        "a b e f i j k p q s t x",          "hata"),
        };

        // Diyagram düğüm konumları — sanal alan 610 x 395 (x aralık 120, y aralık 90)
        readonly Dictionary<string, PointF> durumPoz = new()
        {
            {"q0",  new PointF(65,  30)}, {"q1",  new PointF(65, 120)},
            {"q2",  new PointF(65, 210)}, {"q3",  new PointF(65, 300)},
            {"q4",  new PointF(185,120)}, {"q5",  new PointF(185,210)},
            {"q6",  new PointF(185,300)}, {"q7",  new PointF(185, 30)},
            {"q8",  new PointF(305, 30)}, {"q9",  new PointF(305,120)},
            {"q10", new PointF(305,210)}, {"q11", new PointF(305,300)},
            {"q12", new PointF(425, 30)}, {"q13", new PointF(425,120)},
            {"q14", new PointF(425,210)}, {"q15", new PointF(425,300)},
            {"q16", new PointF(425,360)}, {"q17", new PointF(545,120)},
            {"q18", new PointF(545,210)}, {"q19", new PointF(545,300)},
            {"q20", new PointF(545, 30)},
        };

        // UI kontrolleri
        RichTextBox logBox = null!;
        Label lblDurumVal = null!, lblModulVal = null!, lblYolVal = null!;
        Label lblAdimVal = null!, lblTestVal = null!, lblKabulVal = null!, lblRedVal = null!;
        TextBox txtGiris = null!;
        FlowLayoutPanel pnlHarfler = null!;
        ListBox lstSenaryolar = null!;
        Panel diagramPanel = null!;

        // ════════════════════════════════════════════════════════════════
        public Form1()
        {
            InitializeComponent();
            Text          = "Akıllı Fabrika — DFA Simülatörü";
            var wa = Screen.PrimaryScreen!.WorkingArea;
            Size          = new Size(Math.Min(1400, wa.Width), Math.Min(960, wa.Height));
            MinimumSize   = new Size(Math.Min(1100, wa.Width), Math.Min(800, wa.Height));
            BackColor     = Bg;
            Font          = new Font("Segoe UI", 9.5f);
            StartPosition = FormStartPosition.CenterScreen;

            ArayuzOlustur();
            HarfButonlariOlustur();
            SenaryolariDoldur();
            DurumGuncelle();
            Log("Sistem hazır. Girdi bekleniyor.", Mtd);
        }

        // ════════════════════════════════════════════════════════════════
        //  ARAYÜZ
        // ════════════════════════════════════════════════════════════════
        void ArayuzOlustur()
        {
            var master = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Bg
            };
            master.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));   // başlık
            master.RowStyles.Add(new RowStyle(SizeType.Absolute, 180f));  // durum şeridi
            master.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));   // içerik

            // ── Başlık ──────────────────────────────────────────────────
            var pnlBaslik = new Panel { Dock = DockStyle.Fill, BackColor = Bg, Margin = new Padding(0) };
            pnlBaslik.Paint += (_, e) => {
                var g2 = e.Graphics;
                g2.SmoothingMode = SmoothingMode.AntiAlias;
                g2.DrawLine(new Pen(Brd), 0, 57, pnlBaslik.Width, 57);
                using var grad = new LinearGradientBrush(
                    new PointF(0,0), new PointF(0,58), Acc, Skb);
                g2.FillRectangle(grad, 0, 0, 3, 58);
            };
            var badgeLbl = new Label
            {
                Text = "DFA", Left = 12, Top = 15, Width = 44, Height = 26,
                Font = new Font("Consolas", 9f, FontStyle.Bold),
                ForeColor = Acc, BackColor = Color.FromArgb(25, 74, 222, 128),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlBaslik.Controls.Add(badgeLbl);
            pnlBaslik.Controls.Add(new Label
            {
                Text = "    Akıllı Fabrika Üretim Hattı  —  DFA Simülatörü",
                Left = 62, Top = 0, Width = 900, Height = 58,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Txt, BackColor = Color.Transparent
            });
            master.Controls.Add(pnlBaslik, 0, 0);

            // ── Durum Şeridi ─────────────────────────────────────────────
            var serit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                BackColor = Pnl, Margin = new Padding(0)
            };
            serit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
            serit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
            serit.Paint += (_, e) => e.Graphics.DrawLine(new Pen(Brd), 0, 179, serit.Width, 179);

            // Sol: üç satır bilgi — sabit yüksekliklerde, üst üste binme yok
            var solInfo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                BackColor = Color.Transparent, Padding = new Padding(18, 24, 10, 16)
            };
            solInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 52f));
            solInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
            solInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));

            lblDurumVal = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Acc, BackColor = Color.Transparent, Text = "q0  —  Sistem Bekleme"
            };
            lblModulVal = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5f), ForeColor = Mtd,
                BackColor = Color.Transparent, Text = "Modül: Hammadde   |   Başlangıç"
            };
            lblYolVal = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Consolas", 8.5f),
                ForeColor = Skb,
                BackColor = Color.Transparent, Text = "Girdi yolu:  —"
            };

            solInfo.Controls.Add(lblDurumVal, 0, 0);
            solInfo.Controls.Add(lblModulVal, 0, 1);
            solInfo.Controls.Add(lblYolVal,   0, 2);
            serit.Controls.Add(solInfo, 0, 0);

            // Sağ: istatistik kartları — Padding ile dikey ortalama, Dock=Right ile yatay hizalama
            var statWrapper = new Panel
            {
                Dock = DockStyle.Fill, BackColor = Color.Transparent,
                Padding = new Padding(0, 30, 16, 30)  // 180px strip, 110px kart → (180-110)/2=35 ≈ 30
            };
            var statFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.LeftToRight, WrapContents = false,
                AutoSize = true, BackColor = Color.Transparent
            };
            lblAdimVal  = StatKart(statFlow, "ADIM",      "0", Skb);
            lblTestVal  = StatKart(statFlow, "TEST",      "0", Prp);
            lblKabulVal = StatKart(statFlow, "KABUL",     "0", Acc);
            lblRedVal   = StatKart(statFlow, "RED / HATA","0", Rd);
            statWrapper.Controls.Add(statFlow);
            serit.Controls.Add(statWrapper, 1, 0);
            master.Controls.Add(serit, 0, 1);

            // ── İçerik ──────────────────────────────────────────────────
            var icerik = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                Margin = new Padding(10)
            };
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 630f));
            icerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            // Sol sütun: kontrol paneli
            var solSutun = new Panel
            {
                Dock = DockStyle.Fill, BackColor = Pnl, Padding = new Padding(16),
                Margin = new Padding(0, 0, 10, 0),
                AutoScroll = true   // küçük ekranlarda alt butonlar kesilmesin
            };
            solSutun.Paint += (_, e) => e.Graphics.DrawLine(new Pen(Brd), solSutun.Width-1, 0, solSutun.Width-1, solSutun.Height);
            KontrolPaneliDoldur(solSutun);
            icerik.Controls.Add(solSutun, 0, 0);

            // Sağ sütun: diyagram (üst) + log (alt)
            var sagSutun = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(0)
            };
            sagSutun.RowStyles.Add(new RowStyle(SizeType.Percent, 70f));
            sagSutun.RowStyles.Add(new RowStyle(SizeType.Percent, 30f));

            // Diyagram
            var diyPanel = new Panel
            {
                Dock = DockStyle.Fill, BackColor = Pnl, Padding = new Padding(12),
                Margin = new Padding(0, 0, 0, 8)
            };
            diyPanel.Paint += (_, e) => e.Graphics.DrawLine(new Pen(Brd), 0, diyPanel.Height-1, diyPanel.Width, diyPanel.Height-1);
            diagramPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            diagramPanel.Paint += DiagramCiz;
            diyPanel.Controls.Add(diagramPanel);
            sagSutun.Controls.Add(diyPanel, 0, 0);

            // Log — TableLayoutPanel ile kesin başlık + içerik ayrımı
            var logPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, BackColor = Color.FromArgb(3, 10, 18),
                ColumnCount = 1, RowCount = 2,
                Margin = new Padding(0), Padding = new Padding(12, 10, 12, 12)
            };
            logPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
            logPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var logBaslik = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Consolas", 9f, FontStyle.Bold),
                ForeColor = Skb, BackColor = Color.Transparent, Text = "     İŞLEM GÜNLÜĞÜ"
            };
            logBaslik.Paint += (_, pe) => {
                pe.Graphics.DrawLine(new Pen(Brd), 0, logBaslik.Height - 1, logBaslik.Width, logBaslik.Height - 1);
                pe.Graphics.FillRectangle(new SolidBrush(Skb), 0, 8, 3, logBaslik.Height - 16);
            };

            logBox = new RichTextBox
            {
                Dock = DockStyle.Fill, Font = new Font("Consolas", 10f),
                BackColor = Color.FromArgb(3, 10, 18), ForeColor = Txt,
                ReadOnly = true, BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            logPanel.Controls.Add(logBaslik, 0, 0);
            logPanel.Controls.Add(logBox,    0, 1);
            sagSutun.Controls.Add(logPanel, 0, 1);

            icerik.Controls.Add(sagSutun, 1, 0);
            master.Controls.Add(icerik, 0, 2);
            Controls.Add(master);
        }

        // ════════════════════════════════════════════════════════════════
        //  KONTROL PANELİ
        // ════════════════════════════════════════════════════════════════
        void KontrolPaneliDoldur(Panel parent)
        {
            int y = 10;
            const int W = 598;

            // Girdi dizisi
            Etiket(parent, "GİRDİ DİZİSİ  (boşlukla ayır, Enter veya Çalıştır)", 0, y); y += 22;
            txtGiris = new TextBox
            {
                Left = 0, Top = y, Width = 458, Height = 38,
                Font = new Font("Consolas", 11.5f), BackColor = Color.FromArgb(3,10,18), ForeColor = Acc,
                BorderStyle = BorderStyle.FixedSingle
            };
            var btnRun = Btn("▶  Çalıştır", 465, y, 130, 38, Color.FromArgb(22,101,52), Acc);
            btnRun.Click += (_, _) => DiziCalistir(txtGiris.Text);
            txtGiris.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) DiziCalistir(txtGiris.Text); };
            parent.Controls.AddRange(new Control[] { txtGiris, btnRun });
            y += 52;

            // Harf butonları
            Etiket(parent, "TEK ADIM  —  mavi butonlar aktif geçişleri gösterir", 0, y); y += 22;
            pnlHarfler = new FlowLayoutPanel
            {
                Left = 0, Top = y, Width = W, Height = 174,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true, BackColor = Color.Transparent
            };
            parent.Controls.Add(pnlHarfler);
            y += 184;

            // Ayırıcı
            parent.Controls.Add(new Panel { Left = 0, Top = y, Width = W, Height = 1, BackColor = Brd });
            y += 12;

            // Senaryo listesi
            Etiket(parent, "TEST SENARYOLARI  —  çift tıkla veya seç → çalıştır", 0, y); y += 22;
            lstSenaryolar = new ListBox
            {
                Left = 0, Top = y, Width = W, Height = 248,
                Font = new Font("Segoe UI", 10f), ItemHeight = 62,
                DrawMode = DrawMode.OwnerDrawFixed,
                BackColor = Color.FromArgb(10,18,32), ForeColor = Txt, BorderStyle = BorderStyle.None
            };
            lstSenaryolar.DrawItem += LstCiz;
            lstSenaryolar.DoubleClick += (_, _) => SenaryoCalistir();
            parent.Controls.Add(lstSenaryolar);
            y += 258;   // 248 (liste yüksekliği) + 10 (boşluk)

            // Alt butonlar
            var btnAll   = Btn("▶▶  Tümünü Çalıştır", 0,   y, 300, 36, Color.FromArgb(55,22,110), Prp);
            var btnReset = Btn("↺  Sıfırla",          308, y, 130, 36, Color.FromArgb(90,18,28), Rd);
            btnAll.Click   += (_, _) => TumSenaryolariCalistir();
            btnReset.Click += (_, _) => Sifirla(true);
            parent.Controls.AddRange(new Control[] { btnAll, btnReset });
        }

        // ════════════════════════════════════════════════════════════════
        //  DİYAGRAM
        // ════════════════════════════════════════════════════════════════
        void DiagramCiz(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float pw = diagramPanel.Width, ph = diagramPanel.Height;
            const float topRes = 30f;
            const float botRes = 40f;

            // ── Başlık bandı ──
            g.FillRectangle(new SolidBrush(Color.FromArgb(25, 20, 83, 45)),
                new RectangleF(0, 0, pw, topRes));
            g.DrawLine(new Pen(Color.FromArgb(60, 74, 222, 128)), 0, topRes, pw, topRes);
            using (var hdrGrad = new LinearGradientBrush(
                new PointF(0, 0), new PointF(0, topRes),
                Acc, Skb))
                g.FillRectangle(hdrGrad, 0, 0, 3, topRes);
            g.DrawString("   DURUM DİYAGRAMI  —  turuncu = aktif durum",
                new Font("Consolas", 9f, FontStyle.Bold),
                new SolidBrush(Mtd), 6, 7);

            // ── Ölçek hesabı — sanal alan 504 x 304 ──
            float drawH = ph - topRes - botRes;
            if (drawH < 10f) return;
            float scale = Math.Min(pw / 610f, drawH / 395f) * 0.95f;
            float R     = Math.Max(22f, 26f * scale);
            float offX  = (pw - 610f * scale) / 2f;
            float offY  = topRes + (drawH - 395f * scale) / 2f;

            PointF Poz(string q)
            {
                var p = durumPoz[q];
                return new PointF(p.X * scale + offX, p.Y * scale + offY);
            }

            // ── Oklar ──
            // "q1-q3","q5-q7","q9-q11","q14-q16" — aynı sütunda ara düğüm aşıyor, bezier ile sağa kavis
            var geriDongu = new HashSet<string> { "q6-q4","q10-q8","q15-q14","q19-q18","q2-q3",
                                                   "q1-q3","q5-q7","q9-q11","q14-q16" };
            using var lFont = new Font("Segoe UI", Math.Max(7.5f, 8.5f*scale), FontStyle.Bold);

            foreach (var kv in delta)
            {
                string src = kv.Key;
                if (!durumPoz.ContainsKey(src)) continue;
                foreach (var gec in kv.Value)
                {
                    string dst = gec.Value;
                    if (!durumPoz.ContainsKey(dst)) continue;

                    bool traversed = gecisEdilen.Contains($"{src}:{gec.Key}:{dst}");

                    // Ok kalınlığı ve rengi — geçilmiş = parlak+kalın, geçilmemiş = soluk+ince
                    float th = traversed ? Math.Max(2.5f, 2.8f*scale) : Math.Max(1.2f, 1.4f*scale);
                    Color okC = dst=="q11"
                        ? (traversed ? Color.FromArgb(255,80,80)  : Color.FromArgb(90,35,35))
                        : dst=="q20"
                        ? (traversed ? Color.FromArgb(60,230,100) : Color.FromArgb(20,80,40))
                        : (traversed ? Color.FromArgb(120,150,255): Color.FromArgb(45,52,80));
                    using var pen = new Pen(okC, th) { CustomEndCap = new AdjustableArrowCap(5f, 5f) };

                    var pA = Poz(src); var pB = Poz(dst);
                    float dx = pB.X-pA.X, dy = pB.Y-pA.Y;
                    float dist = (float)Math.Sqrt(dx*dx+dy*dy);
                    if (dist < 1f) continue;
                    float ux = dx/dist, uy = dy/dist;
                    var start = new PointF(pA.X + ux*R, pA.Y + uy*R);
                    var end   = new PointF(pB.X - ux*(R+2f), pB.Y - uy*(R+2f));
                    float mx = (start.X+end.X)/2f, my = (start.Y+end.Y)/2f;

                    // Etiket rengi — geçilmiş = beyazımsı, geçilmemiş = soluk
                    using var lBrush = new SolidBrush(traversed
                        ? Color.FromArgb(240, 245, 255)
                        : Color.FromArgb(100, 110, 140));
                    using var bgBrush = new SolidBrush(Color.FromArgb(200, 14, 17, 32));

                    string key = $"{src}-{dst}";
                    float lx, ly;

                    if (geriDongu.Contains(key))
                    {
                        float cx = (start.X+end.X)/2f + 36f*scale;
                        using var path = new GraphicsPath();
                        path.AddBezier(start, new PointF(cx, start.Y), new PointF(cx, end.Y), end);
                        g.DrawPath(pen, path);
                        // Etiket bezier'in dışbükey tarafına (sağ)
                        lx = cx + 4f; ly = my - 7f;
                    }
                    else
                    {
                        g.DrawLine(pen, start, end);
                        // Gerçek perpendikül: okun sağ dik yönü (uy, -ux)
                        // → yatay ok: yukarı  / dikey ok: sağa
                        float perpDist = 12f;
                        lx = mx + uy * perpDist;
                        ly = my - ux * perpDist;
                    }

                    SizeF ls = g.MeasureString(gec.Key, lFont);
                    // Etiketi tam ortalı konumlandır
                    float ex = lx - ls.Width/2f, ey = ly - ls.Height/2f;
                    g.FillRectangle(bgBrush, ex-2, ey-1, ls.Width+4, ls.Height+2);
                    g.DrawString(gec.Key, lFont, lBrush, ex, ey);
                }
            }

            // ── Başlangıç oku — q0'ın soluna, yazı q0'a çakışmaz ──
            var pq0 = Poz("q0");
            float arrowLen = Math.Min(40f * scale, Math.Max(12f, offX * 0.8f));
            if (arrowLen > 6f)
            {
                var startOk = new Pen(Grn, 2f) { CustomEndCap = new AdjustableArrowCap(4f, 4f) };
                float arrowStartX = pq0.X - R - arrowLen;
                float arrowEndX   = pq0.X - R - 1f;
                g.DrawLine(startOk, arrowStartX, pq0.Y, arrowEndX, pq0.Y);
                // Metin okun altında — topRes bandına düşmez, q0'a çarpmaz
                var sfBas = new StringFormat { Alignment = StringAlignment.Far, FormatFlags = StringFormatFlags.NoWrap };
                g.DrawString("başlangıç",
                    new Font("Segoe UI", Math.Max(7f, 6.5f * scale)),
                    new SolidBrush(Grn),
                    new RectangleF(0f, pq0.Y + 3f, arrowEndX, 20f),
                    sfBas);
            }

            // ── Düğümler (okların üstünde çizilir) ──
            foreach (var kv in durumPoz)
            {
                string q  = kv.Key;
                var    pc = Poz(q);
                bool aktif   = q == mevcutDurum;
                bool kabul   = q == "q20";
                bool red     = q == "q11";
                bool uyari   = q is "q6" or "q9" or "q10" or "q15" or "q19";
                bool ziyaret = ziyaretEdilen.Contains(q);

                // Dolgu: aktif=turuncu, ziyaret edilmiş=canlı, edilmemiş=soluk
                Color dolgu = aktif  ? Color.FromArgb(230,130,10)
                            : kabul  ? (ziyaret ? Color.FromArgb(20,90,45)  : Color.FromArgb(12,40,22))
                            : red    ? (ziyaret ? Color.FromArgb(90,20,20)  : Color.FromArgb(40,12,12))
                            : uyari  ? (ziyaret ? Color.FromArgb(70,60,12)  : Color.FromArgb(30,28,10))
                            : ziyaret? Color.FromArgb(22,45,85)
                            :          Color.FromArgb(18,20,32);
                // Çerçeve: aktif=turuncu, ziyaret edilmiş=tam renk, edilmemiş=%30 opaklık
                Color cerceve = aktif  ? Color.FromArgb(255,185,50)
                              : kabul  ? (ziyaret ? Grn  : Color.FromArgb(15,100,45))
                              : red    ? (ziyaret ? Rd   : Color.FromArgb(80,30,30))
                              : uyari  ? (ziyaret ? Ylw  : Color.FromArgb(80,70,20))
                              : ziyaret? Color.FromArgb(80,110,200)
                              :          Color.FromArgb(38,43,64);
                float penW = aktif   ? Math.Max(2.5f, 2.8f*scale)
                           : ziyaret ? Math.Max(1.8f, 2f*scale)
                           :           Math.Max(1f,   1.2f*scale);

                using (var dolguF = new SolidBrush(dolgu)) g.FillEllipse(dolguF, pc.X-R, pc.Y-R, R*2, R*2);
                using (var cerceveP = new Pen(cerceve, penW)) g.DrawEllipse(cerceveP, pc.X-R, pc.Y-R, R*2, R*2);

                if (kabul || red)
                {
                    float r2 = R - Math.Max(3f, 3.5f*scale);
                    if (r2 > 4f)
                        using (var icP = new Pen(cerceve, 1.2f)) g.DrawEllipse(icP, pc.X-r2, pc.Y-r2, r2*2, r2*2);
                }

                // Etiket rengi: ziyaret edilmiş=parlak, edilmemiş=soluk
                Color txtC = aktif   ? Color.Black
                           : ziyaret ? Color.FromArgb(220,230,255)
                           :           Color.FromArgb(70,80,110);
                using var fnt = new Font("Segoe UI", Math.Max(7.5f, 8f*scale), FontStyle.Bold);
                SizeF tsz = g.MeasureString(q, fnt);
                using var txtB = new SolidBrush(txtC);
                g.DrawString(q, fnt, txtB,
                    pc.X - tsz.Width/2f, pc.Y - tsz.Height/2f);
            }

            // ── Alt bilgi bandı ──
            string adBilgi = durumAd.TryGetValue(mevcutDurum, out string? tmp) ? tmp : mevcutDurum;
            g.FillRectangle(new SolidBrush(Color.FromArgb(55, 7, 16, 31)),
                new RectangleF(0, ph - botRes, pw, botRes));
            g.DrawLine(new Pen(Color.FromArgb(90, 74, 222, 128)), 0, ph - botRes, pw, ph - botRes);
            g.DrawString($"  ◆  Aktif:  {mevcutDurum}  —  {adBilgi}",
                new Font("Consolas", 9f, FontStyle.Bold),
                new SolidBrush(Acc),
                6, ph - botRes + (botRes - 16f) / 2f);
        }

        // ════════════════════════════════════════════════════════════════
        //  DFA MANTIĞI
        // ════════════════════════════════════════════════════════════════
        bool AdimAt(string harf)
        {
            if (mevcutDurum == "qERR") { Log("⛔  Sistem hata durumunda. Sıfırlayın.", Rd); return false; }
            if (mevcutDurum == "q11")  { Log("⛔  q11 nihai RED — yeni girdi alınamaz.", Rd); return false; }
            if (mevcutDurum == "q20")  { Log("✓  q20 nihai KABUL — işlem tamamlandı.", Grn); return false; }
            if (!harfAd.ContainsKey(harf))
            {
                Log($"⛔  '{harf}' alfabe dışı! Geçerli harfler: a–x", Rd);
                mevcutDurum = "qERR"; DurumGuncelle(); return false;
            }

            var gec = delta.ContainsKey(mevcutDurum) ? delta[mevcutDurum] : new();
            if (gec.TryGetValue(harf, out string? sonraki))
            {
                string eski = mevcutDurum;
                mevcutDurum = sonraki;
                ziyaretEdilen.Add(sonraki);
                gecisEdilen.Add($"{eski}:{harf}:{sonraki}");
                girisDizisi.Add(harf);
                toplamAdim++;
                bool warn = mevcutDurum is "q6" or "q9" or "q10" or "q15" or "q19";
                Color rk  = mevcutDurum=="q20" ? Grn : mevcutDurum=="q11" ? Rd : warn ? Ylw : Color.FromArgb(134,239,172);
                Log($"  [{harf}]  δ({eski}, {harf})  =  {mevcutDurum}   →   {durumAd[mevcutDurum]}", rk);
                DurumGuncelle(); return true;
            }
            else
            {
                Log($"⛔  δ({mevcutDurum}, {harf}) tanımsız! Geçersiz girdi  →  qERR", Rd);
                mevcutDurum = "qERR"; girisDizisi.Add(harf+"❌");
                DurumGuncelle(); return false;
            }
        }

        void DiziCalistir(string metin)
        {
            var pp = metin.Trim().ToLower()
                .Split(new[]{' ',',','\t'}, StringSplitOptions.RemoveEmptyEntries);
            if (pp.Length == 0) return;
            Sifirla(false); toplamTest++;
            Log($"\n▶  Senaryo başlatıldı: [{string.Join(" ", pp)}]", Skb);
            foreach (var h in pp) if (!AdimAt(h)) break;

            if      (mevcutDurum=="q20")  { toplamKabul++; Log("✓✓  KABUL — Tüm süreç başarıyla tamamlandı!", Grn); }
            else if (mevcutDurum=="q11")  { toplamRed++;   Log("✗✗  RED — Ürün hurdaya ayrıldı!", Rd); }
            else if (mevcutDurum=="qERR") { toplamRed++;   Log("✗✗  HATA — Tanımsız geçiş tespit edildi!", Rd); }
            else                          { Log($"⏸  Ara durum: {mevcutDurum} — {durumAd[mevcutDurum]}", Ylw); }
            DurumGuncelle();
        }

        void SenaryoCalistir()
        {
            if (lstSenaryolar.SelectedIndex < 0) return;
            var sc = senaryolar[lstSenaryolar.SelectedIndex];
            txtGiris.Text = sc.dizi;
            DiziCalistir(sc.dizi);
        }

        void TumSenaryolariCalistir()
        {
            Sifirla(false);
            Log("\n══════════  TÜM SENARYOLAR ÇALIŞTIRILIYOR  ══════════", Acc);
            int k=0, r=0, tutan=0;
            foreach (var sc in senaryolar)
            {
                mevcutDurum="q0"; girisDizisi.Clear();
                ziyaretEdilen.Clear(); ziyaretEdilen.Add("q0"); gecisEdilen.Clear();
                foreach (var h in sc.dizi.Split(' ', StringSplitOptions.RemoveEmptyEntries)) if (!AdimAt(h)) break;
                bool ok = mevcutDurum=="q20";
                if (ok) k++; else r++; toplamTest++;
                string gercek = ok ? "kabul" : mevcutDurum=="q11" ? "red" : "hata";
                bool beklenen = gercek == sc.sonuc;
                if (beklenen) tutan++;
                string tag = ok ? "✓ KABUL  " : mevcutDurum=="q11" ? "✗ RED    " : "✗ HATA   ";
                Log($"  {tag}  ←  {sc.ad}" + (beklenen ? "" : $"   ⚠ BEKLENEN: {sc.sonuc.ToUpper()}"),
                    beklenen ? (ok ? Grn : Ylw) : Rd);
            }
            toplamKabul+=k; toplamRed+=r;
            Log($"══  SONUÇ:  {k} Kabul  /  {r} Red-Hata   |   Beklenen sonuç: {tutan}/{senaryolar.Count}  ══", Prp);
            mevcutDurum="q0"; girisDizisi.Clear();
            ziyaretEdilen.Clear(); ziyaretEdilen.Add("q0"); gecisEdilen.Clear();
            DurumGuncelle();
        }

        void Sifirla(bool tam)
        {
            mevcutDurum="q0"; girisDizisi.Clear();
            ziyaretEdilen.Clear(); ziyaretEdilen.Add("q0");
            gecisEdilen.Clear();
            if (tam) { logBox.Clear(); toplamAdim=0; toplamTest=0; toplamKabul=0; toplamRed=0; }
            DurumGuncelle();
        }

        void DurumGuncelle()
        {
            string ad  = durumAd.ContainsKey(mevcutDurum) ? durumAd[mevcutDurum] : mevcutDurum;
            string mod = durumModul.ContainsKey(mevcutDurum) ? durumModul[mevcutDurum] : "—";
            string tur = mevcutDurum=="q20"  ? "✅ Nihai Kabul"
                       : mevcutDurum=="q11"  ? "❌ Nihai Red"
                       : mevcutDurum=="qERR" ? "⛔ Hata"
                       : mevcutDurum=="q0"   ? "▶ Başlangıç" : "⚙ Normal";

            lblDurumVal.Text      = $"{mevcutDurum}   —   {ad}";
            lblDurumVal.ForeColor = mevcutDurum=="q20" ? Grn
                                  : (mevcutDurum=="q11"||mevcutDurum=="qERR") ? Rd : Acc;
            lblModulVal.Text      = $"Modül: {mod}     |     {tur}";
            lblYolVal.Text        = girisDizisi.Count>0
                ? "q0 → " + string.Join(" → ", girisDizisi) + $" → {mevcutDurum}"
                : "Girdi yolu:  —";

            lblAdimVal.Text  = toplamAdim.ToString();
            lblTestVal.Text  = toplamTest.ToString();
            lblKabulVal.Text = toplamKabul.ToString();
            lblRedVal.Text   = toplamRed.ToString();

            HarfVurgula();
            diagramPanel.Invalidate();
        }

        void HarfVurgula()
        {
            var aktif = delta.ContainsKey(mevcutDurum) ? delta[mevcutDurum] : new();
            foreach (Control c in pnlHarfler.Controls)
            {
                if (c is Button btn && btn.Tag is string h)
                {
                    bool a = aktif.ContainsKey(h);
                    btn.BackColor = a ? Color.FromArgb(22,101,52) : Crd;
                    btn.ForeColor = a ? Acc : Mtd;
                    btn.FlatAppearance.BorderColor = a ? Color.FromArgb(50,120,80) : Brd;
                }
            }
        }

        void Log(string msg, Color renk)
        {
            logBox.SelectionStart  = logBox.TextLength;
            logBox.SelectionColor  = renk;
            logBox.AppendText(msg + "\n");
            logBox.ScrollToCaret();
        }

        // ════════════════════════════════════════════════════════════════
        //  YARDIMCILAR
        // ════════════════════════════════════════════════════════════════
        Label StatKart(FlowLayoutPanel fp, string baslik, string deger, Color renkD)
        {
            var kart = new Panel { Width=115, Height=95, BackColor=Crd, Margin=new Padding(3,0,3,0) };
            kart.Paint += (_,e) => {
                e.Graphics.DrawRectangle(new Pen(Brd), 0, 0, kart.Width-1, kart.Height-1);
                e.Graphics.FillRectangle(new SolidBrush(renkD), 0, 0, kart.Width, 3);
            };
            var val = new Label
            {
                Text=deger, Font=new Font("Segoe UI",18f,FontStyle.Bold),
                ForeColor=renkD, AutoSize=false, Width=115, Height=54,
                TextAlign=ContentAlignment.MiddleCenter, BackColor=Color.Transparent, Top=6
            };
            var tit = new Label
            {
                Text=baslik, Font=new Font("Segoe UI",8f,FontStyle.Bold),
                ForeColor=Mtd, AutoSize=false, Width=115, Height=24,
                TextAlign=ContentAlignment.MiddleCenter, BackColor=Color.Transparent, Top=64
            };
            kart.Controls.AddRange(new Control[]{val,tit});
            fp.Controls.Add(kart);
            return val;
        }

        void Etiket(Panel p, string text, int x, int y) =>
            p.Controls.Add(new Label
            {
                Text=text, Left=x, Top=y, AutoSize=true,
                Font=new Font("Consolas",8f,FontStyle.Bold),
                ForeColor=Skb, BackColor=Color.Transparent
            });

        Button Btn(string text, int x, int y, int w, int h, Color bg, Color? fg = null)
        {
            var b = new Button
            {
                Text=text, Left=x, Top=y, Width=w, Height=h,
                BackColor=bg, ForeColor=fg ?? Txt, FlatStyle=FlatStyle.Flat,
                Font=new Font("Segoe UI",9.5f,FontStyle.Bold), Cursor=Cursors.Hand
            };
            b.FlatAppearance.BorderSize=1;
            var fc = fg ?? Txt;
            b.FlatAppearance.BorderColor=Color.FromArgb(
                (int)(bg.R * 0.6f + fc.R * 0.4f),
                (int)(bg.G * 0.6f + fc.G * 0.4f),
                (int)(bg.B * 0.6f + fc.B * 0.4f));
            return b;
        }

        void HarfButonlariOlustur()
        {
            pnlHarfler.Controls.Clear();
            foreach (var kv in harfAd)
            {
                string harf = kv.Key;
                var btn = new Button
                {
                    Text=harf.ToUpper(), Size=new Size(46,46),
                    Font=new Font("Consolas",10.5f,FontStyle.Bold),
                    BackColor=Crd, ForeColor=Mtd, FlatStyle=FlatStyle.Flat,
                    Cursor=Cursors.Hand, Tag=harf, Margin=new Padding(3)
                };
                btn.FlatAppearance.BorderColor=Brd;
                btn.FlatAppearance.BorderSize=1;
                new ToolTip().SetToolTip(btn, $"{harf}: {kv.Value}");
                btn.Click += (_,_) => AdimAt(harf);
                pnlHarfler.Controls.Add(btn);
            }
            HarfVurgula();
        }

        void SenaryolariDoldur()
        {
            foreach (var sc in senaryolar) lstSenaryolar.Items.Add(sc.ad);
        }

        void LstCiz(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= senaryolar.Count) return;
            var sc   = senaryolar[e.Index];
            bool sel = (e.State & DrawItemState.Selected) != 0;

            Color  tc  = sc.sonuc == "kabul" ? Acc : sc.sonuc == "red" ? Rd : Ylw;
            string tag = sc.sonuc == "kabul" ? "✓"  : sc.sonuc == "red" ? "✗" : "⚠";
            Color bg   = sel ? Color.FromArgb(18, 55, 36) : Crd;
            int    x   = e.Bounds.Left;
            int    y   = e.Bounds.Top;

            e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);
            // Sol renkli çizgi (HTML card border-left gibi)
            e.Graphics.FillRectangle(new SolidBrush(sel ? Acc : Color.FromArgb(80, tc.R, tc.G, tc.B)),
                x, y, 3, e.Bounds.Height - 1);
            e.Graphics.DrawLine(new Pen(Brd),
                e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

            // İkon
            e.Graphics.DrawString(tag,
                new Font("Consolas", 11f, FontStyle.Bold),
                new SolidBrush(sel ? Acc : tc),
                x + 8, y + 10);

            // Satır 1: senaryo adı
            e.Graphics.DrawString(sc.ad,
                new Font("Segoe UI", 10f, FontStyle.Bold),
                new SolidBrush(sel ? Acc : Txt),
                x + 30, y + 7);

            // Satır 2: giriş dizisi
            e.Graphics.DrawString(sc.dizi,
                new Font("Consolas", 9.5f),
                new SolidBrush(sel ? Color.FromArgb(148,220,180) : Mtd),
                x + 34, y + 36);
        }
    }
}