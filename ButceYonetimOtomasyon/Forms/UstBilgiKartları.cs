using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using DevExpress.Utils;
using ButceYonetimOtomasyon.Entitiy;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class UstBilgiKartları : Form
    {
        public UstBilgiKartları()
        {
            InitializeComponent();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // Modlar
        int gelirModu = 2;
        int giderModu = 2;

        // Drill-Down Takibi
        string seciliKategoriGelir = "";
        string seciliKategoriGider = "";

        // --- RENK PALETİ ---
        Color cArkaPlan = Color.FromArgb(20, 20, 25);
        Color cGelirNeon = Color.FromArgb(0, 255, 150);
        Color cGiderNeon = Color.FromArgb(255, 50, 80);
        Color cMaviNeon = Color.FromArgb(0, 191, 255);

        Color cKartGelirArka = Color.FromArgb(25, 35, 30);
        Color cKartGiderArka = Color.FromArgb(35, 25, 30);
        Color cKartMaviArka = Color.FromArgb(25, 30, 35);
        Color cYaziBaslik = Color.FromArgb(180, 180, 180);

        private void UstBilgiKartları_Load(object sender, EventArgs e)
        {
            try
            {
                this.BackColor = cArkaPlan;

                KartYapisiOlustur(tileBakiye, cMaviNeon, cKartMaviArka);
                KartYapisiOlustur(tileGelir, cGelirNeon, cKartGelirArka);
                KartYapisiOlustur(tileGider, cGiderNeon, cKartGiderArka);

                VerileriYukle();
                TabloyuDoldur();
                ModernArayuzAyarlari();

                GiderModunuUygula(2);
                GelirModunuUygula(2);

                // Olayları Bağla
                chartGiderler.Click -= ChartGiderler_Click;
                chartGiderler.Click += ChartGiderler_Click;

                chartGelirler.Click -= ChartGelirler_Click;
                chartGelirler.Click += ChartGelirler_Click;
            }
            catch { }
        }

        private void ChartGiderler_Click(object sender, EventArgs e)
        {
            IslemYap(chartGiderler, ref seciliKategoriGider);
        }

        private void ChartGelirler_Click(object sender, EventArgs e)
        {
            IslemYap(chartGelirler, ref seciliKategoriGelir);
        }

        void IslemYap(ChartControl chart, ref string takipDegiskeni)
        {
            ChartHitInfo hit = chart.CalcHitInfo(chart.PointToClient(MousePosition));

            if (hit.InSeriesPoint)
            {
                string tiklananKategori = hit.SeriesPoint.Argument.ToString();
                DoughnutSeriesView view = (DoughnutSeriesView)chart.Series[0].View;

                view.ExplodedPoints.Clear();

                if (takipDegiskeni == tiklananKategori)
                {
                    takipDegiskeni = "";
                    TabloyuDoldur();
                }
                else
                {
                    foreach (SeriesPoint p in chart.Series[0].Points)
                    {
                        if (p.Argument.ToString() == tiklananKategori)
                        {
                            view.ExplodedPoints.Add(p);
                            break;
                        }
                    }

                    takipDegiskeni = tiklananKategori;
                    TabloyuFiltrele(tiklananKategori);
                }
            }
            else
            {
                if (chart.Series.Count > 0)
                {
                    ((DoughnutSeriesView)chart.Series[0].View).ExplodedPoints.Clear();
                }
                takipDegiskeni = "";
                TabloyuDoldur();
            }
        }

        void TabloyuFiltrele(string kategoriAdi)
        {
            try
            {
                var hamVeriler = (from x in db.tbl_HesapGecmisi
                                  orderby x.HesapGecmisID descending
                                  select new { x.HesapAdi, x.HesapGecmisiAciklama, x.HesapGecmisiTutar, x.HesapGecmisiTarih }).ToList();

                var islenmis = hamVeriler
                    .Where(x => KategoriIsmiTemizle(x.HesapGecmisiAciklama) == kategoriAdi)
                    .Select(x => new
                    {
                        Hesap = x.HesapAdi,
                        Kategori = KategoriIsmiTemizle(x.HesapGecmisiAciklama),
                        Aciklama = x.HesapGecmisiAciklama,
                        Tutar = x.HesapGecmisiTutar,
                        Tarih = x.HesapGecmisiTarih
                    }).Take(50).ToList();

                gridSonHareketler.DataSource = islenmis;
            }
            catch { }
        }

        // --- GELİŞMİŞ GRAFİK ÇİZİM ---
        void GrafikleriCiz(string tur, int mod)
        {
            try
            {
                DateTime sinirTarih = BaslangicTarihiBul(mod);
                ChartControl aktifChart = tur == "Gider" ? chartGiderler : chartGelirler;
                aktifChart.Series.Clear();
                aktifChart.Titles.Clear();

                var hamVeri = db.tbl_HesapGecmisi.Where(x => x.HesapGecmisiTarih >= sinirTarih).ToList();

                var veriler = hamVeri
                    .Where(x => tur == "Gider" ? x.HesapGecmisiTutar < 0 : x.HesapGecmisiTutar > 0)
                    // Transfer ve Virman içerenleri grafiğe ALMA
                    .Where(x => !string.IsNullOrEmpty(x.HesapGecmisiAciklama) &&
                                !x.HesapGecmisiAciklama.ToLower().Contains("transfer") &&
                                !x.HesapGecmisiAciklama.ToLower().Contains("virman"))
                    .Select(x => new
                    {
                        SafKategori = KategoriIsmiTemizle(x.HesapGecmisiAciklama), // Akıllı Temizlik Burada
                        Tutar = Math.Abs((decimal)x.HesapGecmisiTutar)
                    })
                    .GroupBy(x => x.SafKategori)
                    .Select(g => new { Ad = g.Key, Tutar = g.Sum(x => x.Tutar) })
                    .OrderByDescending(x => x.Tutar)
                    .ToList();

                int gosterilecekAdet = 5;
                var sonListe = veriler.Take(gosterilecekAdet).ToList();
                decimal digerToplam = veriler.Skip(gosterilecekAdet).Sum(x => x.Tutar);
                if (digerToplam > 0) sonListe.Add(new { Ad = "DİĞER", Tutar = digerToplam });

                Series s = new Series(tur, ViewType.Doughnut);

                if (sonListe.Count > 0)
                {
                    Palette customPalette = new Palette("NeonTema");
                    if (tur == "Gider")
                    {
                        customPalette.Add(cGiderNeon);
                        customPalette.Add(Color.FromArgb(255, 140, 0));
                        customPalette.Add(Color.FromArgb(255, 0, 255));
                        customPalette.Add(Color.Gray);
                    }
                    else
                    {
                        customPalette.Add(cGelirNeon);
                        customPalette.Add(Color.FromArgb(0, 191, 255));
                        customPalette.Add(Color.FromArgb(0, 255, 255));
                        customPalette.Add(Color.Gray);
                    }
                    aktifChart.PaletteRepository.Clear();
                    aktifChart.PaletteRepository.Add("NeonTema", customPalette);
                    aktifChart.PaletteName = "NeonTema";

                    foreach (var item in sonListe) s.Points.Add(new SeriesPoint(item.Ad, item.Tutar));
                }
                else
                {
                    s.Points.Add(new SeriesPoint("Veri Yok", 1));
                }

                DoughnutSeriesView view = (DoughnutSeriesView)s.View;
                view.HoleRadiusPercent = 55;
                view.TotalLabel.Visible = true;
                view.TotalLabel.TextPattern = "{TV:C0}";
                view.TotalLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                view.TotalLabel.TextColor = Color.White;

                view.ExplodeMode = PieExplodeMode.UsePoints;
                view.ExplodedDistancePercentage = 15;
                view.RuntimeExploding = false;

                aktifChart.AnimationStartMode = ChartAnimationMode.OnLoad;
                if (aktifChart.Diagram is SimpleDiagram diagram) diagram.Margins.All = 0;

                // --- GÜNCELLENEN KISIM: YÜZDELİK EKLENDİ ---
                s.Label.TextPattern = "{A}: {V:C0} ({VP:P0})"; // P0 = % Yüzde (Ondalıksız)
                // -------------------------------------------

                s.Label.TextColor = Color.LightGray;
                s.Label.Border.Visibility = DefaultBoolean.False;
                s.Label.BackColor = Color.Transparent;

                ((DoughnutSeriesLabel)s.Label).Position = PieSeriesLabelPosition.Outside;

                aktifChart.Legend.Visibility = DefaultBoolean.False;
                aktifChart.Series.Add(s);
            }
            catch { }
        }

        // --- AKILLI KATEGORİ AYIKLAYICI (HEDEF VE PARANTEZ ÇÖZÜCÜ) ---
        string KategoriIsmiTemizle(string hamMetin)
        {
            if (string.IsNullOrEmpty(hamMetin)) return "Diğer";

            // 1. "Hedef(KategoriAdi)" formatını yakala
            // Eğer "Hedef(Tatil)" ise -> "Tatil" döner
            if (hamMetin.Contains("Hedef(") || hamMetin.Contains("Birikim("))
            {
                int basla = hamMetin.IndexOf("(") + 1;
                int bitir = hamMetin.IndexOf(")");
                if (bitir > basla)
                {
                    return hamMetin.Substring(basla, bitir - basla).Trim();
                }
            }

            string temiz = hamMetin;

            // 2. "Hedef | Araba Ödemesi" gibi durumlarda "|" ayracı varsa
            if (temiz.Contains("|"))
            {
                var parcalar = temiz.Split('|');
                string anaBaslik = parcalar[0].Trim();

                // Eğer başlık genel "Hedef" ise ve devamı varsa, devamını al (Örn: "Araba")
                if ((anaBaslik == "Hedef" || anaBaslik == "Birikim") && parcalar.Length > 1)
                {
                    string detay = parcalar[1].Trim();
                    // "Araba Ödemesi" -> "Araba" olsun diye "Ödemesi" kelimesini silebiliriz
                    if (detay.EndsWith("Ödemesi")) detay = detay.Replace("Ödemesi", "").Trim();
                    return detay;
                }

                // Değilse (Örn: "Transfer | Akbank") başlığı al
                temiz = anaBaslik;
            }

            // 3. Standart temizlikler
            if (temiz.Contains("(")) temiz = temiz.Split('(')[0];
            if (temiz.Contains(":"))
            {
                var parcalar = temiz.Split(':');
                if (parcalar.Length > 1) temiz = parcalar[1];
            }

            return temiz.Trim();
        }

        void KartYapisiOlustur(TileItem tile, Color neonRenk, Color arkaRenk)
        {
            tile.Elements.Clear();
            TileItemElement baslik = new TileItemElement();
            baslik.TextAlignment = TileItemContentAlignment.TopLeft;
            baslik.Appearance.Normal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            baslik.Appearance.Normal.ForeColor = cYaziBaslik;
            tile.Elements.Add(baslik);

            TileItemElement tutar = new TileItemElement();
            tutar.TextAlignment = TileItemContentAlignment.MiddleCenter;
            tutar.Text = "₺0,00";
            tutar.Appearance.Normal.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            tutar.Appearance.Normal.ForeColor = neonRenk;
            tile.Elements.Add(tutar);

            TileItemElement serit = new TileItemElement();
            serit.Text = ""; serit.Height = 6; serit.Width = 300; serit.StretchHorizontal = true;
            serit.TextAlignment = TileItemContentAlignment.BottomLeft;
            serit.Appearance.Normal.BackColor = neonRenk;
            tile.Elements.Add(serit);

            tile.AppearanceItem.Normal.BackColor = arkaRenk;
            tile.AppearanceItem.Normal.BorderColor = cArkaPlan;
        }

        void TileYaz(TileItem item, string baslik, decimal tutar)
        {
            if (item.Elements.Count > 0) item.Elements[0].Text = baslik;
            if (item.Elements.Count > 1) item.Elements[1].Text = tutar.ToString("C2");
        }

        void ModernArayuzAyarlari()
        {
            panelUstKisim.BackColor = cArkaPlan;
            panelGelirKutu.BackColor = cArkaPlan;
            panelGiderKutu.BackColor = cArkaPlan;
            panelAltKisim.BackColor = cArkaPlan;
            groupHizliEkle.Appearance.BackColor = Color.FromArgb(30, 30, 35);
            groupHizliEkle.Appearance.BorderColor = Color.FromArgb(60, 60, 60);

            chartGiderler.BackColor = Color.Transparent;
            chartGiderler.BorderOptions.Visibility = DefaultBoolean.False;
            chartGelirler.BackColor = Color.Transparent;
            chartGelirler.BorderOptions.Visibility = DefaultBoolean.False;

            InputStiliVer(txtTutar);
            InputStiliVer(txtAciklama);
            ComboStiliVer(lueHesap);
            ComboStiliVer(lueKategori);

            gridView1.Appearance.HeaderPanel.BackColor = Color.FromArgb(35, 35, 40);
            gridView1.Appearance.HeaderPanel.ForeColor = cMaviNeon;
            gridView1.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            gridView1.Appearance.Row.BackColor = cArkaPlan;
            gridView1.Appearance.Row.ForeColor = Color.WhiteSmoke;
            gridView1.Appearance.Empty.BackColor = cArkaPlan;
            gridView1.OptionsSelection.EnableAppearanceHotTrackedRow = DefaultBoolean.True;
            gridView1.Appearance.HotTrackedRow.BackColor = Color.FromArgb(40, 40, 50);
            gridView1.Appearance.HotTrackedRow.Options.UseBackColor = true;
            gridView1.RowCellStyle += gridView1_RowCellStyle;
        }

        void InputStiliVer(TextEdit txt)
        {
            txt.BackColor = Color.FromArgb(35, 35, 40);
            txt.ForeColor = Color.White;
            txt.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            txt.Properties.Appearance.BorderColor = Color.FromArgb(60, 60, 60);
            txt.Properties.AppearanceFocused.BorderColor = cMaviNeon;
        }

        void ComboStiliVer(LookUpEdit lue)
        {
            lue.BackColor = Color.FromArgb(35, 35, 40);
            lue.ForeColor = Color.White;
            lue.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            lue.Properties.Appearance.BorderColor = Color.FromArgb(60, 60, 60);
            lue.Properties.AppearanceFocused.BorderColor = cMaviNeon;
            lue.Properties.DropDownRows = 10;
        }

        void ButonRenkAyarla(SimpleButton aktifButon, bool giderMi)
        {
            Color aktifRenk = giderMi ? cGiderNeon : cGelirNeon;
            Color pasifRenk = Color.Gray;
            var fontPasif = new Font("Segoe UI", 9, FontStyle.Regular);
            var fontAktif = new Font("Segoe UI", 9, FontStyle.Bold);

            if (giderMi)
            {
                btnGiderBugun.Appearance.ForeColor = pasifRenk; btnGiderBugun.Appearance.Font = fontPasif;
                btnGiderHafta.Appearance.ForeColor = pasifRenk; btnGiderHafta.Appearance.Font = fontPasif;
                btnGiderAy.Appearance.ForeColor = pasifRenk; btnGiderAy.Appearance.Font = fontPasif;
            }
            else
            {
                btnGelirBugun.Appearance.ForeColor = pasifRenk; btnGelirBugun.Appearance.Font = fontPasif;
                btnGelirHafta.Appearance.ForeColor = pasifRenk; btnGelirHafta.Appearance.Font = fontPasif;
                btnGelirAy.Appearance.ForeColor = pasifRenk; btnGelirAy.Appearance.Font = fontPasif;
            }
            aktifButon.Appearance.ForeColor = aktifRenk;
            aktifButon.Appearance.Font = fontAktif;
        }

        void GiderModunuUygula(int mod)
        {
            giderModu = mod;
            if (mod == 0) ButonRenkAyarla(btnGiderBugun, true);
            else if (mod == 1) ButonRenkAyarla(btnGiderHafta, true);
            else ButonRenkAyarla(btnGiderAy, true);
            GrafikleriCiz("Gider", mod);
            KartlariGuncelle();
        }

        void GelirModunuUygula(int mod)
        {
            gelirModu = mod;
            if (mod == 0) ButonRenkAyarla(btnGelirBugun, false);
            else if (mod == 1) ButonRenkAyarla(btnGelirHafta, false);
            else ButonRenkAyarla(btnGelirAy, false);
            GrafikleriCiz("Gelir", mod);
            KartlariGuncelle();
        }

        private void tileGelir_ItemClick(object sender, TileItemEventArgs e) => GelirModunuUygula((gelirModu + 1) % 3);
        private void tileGider_ItemClick(object sender, TileItemEventArgs e) => GiderModunuUygula((giderModu + 1) % 3);

        private void btnGiderBugun_Click(object sender, EventArgs e) => GiderModunuUygula(0);
        private void btnGiderHafta_Click(object sender, EventArgs e) => GiderModunuUygula(1);
        private void btnGiderAy_Click(object sender, EventArgs e) => GiderModunuUygula(2);

        private void btnGelirBugun_Click(object sender, EventArgs e) => GelirModunuUygula(0);
        private void btnGelirHafta_Click(object sender, EventArgs e) => GelirModunuUygula(1);
        private void btnGelirAy_Click(object sender, EventArgs e) => GelirModunuUygula(2);

        void KartlariGuncelle()
        {
            try
            {
                decimal toplamBakiye = db.tbl_Accounts.Sum(x => (decimal?)x.AccountBalance) ?? 0;
                TileYaz(tileBakiye, "TOPLAM VARLIK", toplamBakiye);
                decimal gelirTutar = HesaplaTariheGore(gelirModu, true);
                TileYaz(tileGelir, ModIsmiVer(gelirModu) + " GELİR", gelirTutar);
                decimal giderTutar = HesaplaTariheGore(giderModu, false);
                TileYaz(tileGider, ModIsmiVer(giderModu) + " GİDER", giderTutar);
            }
            catch { }
        }

        DateTime BaslangicTarihiBul(int mod)
        {
            DateTime bugun = DateTime.Today;
            if (mod == 0) return bugun;
            if (mod == 1)
            {
                int dayOfWeek = (int)bugun.DayOfWeek;
                if (dayOfWeek == 0) dayOfWeek = 7;
                return bugun.AddDays(-(dayOfWeek - 1));
            }
            return new DateTime(bugun.Year, bugun.Month, 1);
        }

        decimal HesaplaTariheGore(int mod, bool gelirMi)
        {
            DateTime baslangic = BaslangicTarihiBul(mod);
            var sorgu = db.tbl_HesapGecmisi.Where(x => x.HesapGecmisiTarih >= baslangic);
            if (gelirMi) return sorgu.Where(x => x.HesapGecmisiTutar > 0).Sum(x => (decimal?)x.HesapGecmisiTutar) ?? 0;
            else return sorgu.Where(x => x.HesapGecmisiTutar < 0).Sum(x => (decimal?)Math.Abs((decimal)x.HesapGecmisiTutar)) ?? 0;
        }

        string ModIsmiVer(int mod)
        {
            if (mod == 0) return "BUGÜN";
            if (mod == 1) return "BU HAFTA";
            return "BU AY";
        }

        void VerileriYukle()
        {
            try
            {
                var kat = db.tbl_Categories.Select(x => new { Ad = x.CategoryName, ID = x.CategoryID }).ToList();
                lueKategori.Properties.DataSource = kat; lueKategori.Properties.DisplayMember = "Ad"; lueKategori.Properties.ValueMember = "ID";
                lueKategori.Properties.PopulateColumns(); if (lueKategori.Properties.Columns["ID"] != null) lueKategori.Properties.Columns["ID"].Visible = false;

                var hes = db.tbl_Accounts.Select(x => new { Ad = x.AccountName, ID = x.AccountID }).ToList();
                lueHesap.Properties.DataSource = hes; lueHesap.Properties.DisplayMember = "Ad"; lueHesap.Properties.ValueMember = "ID";
                lueHesap.Properties.PopulateColumns(); if (lueHesap.Properties.Columns["ID"] != null) lueHesap.Properties.Columns["ID"].Visible = false;
            }
            catch { }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTutar.EditValue == null || lueKategori.EditValue == null || lueHesap.EditValue == null) return;
                decimal tutar = Convert.ToDecimal(txtTutar.EditValue);
                var hsp = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == lueHesap.Text);
                if (hsp != null)
                {
                    hsp.AccountBalance -= tutar;
                    string ack = string.IsNullOrEmpty(txtAciklama.Text) ? lueKategori.Text : lueKategori.Text + " | " + txtAciklama.Text;

                    db.tbl_HesapGecmisi.Add(new tbl_HesapGecmisi { HesapAdi = lueHesap.Text, HesapGecmisiTutar = -tutar, HesapGecmisiAciklama = ack, HesapGecmisiTarih = DateTime.Now });
                    db.SaveChanges();
                    txtTutar.EditValue = null; txtAciklama.Text = "";
                    GiderModunuUygula(giderModu);
                    GelirModunuUygula(gelirModu);
                    TabloyuDoldur();
                }
            }
            catch { }
        }

        void TabloyuDoldur()
        {
            try
            {
                var hamVeriler = (from x in db.tbl_HesapGecmisi
                                  orderby x.HesapGecmisID descending
                                  select new { x.HesapAdi, x.HesapGecmisiAciklama, x.HesapGecmisiTutar, x.HesapGecmisiTarih }).Take(50).ToList();

                var islenmis = hamVeriler
                    .Where(x => !string.IsNullOrEmpty(x.HesapGecmisiAciklama) &&
                                !x.HesapGecmisiAciklama.ToLower().Contains("transfer") &&
                                !x.HesapGecmisiAciklama.ToLower().Contains("virman"))
                    .Select(x => new
                    {
                        Hesap = x.HesapAdi,
                        Kategori = KategoriIsmiTemizle(x.HesapGecmisiAciklama),
                        Aciklama = x.HesapGecmisiAciklama,
                        Tutar = x.HesapGecmisiTutar,
                        Tarih = x.HesapGecmisiTarih
                    }).Take(20).ToList();

                gridSonHareketler.DataSource = islenmis;

                if (gridView1.Columns["Tarih"] != null)
                {
                    gridView1.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                    gridView1.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                }
                gridView1.BestFitColumns();
            }
            catch { }
        }

        private void gridView1_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName == "Tutar")
            {
                try
                {
                    decimal v = Convert.ToDecimal(e.CellValue);
                    e.Appearance.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    e.Appearance.ForeColor = v > 0 ? cGelirNeon : cGiderNeon;
                }
                catch { }
            }
        }
    }
}