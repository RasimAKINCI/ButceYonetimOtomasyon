using ButceYonetimOtomasyon.Entitiy;
using DevExpress.XtraEditors;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class OtomatıkIslemler : Form
    {
        public OtomatıkIslemler()
        {
            InitializeComponent();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // --- FORM YÜKLENİRKEN ---
        private void OtomatıkIslemler_Load_1(object sender, EventArgs e)
        {
            // 1. Verileri Doldur
            this.tbl_CategoriesTableAdapter1.Fill(this.dbButceOtomasyonDataSet10.tbl_Categories);
            this.tbl_AccountsTableAdapter1.Fill(this.dbButceOtomasyonDataSet9.tbl_Accounts);

            // 2. Kutu Ayarları
            lueHesapAdi1.Properties.DisplayMember = "AccountName";
            lueHesapAdi1.Properties.ValueMember = "AccountID";

            lueKategoriAdi1.Properties.DisplayMember = "CategoryName";
            lueKategoriAdi1.Properties.ValueMember = "CategoryID";

            lueHesapAdi1.EditValue = null;
            lueKategoriAdi1.EditValue = null;

            // 3. FİLTRE VARSAYILAN AYARI
            if (string.IsNullOrEmpty(cmbTarihFiltre.Text))
            {
                cmbTarihFiltre.Text = "Tümü";
            }

            // 4. Tabloyu Doldur
            listele();
        }

        // --- TARİH FİLTRESİ DEĞİŞİNCE ---
        // (Designer'dan cmbTarihFiltre'nin SelectedIndexChanged olayına bağlamayı unutma!)
        private void cmbTarihFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            listele();
        }

        void listele()
        {
            // --- TARİH FİLTRESİ MANTIĞI ---
            string sureSecimi = cmbTarihFiltre.Text;
            DateTime baslangicTarihi = DateTime.MinValue; // Varsayılan: En eski tarih (Tümü)

            if (sureSecimi == "Son 24 Saat")
                baslangicTarihi = DateTime.Now.AddDays(-1);
            else if (sureSecimi == "Son 1 Hafta")
                baslangicTarihi = DateTime.Now.AddDays(-7);
            else if (sureSecimi == "Son 1 Ay")
                baslangicTarihi = DateTime.Now.AddMonths(-1);
            else if (sureSecimi == "Son 1 Yıl")
                baslangicTarihi = DateTime.Now.AddYears(-1);

            // --- VERİ ÇEKME (FİLTRELİ) ---
            // SonIslemTarihi bizim belirlediğimiz tarihten büyük olanları getir.
            var degerler = (from x in db.tbl_Recurring
                            where x.SonIslemTarihi >= baslangicTarihi
                            orderby x.SonIslemTarihi descending // En son işlem en üstte
                            select new
                            {
                                ID = x.RecurringID,
                                Hesap = x.AccountName,
                                Kategori = x.CategoryName,
                                Tutar = x.RecurringAmont,
                                Aciklama = x.Aciklama,
                                Periyot = x.Periot,
                                Tarih = x.SonIslemTarihi, // İşlemin yapıldığı tarih
                                Durum = x.IsActive
                            }).ToList();

            gridControl2.DataSource = degerler;

            // ID Sütununu Gizle
            if (gridView2.Columns["ID"] != null) gridView2.Columns["ID"].Visible = false;

            // Sütunları sığdır
            gridView2.BestFitColumns();
        }

        void temizle()
        {
            txtTutar1.Text = "";
            textAciklama1.Text = "";
            textPeriyot1.Text = "";
            chkDurum1.Checked = false;
            lueHesapAdi1.EditValue = null;
            lueKategoriAdi1.EditValue = null;
            txtTutar1.Focus();
        }

        // --- 1. EKLEME BUTONU ---
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(lueHesapAdi1.Text) || string.IsNullOrEmpty(lueKategoriAdi1.Text) || string.IsNullOrEmpty(txtTutar1.Text))
                {
                    MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Uyarı");
                    return;
                }

                decimal girilenTutar = 0;
                string tutarYazisi = txtTutar1.Text.Replace(".", ",");
                if (!decimal.TryParse(tutarYazisi, out girilenTutar))
                {
                    MessageBox.Show("Geçerli bir tutar giriniz.", "Hata");
                    return;
                }

                // A) LİSTEYE KAYDET
                tbl_Recurring t = new tbl_Recurring();
                t.AccountName = lueHesapAdi1.Text;
                t.CategoryName = lueKategoriAdi1.Text;
                t.RecurringAmont = girilenTutar;
                t.Aciklama = textAciklama1.Text;
                t.Periot = textPeriyot1.Text;

                // İSTEĞİN ÜZERİNE: Ekleme anının tarihini basıyoruz
                t.SonIslemTarihi = DateTime.Now;

                t.IsActive = chkDurum1.Checked;

                db.tbl_Recurring.Add(t);

                // B) EĞER AKTİF İSE -> İŞLEM YAP (HESAP GEÇMİŞİ)
                if (chkDurum1.Checked == true)
                {
                    var hesap = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == lueHesapAdi1.Text);
                    if (hesap != null)
                    {
                        hesap.AccountBalance -= girilenTutar; // Para Düş

                        tbl_HesapGecmisi gecmis = new tbl_HesapGecmisi();
                        gecmis.HesapAdi = lueHesapAdi1.Text;
                        gecmis.HesapGecmisiTutar = girilenTutar * -1; // Eksi Tutar
                        gecmis.HesapGecmisiAciklama = $"{lueKategoriAdi1.Text} | {textAciklama1.Text} (Otomatik)";
                        gecmis.HesapGecmisiTarih = DateTime.Now;

                        db.tbl_HesapGecmisi.Add(gecmis);
                    }
                }

                db.SaveChanges();

                if (chkDurum1.Checked)
                    MessageBox.Show("Talimat Eklendi ve İşlendi (Aktif).", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Talimat Eklendi (Pasif).", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                listele();
                temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // --- 2. GÜNCELLEME BUTONU ---
        private void simpleButton4_Click(object sender, EventArgs e)
        {
            try
            {
                var idDegeri = gridView2.GetFocusedRowCellValue("ID");
                if (idDegeri == null) { MessageBox.Show("Güncellenecek satırı seçiniz."); return; }

                decimal yeniTutar = 0;
                string tutarYazisi = txtTutar1.Text.Replace(".", ",");
                if (!decimal.TryParse(tutarYazisi, out yeniTutar)) return;

                int id = Convert.ToInt32(idDegeri);
                var guncellenecek = db.tbl_Recurring.Find(id);

                if (guncellenecek != null)
                {
                    bool eskiDurum = guncellenecek.IsActive;
                    bool yeniDurum = chkDurum1.Checked;

                    // BİLGİLERİ GÜNCELLE
                    guncellenecek.AccountName = lueHesapAdi1.Text;
                    guncellenecek.CategoryName = lueKategoriAdi1.Text;
                    guncellenecek.RecurringAmont = yeniTutar;
                    guncellenecek.Aciklama = textAciklama1.Text;
                    guncellenecek.Periot = textPeriyot1.Text;
                    guncellenecek.IsActive = yeniDurum;

                    // İSTEĞİN ÜZERİNE: Güncelleme anının tarihini basıyoruz.
                    // Böylece filtrede "Son 24 Saat" seçince bu kayıt görünür.
                    guncellenecek.SonIslemTarihi = DateTime.Now;

                    string sonucMesaji = "Bilgiler Güncellendi.";

                    // SENARYO 1: PASİF -> AKTİF (BAŞLAT)
                    if (eskiDurum == false && yeniDurum == true)
                    {
                        var hesap = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == lueHesapAdi1.Text);
                        if (hesap != null)
                        {
                            // Parayı Düş
                            hesap.AccountBalance -= yeniTutar;

                            // Geçmişe Yaz
                            tbl_HesapGecmisi gecmis = new tbl_HesapGecmisi();
                            gecmis.HesapAdi = lueHesapAdi1.Text;
                            gecmis.HesapGecmisiTutar = yeniTutar * -1;
                            gecmis.HesapGecmisiAciklama = $"{lueKategoriAdi1.Text} | {textAciklama1.Text} (Aktifleştirildi)";
                            gecmis.HesapGecmisiTarih = DateTime.Now;
                            db.tbl_HesapGecmisi.Add(gecmis);

                            sonucMesaji = "Talimat AKTİFLEŞTİRİLDİ, para çekildi.";
                        }
                    }
                    // SENARYO 2: AKTİF -> PASİF (DURDUR)
                    else if (eskiDurum == true && yeniDurum == false)
                    {
                        sonucMesaji = "Talimat PASİFE alındı, ödeme durduruldu.";
                    }

                    db.SaveChanges();
                    MessageBox.Show(sonucMesaji, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    listele();
                    temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        // --- 3. SİLME BUTONU ---
        private void simpleButton3_Click(object sender, EventArgs e)
        {
            try
            {
                var idDegeri = gridView2.GetFocusedRowCellValue("ID");
                if (idDegeri == null) { MessageBox.Show("Silinecek satırı seçiniz."); return; }

                int id = Convert.ToInt32(idDegeri);
                var silinecek = db.tbl_Recurring.Find(id);

                if (silinecek != null)
                {
                    string mesaj = silinecek.IsActive == true
                        ? "BU TALİMAT ŞU AN AKTİF! Silerseniz ödeme duracak. Emin misiniz?"
                        : "Bu talimatı silmek istiyor musunuz?";

                    if (MessageBox.Show(mesaj, "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        db.tbl_Recurring.Remove(silinecek);
                        db.SaveChanges();
                        listele();
                        temizle();
                        MessageBox.Show("Kayıt silindi.", "Bilgi");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
        }

        // --- GRID SATIR TIKLAMA (VERİLERİ DOLDUR) ---
        private void gridView2_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            try
            {
                var hesapAdi = gridView2.GetFocusedRowCellValue("Hesap");
                var kategoriAdi = gridView2.GetFocusedRowCellValue("Kategori");
                var tutar = gridView2.GetFocusedRowCellValue("Tutar");
                var aciklama = gridView2.GetFocusedRowCellValue("Aciklama");
                var periyot = gridView2.GetFocusedRowCellValue("Periyot");
                var durum = gridView2.GetFocusedRowCellValue("Durum");

                if (hesapAdi != null)
                {
                    var h = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == hesapAdi.ToString());
                    if (h != null) lueHesapAdi1.EditValue = h.AccountID;
                }
                if (kategoriAdi != null)
                {
                    var k = db.tbl_Categories.FirstOrDefault(x => x.CategoryName == kategoriAdi.ToString());
                    if (k != null) lueKategoriAdi1.EditValue = k.CategoryID;
                }
                if (tutar != null) txtTutar1.Text = tutar.ToString();
                if (aciklama != null) textAciklama1.Text = aciklama.ToString();
                if (periyot != null) textPeriyot1.Text = periyot.ToString();

                if (durum != null && (durum.ToString() == "True" || durum.ToString() == "1"))
                    chkDurum1.Checked = true;
                else
                    chkDurum1.Checked = false;
            }
            catch { }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            listele();
        }
    }
}