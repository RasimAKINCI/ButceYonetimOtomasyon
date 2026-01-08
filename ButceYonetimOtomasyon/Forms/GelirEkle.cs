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
    public partial class GelirEkle : Form
    {
        public GelirEkle()
        {
            InitializeComponent();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        private void GelirEkle_Load(object sender, EventArgs e)
        {
            this.Activated += GelirEkle_Activated;

            HesaplariDoldur();
            KategorileriDoldur(); // YENİ: Kategorileri dolduruyoruz
            GridViewAyarlariniYap();
            Listele();
            Temizle();
        }

        private void GelirEkle_Activated(object sender, EventArgs e)
        {
            Listele();
            HesaplariDoldur(false);
            KategorileriDoldur(false);
        }

        // --- KATEGORİLERİ COMBOBOX'A DOLDURAN METOT (YENİ) ---
        void KategorileriDoldur(bool secimiSifirla = true)
        {
            try
            {
                var mevcutSecim = lueKategori.EditValue;
                using (DbButceOtomasyonEntities7 dbYeni = new DbButceOtomasyonEntities7())
                {
                    // İstersen buraya .Where(x => x.CategoryType == "Gelir") ekleyebilirsin
                    var kategoriler = (from x in dbYeni.tbl_Categories.AsNoTracking()
                                       select new { Ad = x.CategoryName, ID = x.CategoryID }).ToList();

                    lueKategori.Properties.DataSource = kategoriler;
                    lueKategori.Properties.DisplayMember = "Ad";
                    lueKategori.Properties.ValueMember = "Ad"; // Adını kaydedeceğimiz için ValueMember da Ad
                    lueKategori.Properties.NullText = "Kategori Seçiniz...";

                    lueKategori.Properties.Columns.Clear();
                    lueKategori.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Kategori"));
                }

                if (secimiSifirla) lueKategori.EditValue = null;
                else lueKategori.EditValue = mevcutSecim;
            }
            catch { }
        }

        // ... Diğer yardımcı metodların (GelirIsmiTemizle, AciklamaAyikla, Listele) AYNI KALSIN ...
        string GelirIsmiTemizle(string hamMetin)
        {
            if (string.IsNullOrEmpty(hamMetin)) return "Diğer";
            if (hamMetin.StartsWith("Otomatik") && hamMetin.Contains(":")) return hamMetin.Split(':')[1].Trim().Split('(')[0].Trim();
            if (hamMetin.Contains("Hedef") && hamMetin.Contains("|")) return hamMetin.Split('|')[1].Trim();
            if (hamMetin.Contains("-")) return hamMetin.Split('-')[0].Trim();
            if (hamMetin.Contains("|")) return hamMetin.Split('|')[0].Trim();
            if (hamMetin.Contains("(")) return hamMetin.Split('(')[0].Trim();
            return hamMetin;
        }

        string AciklamaAyikla(string hamMetin)
        {
            if (string.IsNullOrEmpty(hamMetin)) return "";
            if (hamMetin.Contains("-")) return hamMetin.Split('-')[1].Trim();
            if (hamMetin.Contains("|")) return hamMetin.Split('|')[1].Trim();
            if (hamMetin.Contains("(") && hamMetin.Contains(")"))
            {
                int p1 = hamMetin.IndexOf('(');
                int p2 = hamMetin.IndexOf(')');
                if (p2 > p1) return hamMetin.Substring(p1 + 1, p2 - p1 - 1).Trim();
            }
            if (hamMetin.StartsWith("Otomatik")) return "Otomatik İşlem";
            return "";
        }

        void Listele()
        {
            try
            {
                using (DbButceOtomasyonEntities7 dbYeni = new DbButceOtomasyonEntities7())
                {
                    var hamVeriler = (from x in dbYeni.tbl_HesapGecmisi.AsNoTracking()
                                      where x.HesapGecmisiTutar > 0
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
                                    !x.HamAciklama.ToLower().Contains("transfer") &&
                                    !x.HamAciklama.ToLower().Contains("virman"))
                        .Select(x => new
                        {
                            GelirIsmi = GelirIsmiTemizle(x.HamAciklama),
                            HesapAdi = x.Hesap,
                            Aciklama = AciklamaAyikla(x.HamAciklama),
                            Tutar = x.Tutar,
                            Tarih = x.Tarih
                        }).ToList();

                    gridControl1.DataSource = islenmisVeriler;
                }

                // --- SÜTUN BAŞLIKLARINI DÜZELT ---
                if (gridView1.Columns["GelirIsmi"] != null) gridView1.Columns["GelirIsmi"].Caption = "KATEGORİ";
                if (gridView1.Columns["HesapAdi"] != null) gridView1.Columns["HesapAdi"].Caption = "HESAP";
                if (gridView1.Columns["Aciklama"] != null) gridView1.Columns["Aciklama"].Caption = "AÇIKLAMA";
                if (gridView1.Columns["Tutar"] != null) gridView1.Columns["Tutar"].Caption = "TUTAR";
                if (gridView1.Columns["Tarih"] != null) gridView1.Columns["Tarih"].Caption = "TARİH";

                gridView1.BestFitColumns();
            }
            catch { }
        }

        void HesaplariDoldur(bool secimiSifirla = true)
        {
            try
            {
                var mevcutSecim = lueHesapAdi.EditValue;
                using (DbButceOtomasyonEntities7 dbYeni = new DbButceOtomasyonEntities7())
                {
                    var hesaplar = (from x in dbYeni.tbl_Accounts.AsNoTracking()
                                    select new { HesapAdi = x.AccountName }).ToList();

                    lueHesapAdi.Properties.DataSource = hesaplar;
                    lueHesapAdi.Properties.DisplayMember = "HesapAdi";
                    lueHesapAdi.Properties.ValueMember = "HesapAdi";
                    lueHesapAdi.Properties.NullText = "Seçiniz...";
                    lueHesapAdi.Properties.Columns.Clear();
                    lueHesapAdi.Properties.Columns.Add(new LookUpColumnInfo("HesapAdi", "Hesap Adı"));
                }
                if (secimiSifirla) lueHesapAdi.EditValue = null;
                else lueHesapAdi.EditValue = mevcutSecim;
            }
            catch { }
        }

        // --- KAYDETME MANTIĞI (GÜNCELLENDİ) ---
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (lueHesapAdi.EditValue == null)
                {
                    MessageBox.Show("Lütfen bir hesap seçiniz.", "Uyarı");
                    return;
                }
                if (lueKategori.EditValue == null) // Kategori Kontrolü
                {
                    MessageBox.Show("Lütfen bir kategori seçiniz.", "Uyarı");
                    return;
                }

                decimal tutar = 0;
                if (txtTutar.EditValue == null || !decimal.TryParse(txtTutar.EditValue.ToString(), out tutar) || tutar <= 0)
                {
                    MessageBox.Show("Lütfen geçerli bir tutar giriniz.", "Hata");
                    return;
                }

                string secilenHesap = lueHesapAdi.Text;
                string secilenKategori = lueKategori.Text; // ARTIK BURADAN ALIYORUZ
                string aciklama = txtAciklama.Text;

                var hesap = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == secilenHesap);

                if (hesap != null)
                {
                    hesap.AccountBalance += tutar;

                    tbl_HesapGecmisi yeniKayit = new tbl_HesapGecmisi();
                    yeniKayit.HesapAdi = secilenHesap;
                    yeniKayit.HesapGecmisiTutar = tutar;

                    // Açıklama formatı: Kategori | Açıklama
                    string tamAciklama = "";
                    if (!string.IsNullOrEmpty(aciklama))
                        tamAciklama = $"{secilenKategori} | {aciklama}";
                    else
                        tamAciklama = secilenKategori;

                    yeniKayit.HesapGecmisiAciklama = tamAciklama;
                    yeniKayit.HesapGecmisiTarih = DateTime.Now;

                    db.tbl_HesapGecmisi.Add(yeniKayit);
                    db.SaveChanges();

                    MessageBox.Show("Gelir başarıyla eklendi.", "Bilgi");
                    Listele();
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        void GridViewAyarlariniYap()
        {
            gridView1.OptionsView.ShowFooter = true;
            if (gridView1.Columns["Tutar"] != null)
            {
                gridView1.Columns["Tutar"].SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum;
                gridView1.Columns["Tutar"].SummaryItem.DisplayFormat = "Toplam: {0:C2}";
                gridView1.Columns["Tutar"].AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            }
            gridView1.RowCellStyle += gridView1_RowCellStyle;
        }

        private void gridView1_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName == "Tutar")
            {
                e.Appearance.ForeColor = Color.SeaGreen; // Canlı Yeşil
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
        }

        void Temizle()
        {
            lueKategori.EditValue = null;
            txtAciklama.Text = "";
            txtTutar.EditValue = null;
            lueHesapAdi.EditValue = null;
        }
    }
}