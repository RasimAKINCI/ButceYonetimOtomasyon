using ButceYonetimOtomasyon.Entitiy;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class AnalizForm : Form
    {
        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // --- RENKLER ---
        Color cArkaPlan = Color.FromArgb(30, 30, 35);
        Color cUstPanel = Color.FromArgb(40, 40, 45);
        Color cGrafikAlani = Color.FromArgb(35, 35, 40);
        Color cTabloAlani = Color.FromArgb(45, 45, 50);

        // GİDER/GELİR RENKLERİ
        Color cGiderVurgu = Color.FromArgb(255, 87, 34); // Turuncu/Kırmızı
        Color cGelirVurgu = Color.FromArgb(0, 188, 212); // Neon Mavi
        Color cAktifVurgu;

        DateTime _secilenBaslangic = DateTime.Now.AddMonths(-1);
        DateTime _secilenBitis = DateTime.Now;
        SimpleButton _aktifButon;

        public AnalizForm()
        {
            InitializeComponent();
        }

        private void AnalizForm_Load(object sender, EventArgs e)
        {
            ModernTasarimUygula();

            // Özel Palet
            Palette ozelPalet = new Palette("ModernDark");
            ozelPalet.Add(Color.FromArgb(255, 193, 7));
            ozelPalet.Add(Color.FromArgb(0, 188, 212));
            ozelPalet.Add(Color.FromArgb(233, 30, 99));
            ozelPalet.Add(Color.FromArgb(139, 195, 74));
            ozelPalet.Add(Color.FromArgb(156, 39, 176));
            ozelPalet.Add(Color.FromArgb(255, 87, 34));
            chartControl1.PaletteRepository.Add("ModernDark", ozelPalet);
            chartControl1.PaletteName = "ModernDark";

            _aktifButon = btnAylik;
            FiltreButonu_Click(btnAylik, null);
        }

        void ModernTasarimUygula()
        {
            this.BackColor = cArkaPlan;
            pnlUst.BackColor = cUstPanel;

            splitMain.Panel1.BackColor = cGrafikAlani;
            splitMain.Panel2.BackColor = cTabloAlani;
            chartControl1.BackColor = Color.Transparent;

            // --- TABLO AYARLARI ---
            gridControl1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            gridControl1.LookAndFeel.UseDefaultLookAndFeel = false;

            gridView1.Appearance.HeaderPanel.BackColor = cUstPanel;
            gridView1.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            gridView1.Appearance.HeaderPanel.ForeColor = Color.White;

            gridView1.Appearance.Row.BackColor = cTabloAlani;
            gridView1.Appearance.Row.ForeColor = Color.WhiteSmoke;
            gridView1.Appearance.Row.Font = new Font("Segoe UI", 10);
            gridView1.Appearance.Empty.BackColor = cTabloAlani;

            // ÇİZGİLER YOK
            gridView1.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            gridView1.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.False;

            gridView1.RowHeight = 35;
            gridView1.OptionsView.EnableAppearanceEvenRow = false;
            gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;

            StilVer(btnGunluk); StilVer(btnHaftalik); StilVer(btnAylik);
            StilVer(btn3Aylik); StilVer(btn6Aylik); StilVer(btnYillik);

            cAktifVurgu = cGiderVurgu;
            lblToplamTutar.ForeColor = cGiderVurgu;
        }

        void StilVer(SimpleButton btn)
        {
            btn.Appearance.BackColor = cUstPanel;
            btn.Appearance.ForeColor = Color.Silver;
            btn.Appearance.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            btn.Cursor = Cursors.Hand;
        }

        private void tglIslemTuru_Toggled(object sender, EventArgs e)
        {
            if (tglIslemTuru.IsOn)
            {
                cAktifVurgu = cGelirVurgu;
                lblToplamTutar.ForeColor = cGelirVurgu;
            }
            else
            {
                cAktifVurgu = cGiderVurgu;
                lblToplamTutar.ForeColor = cGiderVurgu;
            }
            VerileriAnalizEt(_secilenBaslangic, _secilenBitis);
            AktifButonIsaretle(_aktifButon);
        }

        private void FiltreButonu_Click(object sender, EventArgs e)
        {
            SimpleButton btn = sender as SimpleButton;
            _aktifButon = btn;
            AktifButonIsaretle(btn);

            _secilenBitis = DateTime.Now;

            if (btn == btnGunluk) _secilenBaslangic = DateTime.Today;
            else if (btn == btnHaftalik) _secilenBaslangic = DateTime.Now.AddDays(-7);
            else if (btn == btnAylik) _secilenBaslangic = DateTime.Now.AddMonths(-1);
            else if (btn == btn3Aylik) _secilenBaslangic = DateTime.Now.AddMonths(-3);
            else if (btn == btn6Aylik) _secilenBaslangic = DateTime.Now.AddMonths(-6);
            else if (btn == btnYillik) _secilenBaslangic = DateTime.Now.AddYears(-1);

            VerileriAnalizEt(_secilenBaslangic, _secilenBitis);
        }

        void AktifButonIsaretle(SimpleButton aktifBtn)
        {
            btnGunluk.Appearance.ForeColor = Color.Silver;
            btnHaftalik.Appearance.ForeColor = Color.Silver;
            btnAylik.Appearance.ForeColor = Color.Silver;
            btn3Aylik.Appearance.ForeColor = Color.Silver;
            btn6Aylik.Appearance.ForeColor = Color.Silver;
            btnYillik.Appearance.ForeColor = Color.Silver;

            if (aktifBtn != null)
                aktifBtn.Appearance.ForeColor = cAktifVurgu;
        }

        void VerileriAnalizEt(DateTime baslangic, DateTime bitis)
        {
            try
            {
                bool gelirModu = tglIslemTuru.IsOn;

                var hamVeriler = db.tbl_HesapGecmisi
                    .Where(x => x.HesapGecmisiTarih >= baslangic && x.HesapGecmisiTarih <= bitis)
                    .ToList();

                var filtrelenmisVeriler = hamVeriler
                    .Where(x => gelirModu ? x.HesapGecmisiTutar > 0 : x.HesapGecmisiTutar < 0)
                    .ToList();

                decimal genelToplam = filtrelenmisVeriler.Sum(x => Math.Abs((decimal)x.HesapGecmisiTutar));
                if (genelToplam == 0) genelToplam = 1;

                // --- SADECE GEREKLİ SÜTUNLAR ---
                var analizVerisi = filtrelenmisVeriler
                    .GroupBy(x => TemizIsim(x.HesapGecmisiAciklama))
                    .Select(g =>
                    {
                        decimal tutar = Math.Abs((decimal)g.Sum(x => x.HesapGecmisiTutar));
                        return new
                        {
                            Kategori = g.Key,
                            Tutar = tutar,
                            Oran = (int)((tutar / genelToplam) * 100)
                        };
                    })
                    .OrderByDescending(x => x.Tutar)
                    .ToList();

                // --- GRAFİK ---
                Series s = chartControl1.Series[0];
                s.Points.Clear();

                s.TopNOptions.Enabled = true;
                s.TopNOptions.Count = 6;
                s.TopNOptions.OthersArgument = "DİĞER";

                foreach (var veri in analizVerisi)
                {
                    s.Points.Add(new SeriesPoint(veri.Kategori, veri.Tutar));
                }

                // TABLO
                gridControl1.DataSource = analizVerisi;
                TabloOzelAyarlari();

                decimal gosterilecekToplam = analizVerisi.Sum(x => x.Tutar);
                lblToplamTutar.Text = gosterilecekToplam.ToString("C2");
                lblDonemBilgi.Text = gelirModu ? "TOPLAM KAZANÇ" : "TOPLAM HARCAMA";

                chartControl1.Animate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Analiz Hatası: " + ex.Message);
            }
        }

        void TabloOzelAyarlari()
        {
            if (gridView1.Columns["Tutar"] != null) gridView1.Columns["Tutar"].DisplayFormat.FormatString = "c2";

            // PROGRESS BAR
            RepositoryItemProgressBar rpi = new RepositoryItemProgressBar();
            rpi.ShowTitle = true;
            rpi.PercentView = true;
            rpi.LookAndFeel.UseDefaultLookAndFeel = false;
            rpi.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

            if (tglIslemTuru.IsOn)
            {
                rpi.StartColor = Color.LightGreen;
                rpi.EndColor = Color.Teal;
            }
            else
            {
                rpi.StartColor = Color.Orange;
                rpi.EndColor = Color.Red;
            }

            gridControl1.RepositoryItems.Add(rpi);
            if (gridView1.Columns["Oran"] != null)
                gridView1.Columns["Oran"].ColumnEdit = rpi;

            gridView1.BestFitColumns();
        }

        string TemizIsim(string aciklama)
        {
            if (string.IsNullOrEmpty(aciklama)) return "Diğer";
            string sonuc = aciklama;

            if (sonuc.Contains("|")) { var p = sonuc.Split('|'); sonuc = p[0].Trim(); }
            if (sonuc.Contains(":")) { var p = sonuc.Split(':'); if (p.Length > 1) sonuc = p[1].Trim(); }
            if (sonuc.Contains("(")) { var p = sonuc.Split('('); sonuc = p[0].Trim(); }

            if (sonuc.Length > 15) sonuc = sonuc.Substring(0, 15) + "..";
            return sonuc;
        }
    }
}