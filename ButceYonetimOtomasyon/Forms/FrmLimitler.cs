using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ButceYonetimOtomasyon.Entitiy;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class FrmLimitler : Form
    {
        public FrmLimitler()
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

        // Tasarım Renkleri
        Color cKartArkaPlan = Color.FromArgb(45, 45, 50);

        // Filtreleme Değişkeni
        string aktifFiltre = "TÜMÜ";

        private void FrmLimitler_Load(object sender, EventArgs e)
        {
            // Form Rengi
            this.BackColor = Color.FromArgb(30, 30, 35);

            // ComboBox Ayarı
            cmbEklemePeriyot.Properties.NullText = "Süre Seçiniz...";
            cmbEklemePeriyot.EditValue = null;

            // Başlangıç Buton Stilleri (TÜMÜ aktif)
            ButonStiliniGuncelle(btnFiltreTumu, true);
            ButonStiliniGuncelle(btnFiltreAylik, false);
            ButonStiliniGuncelle(btnFiltreHaftalik, false);

            KategorileriYukle();
            LimitKartlariniOlustur();
        }

        // --- BUTON RENKLENDİRME MANTIĞI ---
        private void FiltreButon_Click(object sender, EventArgs e)
        {
            SimpleButton secilenBtn = (SimpleButton)sender;
            aktifFiltre = secilenBtn.Text;

            ButonStiliniGuncelle(btnFiltreTumu, btnFiltreTumu == secilenBtn);
            ButonStiliniGuncelle(btnFiltreAylik, btnFiltreAylik == secilenBtn);
            ButonStiliniGuncelle(btnFiltreHaftalik, btnFiltreHaftalik == secilenBtn);

            LimitKartlariniOlustur();
        }

        void ButonStiliniGuncelle(SimpleButton btn, bool aktifMi)
        {
            btn.AllowFocus = false;
            btn.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;

            if (aktifMi)
            {
                // AKTİF DURUM (Neon Mavi)
                btn.Appearance.BackColor = Color.FromArgb(40, 40, 50);
                btn.Appearance.ForeColor = Color.FromArgb(0, 150, 255);
                btn.Appearance.BorderColor = Color.FromArgb(0, 150, 255);
                btn.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
            else
            {
                // PASİF DURUM (Gri)
                btn.Appearance.BackColor = Color.FromArgb(45, 45, 50);
                btn.Appearance.ForeColor = Color.Gray;
                btn.Appearance.BorderColor = Color.Transparent;
                btn.Appearance.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            }
        }

        // --- YENİ: VERİTABANINDAN KARTLARI ÇEKME ---
        public void LimitKartlariniOlustur()
        {
            flowPanel.Controls.Clear();

            // 1. Kategorileri ve Limitleri SQL'den Çek
            var kategoriler = db.tbl_Categories.ToList();
            var limitlerListesi = db.tbl_Limits.ToList(); // tbl_Limits tablosundan çekiyor

            foreach (var limitItem in limitlerListesi)
            {
                // FİLTRELEME: Eğer filtre seçiliyse ve uymuyorsa geç
                if (aktifFiltre != "TÜMÜ" && limitItem.Period != aktifFiltre) continue;

                var kat = kategoriler.FirstOrDefault(x => x.CategoryID == limitItem.CategoryID);
                if (kat == null) continue; // Kategori silinmişse gösterme

                // 2. Tarih Hesabı (Aylık/Haftalık)
                DateTime baslangicTarihi;
                if (limitItem.Period == "HAFTALIK")
                {
                    int bugun = (int)DateTime.Now.DayOfWeek;
                    if (bugun == 0) bugun = 7;
                    baslangicTarihi = DateTime.Now.Date.AddDays(-(bugun - 1));
                }
                else
                {
                    baslangicTarihi = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                }

                // 3. Harcamaları Hesapla
                var harcamalar = db.tbl_HesapGecmisi
                    .Where(x => x.HesapGecmisiTarih >= baslangicTarihi && x.HesapGecmisiTutar < 0)
                    .ToList();

                decimal harcanan = harcamalar
                    .Where(x => x.HesapGecmisiAciklama.Contains(kat.CategoryName))
                    .Sum(x => Math.Abs((decimal)x.HesapGecmisiTutar));

                decimal limitTutar = (decimal)limitItem.LimitAmount;

                // --- KART TASARIMI ---
                PanelControl pnl = new PanelControl();
                pnl.Size = new Size(320, 190);
                pnl.Appearance.BackColor = cKartArkaPlan;
                pnl.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                pnl.Margin = new Padding(15);
                pnl.Cursor = Cursors.Hand;
                pnl.Click += (s, e) => KartSec(limitItem);

                int yuzde = limitTutar > 0 ? (int)((harcanan / limitTutar) * 100) : 0;
                Color durumRengi = RenkGetir(yuzde);

                // Sol Şerit
                Panel pnlSerit = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = durumRengi };
                pnl.Controls.Add(pnlSerit);

                // Başlık
                Label lblBaslik = new Label { Text = kat.CategoryName.ToUpper(), Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Location = new Point(15, 15), AutoSize = true };
                pnl.Controls.Add(lblBaslik);

                // Periyot Etiketi
                Label lblPeriyot = new Label { Text = limitItem.Period, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = limitItem.Period == "AYLIK" ? Color.Orange : Color.Cyan, Location = new Point(240, 20), AutoSize = true };
                pnl.Controls.Add(lblPeriyot);

                // Durum
                Label lblDurum = new Label { Text = $"{harcanan:C2} / {limitTutar:C2}", Font = new Font("Segoe UI", 11), ForeColor = Color.LightGray, Location = new Point(15, 50), AutoSize = true };
                pnl.Controls.Add(lblDurum);

                // Progress Bar
                ProgressBarControl prog = new ProgressBarControl { Location = new Point(15, 80), Size = new Size(280, 20), Position = yuzde > 100 ? 100 : yuzde };
                prog.Properties.StartColor = durumRengi; prog.Properties.EndColor = durumRengi;
                prog.Properties.Appearance.ForeColor = Color.Black;
                prog.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
                prog.Properties.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
                pnl.Controls.Add(prog);

                // Alt Mesaj
                string mesaj = $"Kullanım: %{yuzde}";
                if (yuzde >= 100)
                {
                    mesaj = $"🚨 AŞILDI! ({harcanan - limitTutar:C2})";
                    pnl.Appearance.BorderColor = Color.Red;
                    pnl.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
                }
                Label lblMesaj = new Label { Text = mesaj, Font = new Font("Segoe UI", 9, FontStyle.Italic), ForeColor = durumRengi, Location = new Point(15, 115), AutoSize = true };
                pnl.Controls.Add(lblMesaj);

                flowPanel.Controls.Add(pnl);

                BildirimTetikleyici(kat.CategoryName, limitTutar, harcanan, yuzde, limitItem.Period);
            }
        }

        // --- YARDIMCI METOTLAR ---
        Color RenkGetir(int yuzde)
        {
            if (yuzde >= 100) return Color.FromArgb(255, 30, 30);
            if (yuzde >= 80) return Color.FromArgb(255, 100, 0);
            if (yuzde >= 50) return Color.FromArgb(0, 200, 255);
            return Color.FromArgb(0, 255, 120);
        }

        void KategorileriYukle()
        {
            try
            {
                var kategoriler = db.tbl_Categories.Select(x => new { ID = x.CategoryID, Ad = x.CategoryName }).ToList();
                lueKategori.Properties.DataSource = kategoriler;
                lueKategori.Properties.DisplayMember = "Ad";
                lueKategori.Properties.ValueMember = "ID";
                lueKategori.Properties.NullText = "Seçiniz...";
                lueKategori.Properties.PopulateColumns();
                if (lueKategori.Properties.Columns["ID"] != null) lueKategori.Properties.Columns["ID"].Visible = false;
            }
            catch { }
        }

        void BildirimTetikleyici(string kategoriAdi, decimal limit, decimal harcanan, int yuzde, string periyot)
        {
            int[] kritikSeviyeler = { 50, 70, 80, 90, 100 };
            foreach (int seviye in kritikSeviyeler)
            {
                if (yuzde >= seviye)
                {
                    string baslik = $"⚠️ {periyot} Limit Uyarısı: {kategoriAdi} %{seviye}";
                    string icerik = $"{kategoriAdi} kategorisinde {periyot.ToLower()} limitin %{seviye} seviyesine ulaştınız. ({harcanan:C2})";
                    BildirimKontrolVeGonder(baslik, icerik, seviyeKontrolu: true);
                }
            }

            if (harcanan > limit)
            {
                string asimBaslik = $"🚨 {periyot} LİMİT AŞIMI: {kategoriAdi} ({harcanan:C2})";
                string asimIcerik = $"DİKKAT! {kategoriAdi} {periyot.ToLower()} limitini {harcanan - limit:C2} aştınız!";
                BildirimKontrolVeGonder(asimBaslik, asimIcerik, seviyeKontrolu: false);
            }
        }

        void BildirimKontrolVeGonder(string baslik, string icerik, bool seviyeKontrolu)
        {
            try
            {
                DateTime buZaman = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                bool bildirimVarMi = db.tbl_Bildirimler.Any(x => x.BildirimBaşlık == baslik && x.BildirimTarih >= buZaman);

                if (!bildirimVarMi)
                {
                    db.tbl_Bildirimler.Add(new tbl_Bildirimler
                    {
                        BildirimBaşlık = baslik,
                        BildirimAçıklama = icerik,
                        BildirimTarih = DateTime.Now
                    });
                    db.SaveChanges();
                }
            }
            catch { }
        }

        // Karta Tıklanınca Bilgileri Sola Taşı
        void KartSec(tbl_Limits item)
        {
            lueKategori.EditValue = item.CategoryID;
            txtLimit.EditValue = item.LimitAmount;
            cmbEklemePeriyot.Text = item.Period;
            txtLimit.Focus();
        }

        // --- KAYDETME İŞLEMİ (SQL) ---
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (lueKategori.EditValue == null) { MessageBox.Show("Lütfen kategori seçiniz.", "Uyarı"); return; }
                if (cmbEklemePeriyot.EditValue == null) { MessageBox.Show("Lütfen limit süresi (Aylık/Haftalık) seçiniz.", "Uyarı"); return; }
                if (txtLimit.EditValue == null) { MessageBox.Show("Lütfen tutar giriniz.", "Uyarı"); return; }

                int katID = Convert.ToInt32(lueKategori.EditValue);
                decimal limit = Convert.ToDecimal(txtLimit.EditValue);
                string periyot = cmbEklemePeriyot.Text;

                // Veritabanında var mı kontrol et
                var mevcut = db.tbl_Limits.FirstOrDefault(x => x.CategoryID == katID && x.Period == periyot);

                if (mevcut != null)
                {
                    // Varsa Güncelle
                    mevcut.LimitAmount = limit;
                }
                else
                {
                    // Yoksa Yeni Ekle
                    tbl_Limits yeni = new tbl_Limits();
                    yeni.CategoryID = katID;
                    yeni.LimitAmount = limit;
                    yeni.Period = periyot;
                    db.tbl_Limits.Add(yeni);
                }

                db.SaveChanges();
                MessageBox.Show($"{periyot} limit başarıyla kaydedildi.", "Başarılı");

                Temizle();
                LimitKartlariniOlustur();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // --- SİLME İŞLEMİ (SQL) ---
        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (lueKategori.EditValue == null || cmbEklemePeriyot.EditValue == null)
                {
                    MessageBox.Show("Silinecek limiti seçmek için önce kartına tıklayın veya seçim yapın.", "Uyarı");
                    return;
                }

                int katID = Convert.ToInt32(lueKategori.EditValue);
                string periyot = cmbEklemePeriyot.Text;

                var silinecek = db.tbl_Limits.FirstOrDefault(x => x.CategoryID == katID && x.Period == periyot);

                if (silinecek != null)
                {
                    if (MessageBox.Show($"Bu {periyot} limitini silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        db.tbl_Limits.Remove(silinecek);
                        db.SaveChanges();

                        MessageBox.Show("Limit veritabanından silindi.", "Bilgi");
                        Temizle();
                        LimitKartlariniOlustur();
                    }
                }
                else
                {
                    MessageBox.Show("Seçilen kriterde bir limit bulunamadı.", "Uyarı");
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        void Temizle()
        {
            lueKategori.EditValue = null;
            txtLimit.EditValue = null;
            cmbEklemePeriyot.EditValue = null;
        }
    }
}