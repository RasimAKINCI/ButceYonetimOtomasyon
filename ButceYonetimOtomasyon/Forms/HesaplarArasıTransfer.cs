using ButceYonetimOtomasyon.Entitiy;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;

namespace ButceYonetimOtomasyon.Forms
{
    // DÜZELTME BURADA: ": Form" yerine ": DevExpress.XtraEditors.XtraForm" yazıldı.
    public partial class HesaplarArasıTransfer : DevExpress.XtraEditors.XtraForm
    {
        public HesaplarArasıTransfer()
        {
            InitializeComponent();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        private void HesaplarArasıTransfer_Load(object sender, EventArgs e)
        {
            HesaplariDoldur();
            GridViewAyarlariniYap();
            Listele();
        }

        void HesaplariDoldur()
        {
            var hesaplar = (from x in db.tbl_Accounts
                            select new
                            {
                                HesapAdi = x.AccountName,
                                Bakiye = x.AccountBalance
                            }).ToList();

            lueGonderenHesap.Properties.DataSource = hesaplar;
            lueGonderenHesap.Properties.DisplayMember = "HesapAdi";
            lueGonderenHesap.Properties.ValueMember = "HesapAdi";

            lueAlanHesap.Properties.DataSource = hesaplar;
            lueAlanHesap.Properties.DisplayMember = "HesapAdi";
            lueAlanHesap.Properties.ValueMember = "HesapAdi";
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(lueGonderenHesap.Text) || string.IsNullOrEmpty(lueAlanHesap.Text))
                {
                    MessageBox.Show("Lütfen hesapları seçiniz.", "Uyarı"); return;
                }

                if (lueGonderenHesap.Text == lueAlanHesap.Text)
                {
                    MessageBox.Show("Gönderen ve Alan hesap aynı olamaz.", "Hata"); return;
                }

                decimal miktar = 0;
                if (!decimal.TryParse(txtTutar.Text, out miktar) || miktar <= 0)
                {
                    MessageBox.Show("Geçerli bir tutar giriniz.", "Hata"); return;
                }

                string gonderenAd = lueGonderenHesap.Text;
                string alanAd = lueAlanHesap.Text;
                string kullaniciNotu = txtAciklama.Text;

                var gonderenHesap = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == gonderenAd);
                var alanHesap = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == alanAd);

                if (gonderenHesap != null && alanHesap != null)
                {
                    if (gonderenHesap.AccountBalance < miktar)
                    {
                        MessageBox.Show($"Yetersiz Bakiye! Mevcut: {gonderenHesap.AccountBalance:C2}", "Uyarı"); return;
                    }

                    // A) Bakiyeleri Güncelle
                    gonderenHesap.AccountBalance -= miktar;
                    alanHesap.AccountBalance += miktar;

                    // B) Veritabanına Kayıt
                    // 1. Gönderen Kaydı
                    tbl_HesapGecmisi gonderenKaydi = new tbl_HesapGecmisi();
                    gonderenKaydi.HesapAdi = gonderenAd;
                    gonderenKaydi.HesapGecmisiTutar = miktar * -1;
                    gonderenKaydi.HesapGecmisiAciklama = $"Transfer|{alanAd}|{kullaniciNotu}";
                    gonderenKaydi.HesapGecmisiTarih = DateTime.Now;
                    db.tbl_HesapGecmisi.Add(gonderenKaydi);

                    // 2. Alan Kaydı
                    tbl_HesapGecmisi alanKaydi = new tbl_HesapGecmisi();
                    alanKaydi.HesapAdi = alanAd;
                    alanKaydi.HesapGecmisiTutar = miktar;
                    alanKaydi.HesapGecmisiAciklama = $"Transfer|{gonderenAd}|{kullaniciNotu}";
                    alanKaydi.HesapGecmisiTarih = DateTime.Now;
                    db.tbl_HesapGecmisi.Add(alanKaydi);

                    db.SaveChanges();
                    MessageBox.Show("Transfer başarıyla tamamlandı!", "Bilgi");

                    txtTutar.Text = "";
                    txtAciklama.Text = "";
                    Listele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        void Listele()
        {
            var veriler = db.tbl_HesapGecmisi
                            .Where(x => x.HesapGecmisiAciklama.StartsWith("Transfer|") &&
                                        x.HesapGecmisiTutar < 0)
                            .OrderByDescending(x => x.HesapGecmisiTarih)
                            .ToList();

            var sonuc = veriler.Select(x => new
            {
                ID = x.HesapGecmisID,
                Gonderen = x.HesapAdi,
                AlanHesap = Parcala(x.HesapGecmisiAciklama, 1),
                Aciklama = Parcala(x.HesapGecmisiAciklama, 2),
                Tutar = Math.Abs(x.HesapGecmisiTutar),
                Tarih = x.HesapGecmisiTarih
            }).ToList();

            gridControl1.DataSource = sonuc;

            if (gridView1.Columns["ID"] != null) gridView1.Columns["ID"].Visible = false;

            if (gridView1.Columns["Tarih"] != null)
            {
                gridView1.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                gridView1.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm:ss";
            }

            gridView1.BestFitColumns();
        }

        string Parcala(string metin, int sira)
        {
            try
            {
                string[] parcalar = metin.Split('|');
                if (parcalar.Length > sira) return parcalar[sira];
                return "";
            }
            catch { return ""; }
        }

        void GridViewAyarlariniYap()
        {
            // FOOTER KAPATILDI
            gridView1.OptionsView.ShowFooter = false;
            gridView1.FocusRectStyle = DrawFocusRectStyle.None;
        }

        private void gridView1_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName == "Tutar")
            {
                e.Appearance.ForeColor = Color.Gold; // Neon Sarı/Altın
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
        }
    }
}