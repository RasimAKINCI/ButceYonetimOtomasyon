using ButceYonetimOtomasyon.Entitiy;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors.Controls;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class HarcamaEkleFrm : Form
    {
        public HarcamaEkleFrm()
        {
            InitializeComponent();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        private void HarcamaEkleFrm_Load(object sender, EventArgs e)
        {
            this.Activated += HarcamaEkleFrm_Activated;

            VerileriDoldur();
            GridViewAyarlariniYap();
            Listele();
            Temizle();
        }

        private void HarcamaEkleFrm_Activated(object sender, EventArgs e)
        {
            Listele();
            VerileriDoldur(false);
        }

        void VerileriDoldur(bool secimiSifirla = true)
        {
            try
            {
                var seciliHesap = lueHesap.EditValue;
                var seciliKategori = lueKategori.EditValue;

                using (DbButceOtomasyonEntities7 dbYeni = new DbButceOtomasyonEntities7())
                {
                    // Hesaplar
                    var hesaplar = (from x in dbYeni.tbl_Accounts.AsNoTracking()
                                    select new { Ad = x.AccountName }).ToList();
                    lueHesap.Properties.DataSource = hesaplar;
                    lueHesap.Properties.DisplayMember = "Ad";
                    lueHesap.Properties.ValueMember = "Ad";
                    lueHesap.Properties.NullText = "Seçiniz...";
                    lueHesap.Properties.Columns.Clear();
                    lueHesap.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Hesap Adı"));

                    // Kategoriler
                    var kategoriler = (from x in dbYeni.tbl_Categories.AsNoTracking()
                                       select new { Ad = x.CategoryName }).ToList();
                    lueKategori.Properties.DataSource = kategoriler;
                    lueKategori.Properties.DisplayMember = "Ad";
                    lueKategori.Properties.ValueMember = "Ad";
                    lueKategori.Properties.NullText = "Seçiniz...";
                    lueKategori.Properties.Columns.Clear();
                    lueKategori.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Kategori Adı"));
                }

                if (secimiSifirla)
                {
                    lueHesap.EditValue = null;
                    lueKategori.EditValue = null;
                }
                else
                {
                    lueHesap.EditValue = seciliHesap;
                    lueKategori.EditValue = seciliKategori;
                }
            }
            catch { }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (lueHesap.EditValue == null || lueKategori.EditValue == null)
                {
                    MessageBox.Show("Lütfen hesap ve kategori seçiniz.", "Uyarı");
                    return;
                }

                string secilenHesap = lueHesap.Text;
                string secilenKategori = lueKategori.Text;
                string aciklama = txtAciklama.Text;
                decimal tutar = 0;

                if (txtTutar.EditValue == null || !decimal.TryParse(txtTutar.EditValue.ToString(), out tutar) || tutar <= 0)
                {
                    MessageBox.Show("Geçerli bir tutar giriniz.", "Hata");
                    return;
                }

                var hesap = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == secilenHesap);

                if (hesap != null)
                {
                    if (hesap.AccountBalance < tutar)
                    {
                        MessageBox.Show($"Yetersiz Bakiye! Mevcut: {hesap.AccountBalance:C2}", "Uyarı");
                        return;
                    }

                    // İşlemler
                    hesap.AccountBalance -= tutar;

                    tbl_HesapGecmisi yeniGider = new tbl_HesapGecmisi();
                    yeniGider.HesapAdi = secilenHesap;
                    yeniGider.HesapGecmisiTutar = tutar * -1; // Gider

                    yeniGider.HesapGecmisiAciklama = string.IsNullOrEmpty(aciklama)
                                                     ? secilenKategori
                                                     : $"{secilenKategori} | {aciklama}";

                    yeniGider.HesapGecmisiTarih = DateTime.Now;

                    db.tbl_HesapGecmisi.Add(yeniGider);
                    db.SaveChanges();

                    MessageBox.Show("Harcama kaydedildi.", "Bilgi");
                    Listele();
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // --- İSMİ TEMİZLEME MOTORU ---
        string KategoriIsmiTemizle(string hamMetin)
        {
            if (string.IsNullOrEmpty(hamMetin)) return "Diğer";
            if (hamMetin.Contains("|")) return hamMetin.Split('|')[0].Trim();
            if (hamMetin.Contains(":")) return hamMetin.Split(':')[0].Trim();
            return hamMetin;
        }

        string AciklamaAyikla(string hamMetin)
        {
            if (string.IsNullOrEmpty(hamMetin)) return "";
            if (hamMetin.Contains("|")) return hamMetin.Split('|')[1].Trim();
            return "";
        }

        void Listele()
        {
            try
            {
                using (DbButceOtomasyonEntities7 dbYeni = new DbButceOtomasyonEntities7())
                {
                    var hamVeriler = (from x in dbYeni.tbl_HesapGecmisi.AsNoTracking()
                                      where x.HesapGecmisiTutar < 0
                                      orderby x.HesapGecmisiTarih descending
                                      select new
                                      {
                                          x.HesapGecmisID,
                                          Hesap = x.HesapAdi,
                                          HamAciklama = x.HesapGecmisiAciklama,
                                          Tutar = x.HesapGecmisiTutar,
                                          Tarih = x.HesapGecmisiTarih
                                      }).Take(100).ToList();

                    var islenmisVeriler = hamVeriler
                        .Where(x => x.HamAciklama != null &&
                                    (!x.HamAciklama.ToLower().Contains("transfer") &&
                                     !x.HamAciklama.ToLower().Contains("virman")))
                        .Select(x => new
                        {
                            Kategori = KategoriIsmiTemizle(x.HamAciklama),
                            HesapAdi = x.Hesap,
                            Aciklama = AciklamaAyikla(x.HamAciklama),
                            Tutar = x.Tutar,
                            Tarih = x.Tarih
                        }).ToList();

                    gridControl1.DataSource = islenmisVeriler;
                }

                if (gridView1.Columns["Kategori"] != null) gridView1.Columns["Kategori"].Caption = "KATEGORİ";
                if (gridView1.Columns["HesapAdi"] != null) gridView1.Columns["HesapAdi"].Caption = "HESAP";
                if (gridView1.Columns["Aciklama"] != null) gridView1.Columns["Aciklama"].Caption = "AÇIKLAMA";

                if (gridView1.Columns["Tutar"] != null)
                {
                    gridView1.Columns["Tutar"].Caption = "TUTAR";
                    gridView1.Columns["Tutar"].DisplayFormat.FormatType = FormatType.Numeric;
                    gridView1.Columns["Tutar"].DisplayFormat.FormatString = "c2";
                    gridView1.Columns["Tutar"].SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum;
                    gridView1.Columns["Tutar"].SummaryItem.DisplayFormat = "{0:C2}";
                }

                if (gridView1.Columns["Tarih"] != null)
                {
                    gridView1.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                    gridView1.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                }

                gridView1.BestFitColumns();
            }
            catch { }
        }

        void GridViewAyarlariniYap()
        {
            gridView1.OptionsView.ShowFooter = true;
            gridView1.RowCellStyle += gridView1_RowCellStyle;
        }

        // Sadece Tutarı Kırmızı Yap (Sade ve Şık)
        private void gridView1_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName == "Tutar")
            {
                e.Appearance.ForeColor = Color.Crimson;
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
        }

        void Temizle()
        {
            txtAciklama.Text = "";
            txtTutar.EditValue = null;
            lueHesap.EditValue = null;
            lueKategori.EditValue = null;
        }
    }
}