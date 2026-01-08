using ButceYonetimOtomasyon.Entitiy;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors.Controls;
using System.Data.Entity;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class OtomatıkIslemler : Form
    {
        public OtomatıkIslemler()
        {
            InitializeComponent();
        }

        public tbl_Bildirimler tbl_Bildirimler
        {
            get => default;
            set
            {
            }
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        Color cArkaPlan = Color.FromArgb(30, 30, 30);
        Color cPanelUst = Color.FromArgb(40, 40, 45);
        Color cInput = Color.FromArgb(50, 50, 55);
        Color cYazi = Color.White;
        Color cMaviButon = Color.FromArgb(0, 122, 204);

        bool isProgrammaticChange = false;

        private void OtomatıkIslemler_Load_1(object sender, EventArgs e)
        {
            try
            {
                this.BackColor = cArkaPlan;
                pnlUst.BackColor = cPanelUst;
                gridView1.Appearance.HeaderPanel.BackColor = cPanelUst;
                gridView1.Appearance.HeaderPanel.ForeColor = cMaviButon;
                gridView1.Appearance.Row.BackColor = cArkaPlan;
                gridView1.Appearance.Row.ForeColor = Color.White;

                chkAktif.Properties.OnText = "AKTİF";
                chkAktif.Properties.OffText = "PASİF";

                StilVer(txtTutar); StilVer(txtAciklama); StilVer(lueHesap);
                StilVer(lueKategori); StilVer(cmbPeriyot); StilVer(cmbIslemTuru);
                StilVer(dateBaslangic); StilVer(dateBitis);

                dateBaslangic.Properties.Mask.EditMask = "g";
                dateBaslangic.Properties.Mask.UseMaskAsDisplayFormat = true;
                dateBaslangic.Properties.VistaDisplayMode = DefaultBoolean.True;
                dateBaslangic.Properties.VistaEditTime = DefaultBoolean.False;

                gridView1.MouseDown -= gridView1_MouseDown;
                gridView1.MouseDown += gridView1_MouseDown;
                txtTutar.Click += TxtTutar_Click;

                cmbPeriyot.SelectedIndexChanged += TarihOtomasyonu_Tetikle;
                dateBaslangic.EditValueChanged += DateBaslangic_EditValueChanged;

                gridView1.OptionsView.ShowFooter = false;
                gridView1.OptionsBehavior.Editable = false;

                VerileriDoldur();
                PeriyotListesiniDoldur();

                cmbIslemTuru.Visible = false;
                cmbIslemTuru.SelectedIndex = -1;

                dateBaslangic.Properties.MinValue = DateTime.Today;
                dateBaslangic.EditValue = DateTime.Now;

                dateBitis.Properties.MinValue = DateTime.Today;
                dateBitis.EditValue = null;

                // --- MOTORU TETİKLE ---
                OtomatikIslemMotoru();

                listele();
                gridView1.RowCellStyle += gridView2_RowCellStyle;
                temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme Hatası: " + ex.Message);
            }
        }

        private void DateBaslangic_EditValueChanged(object sender, EventArgs e)
        {
            if (isProgrammaticChange) return;

            if (dateBaslangic.EditValue != null)
            {
                DateTime secilen = dateBaslangic.DateTime;
                isProgrammaticChange = true;

                if (secilen.Date > DateTime.Today)
                {
                    dateBaslangic.EditValue = secilen.Date;
                }
                else if (secilen.Date == DateTime.Today)
                {
                    dateBaslangic.EditValue = DateTime.Now;
                }
                isProgrammaticChange = false;

                dateBitis.Properties.MinValue = dateBaslangic.DateTime.Date;
                if (dateBitis.EditValue != null && dateBitis.DateTime < dateBaslangic.DateTime)
                {
                    dateBitis.EditValue = null;
                }
            }
            TarihOtomasyonu_Tetikle(sender, e);
        }

        private void TarihOtomasyonu_Tetikle(object sender, EventArgs e)
        {
            if (dateBaslangic.EditValue == null || cmbPeriyot.SelectedIndex == -1) return;

            DateTime baslangic = dateBaslangic.DateTime;
            string secilenPeriyot = cmbPeriyot.Text;

            if (secilenPeriyot.Contains("Günlük") && char.IsDigit(secilenPeriyot[0]))
            {
                int gunSayisi = Convert.ToInt32(secilenPeriyot.Split(' ')[0]);
                dateBitis.EditValue = baslangic.AddDays(gunSayisi);
                dateBitis.Enabled = false;
            }
            else
            {
                dateBitis.Enabled = true;
            }
        }

        void StilVer(Control c) { c.BackColor = cInput; c.ForeColor = cYazi; }

        void VerileriDoldur()
        {
            lueHesap.Properties.DataSource = db.tbl_Accounts.AsNoTracking().ToList();
            lueHesap.Properties.DisplayMember = "AccountName"; lueHesap.Properties.ValueMember = "AccountName";
            lueHesap.Properties.Columns.Clear();
            lueHesap.Properties.Columns.Add(new LookUpColumnInfo("AccountName", "Hesap"));

            lueKategori.Properties.DataSource = db.tbl_Categories.AsNoTracking().ToList();
            lueKategori.Properties.DisplayMember = "CategoryName"; lueKategori.Properties.ValueMember = "CategoryName";
            lueKategori.Properties.Columns.Clear();
            lueKategori.Properties.Columns.Add(new LookUpColumnInfo("CategoryName", "Kategori"));
        }

        void PeriyotListesiniDoldur()
        {
            cmbPeriyot.Properties.Items.Clear();
            cmbPeriyot.Properties.Items.AddRange(new object[] {
                "Günlük", "Haftalık", "Aylık", "Yıllık",
                "2 Günlük", "3 Günlük", "5 Günlük", "10 Günlük", "15 Günlük",
                "Hafta İçi (Pzt-Cum)", "Hafta Sonu (Cmt-Paz)"
            });
            cmbPeriyot.SelectedIndex = 0;
        }

        private void TxtTutar_Click(object sender, EventArgs e) { cmbIslemTuru.Visible = true; }

        bool GirisleriKontrolEt()
        {
            if (lueHesap.EditValue == null) { MessageBox.Show("Hesap seçiniz!", "Uyarı"); return false; }
            if (lueKategori.EditValue == null) { MessageBox.Show("Kategori seçiniz!", "Uyarı"); return false; }

            decimal tutar;
            if (string.IsNullOrEmpty(txtTutar.Text) || !decimal.TryParse(txtTutar.Text, out tutar) || tutar <= 0)
            { MessageBox.Show("Geçerli bir tutar giriniz!", "Uyarı"); return false; }

            if (dateBaslangic.EditValue == null) { MessageBox.Show("Başlangıç tarihi seçiniz!", "Uyarı"); return false; }

            return true;
        }

        // --- DÜZELTİLEN YER: OTOMATİK MOTOR ---
        void OtomatikIslemMotoru()
        {
            try
            {
                var list = db.tbl_Recurring.Where(x => x.IsActive == true).ToList();
                int sayac = 0;
                DateTime bugunTam = DateTime.Now.Date;

                foreach (var item in list)
                {
                    var hesap = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == item.AccountName);
                    if (hesap == null) { item.IsActive = false; continue; }

                    if (bugunTam < item.BaslangicTarihi.Date) continue;

                    DateTime referansTarih = item.SonIslemTarihi.Date;
                    DateTime olmasiGerekenTarih = HesaplaSonrakiTarih(referansTarih, item.Periot);

                    if (bugunTam >= olmasiGerekenTarih)
                    {
                        decimal tutar = item.RecurringAmont; // Veritabanındaki tutar (+ veya -)
                        DateTime islemZamani = DateTime.Now;

                        if (tutar < 0) // GİDER İŞLEMİ (Tutar Negatifse)
                        {
                            decimal kesilecekMiktar = Math.Abs(tutar); // Pozitif hali

                            if (hesap.AccountBalance >= kesilecekMiktar)
                            {
                                // YETERLİ BAKİYE: Parayı Kes
                                hesap.AccountBalance -= kesilecekMiktar;

                                GecmiseEkle(item.AccountName, tutar, item.CategoryName, item.Aciklama, "Otomatik Ödeme", islemZamani);
                                BildirimEkle("Otomatik Ödeme", $"{item.Aciklama} için {kesilecekMiktar:C2} hesabınızdan kesildi.");

                                item.SonIslemTarihi = islemZamani;
                                sayac++;
                            }
                            else
                            {
                                // YETERSİZ BAKİYE: Pasife Al
                                item.IsActive = false;
                                BildirimEkle("İşlem İptal Edildi ⚠️", $"Yetersiz bakiye nedeniyle '{item.Aciklama}' otomatik ödemesi yapılamadı ve talimat durduruldu.");
                                sayac++;
                            }
                        }
                        else // GELİR İŞLEMİ (Tutar Pozitifse)
                        {
                            // Parayı Ekle
                            hesap.AccountBalance += tutar;

                            GecmiseEkle(item.AccountName, tutar, item.CategoryName, item.Aciklama, "Otomatik Gelir", islemZamani);
                            BildirimEkle("Gelir Eklendi", $"{item.Aciklama} için {tutar:C2} hesabınıza eklendi.");

                            item.SonIslemTarihi = islemZamani;
                            sayac++;
                        }

                        // Bitiş Tarihi Kontrolü
                        if (item.IsActive == true && item.BitisTarihi.Year > 1900)
                        {
                            if (bugunTam >= item.BitisTarihi.Date)
                            {
                                item.IsActive = false;
                                BildirimEkle("Talimat Sona Erdi", $"{item.Aciklama} talimatının süresi doldu.");
                            }
                        }
                    }
                }

                if (sayac > 0)
                {
                    db.SaveChanges();
                    listele();
                }
            }
            catch (Exception ex) { }
        }

        DateTime HesaplaSonrakiTarih(DateTime referans, string periyot)
        {
            if (periyot == "Günlük") return referans.AddDays(1);
            if (periyot == "Haftalık") return referans.AddDays(7);
            if (periyot == "Aylık") return referans.AddMonths(1);
            if (periyot == "Yıllık") return referans.AddYears(1);

            if (periyot.Contains("Günlük") && char.IsDigit(periyot[0]))
            {
                int gun = Convert.ToInt32(periyot.Split(' ')[0]);
                return referans.AddDays(gun);
            }

            if (periyot.Contains("Hafta"))
            {
                DateTime sonraki = referans.AddDays(1);
                while (true)
                {
                    bool haftaSonu = (sonraki.DayOfWeek == DayOfWeek.Saturday || sonraki.DayOfWeek == DayOfWeek.Sunday);
                    if (periyot.Contains("Hafta İçi") && !haftaSonu) return sonraki;
                    if (periyot.Contains("Hafta Sonu") && haftaSonu) return sonraki;
                    sonraki = sonraki.AddDays(1);
                }
            }
            return referans.AddDays(1);
        }

        void BildirimEkle(string baslik, string mesaj)
        {
            try
            {
                tbl_Bildirimler bildirim = new tbl_Bildirimler();
                bildirim.BildirimBaşlık = baslik;
                bildirim.BildirimAçıklama = mesaj;
                bildirim.BildirimTarih = DateTime.Now;
                db.tbl_Bildirimler.Add(bildirim);
            }
            catch { }
        }

        // --- DÜZELTİLEN YER: KAYDETME MANTIĞI ---
        private void simpleButton2_Click(object sender, EventArgs e) // KAYDET
        {
            try
            {
                if (!GirisleriKontrolEt()) return;

                decimal girilenTutar = Math.Abs(Convert.ToDecimal(txtTutar.EditValue));

                // GİDER ise EKSİ (-), GELİR ise ARTI (+) olarak kaydet
                decimal netTutar = (cmbIslemTuru.Text == "GİDER") ? (girilenTutar * -1) : girilenTutar;

                tbl_Recurring t = new tbl_Recurring();
                t.AccountName = lueHesap.Text;
                t.CategoryName = lueKategori.Text;
                t.RecurringAmont = netTutar; // Doğru işaretli tutarı kaydet
                t.Aciklama = txtAciklama.Text;
                t.Periot = cmbPeriyot.Text;
                t.IsActive = chkAktif.IsOn;

                t.BaslangicTarihi = dateBaslangic.DateTime;
                t.SonIslemTarihi = t.BaslangicTarihi;

                if (dateBitis.EditValue != null)
                    t.BitisTarihi = dateBitis.DateTime.Date;
                else
                    t.BitisTarihi = new DateTime(1900, 1, 1);

                db.tbl_Recurring.Add(t);
                db.SaveChanges();

                MessageBox.Show("Talimat kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                listele(); temizle();
            }
            catch (Exception ex) { MessageBox.Show("Kaydetme Hatası: " + ex.Message); }
        }

        // --- DÜZELTİLEN YER: GÜNCELLEME MANTIĞI ---
        private void simpleButton4_Click(object sender, EventArgs e) // GÜNCELLE
        {
            try
            {
                var idDegeri = gridView1.GetFocusedRowCellValue("ID");
                if (idDegeri == null) { MessageBox.Show("Seçim yapınız!", "Uyarı"); return; }

                if (!GirisleriKontrolEt()) return;

                var guncellenecek = db.tbl_Recurring.Find(Convert.ToInt32(idDegeri));

                if (guncellenecek != null)
                {
                    decimal girilenTutar = Math.Abs(Convert.ToDecimal(txtTutar.EditValue));

                    // GİDER ise EKSİ (-), GELİR ise ARTI (+) olarak güncelle
                    guncellenecek.RecurringAmont = (cmbIslemTuru.Text == "GİDER") ? (girilenTutar * -1) : girilenTutar;

                    guncellenecek.AccountName = lueHesap.Text;
                    guncellenecek.CategoryName = lueKategori.Text;
                    guncellenecek.Aciklama = txtAciklama.Text;
                    guncellenecek.Periot = cmbPeriyot.Text;
                    guncellenecek.IsActive = chkAktif.IsOn;

                    if (dateBaslangic.EditValue != null)
                        guncellenecek.BaslangicTarihi = dateBaslangic.DateTime;

                    if (dateBitis.EditValue != null)
                        guncellenecek.BitisTarihi = dateBitis.DateTime.Date;
                    else
                        guncellenecek.BitisTarihi = new DateTime(1900, 1, 1);

                    db.SaveChanges();
                    MessageBox.Show("Talimat güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    listele(); temizle();
                }
            }
            catch (Exception ex) { MessageBox.Show("Güncelleme Hatası: " + ex.Message); }
        }

        void listele()
        {
            var degerler = (from x in db.tbl_Recurring
                            where x.IsActive == true
                            orderby x.BaslangicTarihi descending
                            select new
                            {
                                ID = x.RecurringID,
                                Hesap = x.AccountName,
                                Kategori = x.CategoryName,
                                Tutar = x.RecurringAmont,
                                Aciklama = x.Aciklama,
                                Periyot = x.Periot,
                                Baslangic = x.BaslangicTarihi,
                                Bitis = x.BitisTarihi,
                                Durum = x.IsActive
                            }).ToList();
            gridControl1.DataSource = degerler;
            gridView1.Columns["ID"].Visible = false;

            gridView1.Columns["Tutar"].DisplayFormat.FormatType = FormatType.Numeric;
            gridView1.Columns["Tutar"].DisplayFormat.FormatString = "c2";

            gridView1.Columns["Baslangic"].DisplayFormat.FormatType = FormatType.DateTime;
            gridView1.Columns["Baslangic"].DisplayFormat.FormatString = "g";

            gridView1.BestFitColumns();
        }

        void GecmiseEkle(string hesapAdi, decimal tutar, string kategori, string aciklama, string turBasligi, DateTime islemTarihi)
        {
            db.tbl_HesapGecmisi.Add(new tbl_HesapGecmisi
            {
                HesapAdi = hesapAdi,
                HesapGecmisiTutar = tutar,
                HesapGecmisiAciklama = $"{turBasligi}: {kategori} ({aciklama})",
                HesapGecmisiTarih = islemTarihi
            });
        }

        private void gridView1_MouseDown(object sender, MouseEventArgs e)
        {
            GridHitInfo hitInfo = gridView1.CalcHitInfo(e.Location);
            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                cmbIslemTuru.Visible = true;
                int satirNo = hitInfo.RowHandle;
                try
                {
                    lueHesap.EditValue = gridView1.GetRowCellValue(satirNo, "Hesap");
                    lueKategori.EditValue = gridView1.GetRowCellValue(satirNo, "Kategori");
                    txtAciklama.Text = gridView1.GetRowCellValue(satirNo, "Aciklama").ToString();
                    cmbPeriyot.Text = gridView1.GetRowCellValue(satirNo, "Periyot").ToString();
                    chkAktif.IsOn = (bool)gridView1.GetRowCellValue(satirNo, "Durum");

                    if (gridView1.GetRowCellValue(satirNo, "Baslangic") != null)
                        dateBaslangic.EditValue = gridView1.GetRowCellValue(satirNo, "Baslangic");

                    object bitisVal = gridView1.GetRowCellValue(satirNo, "Bitis");

                    if (bitisVal != null && bitisVal is DateTime dt && dt.Year > 1900)
                        dateBitis.EditValue = bitisVal;
                    else
                        dateBitis.EditValue = null;

                    decimal t = Convert.ToDecimal(gridView1.GetRowCellValue(satirNo, "Tutar"));
                    txtTutar.EditValue = Math.Abs(t);

                    // Burası kritik: Negatifse GİDER, Pozitifse GELİR seçilsin
                    cmbIslemTuru.Text = t < 0 ? "GİDER" : "GELİR";
                }
                catch { }
            }
            else temizle();
        }

        void temizle()
        {
            txtTutar.EditValue = null;
            txtAciklama.Text = "";
            cmbPeriyot.SelectedIndex = 0;
            chkAktif.IsOn = true;
            lueHesap.EditValue = null;
            lueKategori.EditValue = null;

            dateBaslangic.EditValue = DateTime.Now;
            dateBitis.EditValue = null;
            dateBitis.Enabled = true;

            cmbIslemTuru.SelectedIndex = -1;
            cmbIslemTuru.Visible = false;
        }

        private void gridView2_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName == "Tutar")
            {
                decimal val = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, "Tutar"));
                e.Appearance.ForeColor = val >= 0 ? Color.LightGreen : Color.Tomato;
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
            }
        }

        private void simpleButton3_Click(object sender, EventArgs e) // SİL (PASİF YAP)
        {
            try
            {
                var idDegeri = gridView1.GetFocusedRowCellValue("ID");
                if (idDegeri == null) return;

                if (MessageBox.Show("Bu otomatik talimatı iptal etmek (pasife almak) istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var silinecek = db.tbl_Recurring.Find(Convert.ToInt32(idDegeri));

                    if (silinecek != null)
                    {
                        silinecek.IsActive = false;
                        silinecek.BitisTarihi = DateTime.Now.Date;
                        db.SaveChanges();
                        MessageBox.Show("Talimat pasife alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        listele(); temizle();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("İşlem Hatası: " + ex.Message); }
        }

        private void gridView2_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) { }
    }
}