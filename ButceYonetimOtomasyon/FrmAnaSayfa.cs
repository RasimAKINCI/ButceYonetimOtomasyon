using ButceYonetimOtomasyon.Entitiy;
using ButceYonetimOtomasyon.Forms;
using DevExpress.XtraBars;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ButceYonetimOtomasyon
{
    public partial class FrmAnaSayfa : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        // Zamanlayıcıyı kod ile oluşturuyoruz (Toolbox'a gerek yok)
        Timer bildirimTimer = new Timer();

        // Yanıp sönme durumu takibi
        bool isBlinking = false;

        // Orijinal ikonu saklamak için
        Image orijinalIkon;

        public FrmAnaSayfa()
        {
            InitializeComponent();

            // Timer Ayarları (Kod ile başlatıyoruz)
            bildirimTimer.Interval = 1000; // Her 1 saniyede bir çalış
            bildirimTimer.Tick += BildirimTimer_Tick; // Olayı bağla
            bildirimTimer.Start(); // Başlat
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Orijinal ikonu hafızaya al (Buton adı: Bildirimler)
                if (Bildirimler.ImageOptions.Image != null)
                    orijinalIkon = Bildirimler.ImageOptions.Image;
                else if (Bildirimler.ImageOptions.LargeImage != null)
                    orijinalIkon = Bildirimler.ImageOptions.LargeImage;

                // 2. Diğer kontroller
                KontrolVeOde();
                OtomatikRaporlariKontrolEt();
            }
            catch { }
        }

        // --- BİLDİRİM YANIP SÖNME MANTIĞI ---
        // Hata veren 'timer1_Tick' yerine bunu kullanıyoruz.
        private void BildirimTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                // Veritabanını kontrol et: Bugün tarihli bildirim var mı?
                DateTime bugunBaslangic = DateTime.Today;
                var yeniBildirimVarMi = db.tbl_Bildirimler.Any(x => x.BildirimTarih >= bugunBaslangic);

                if (yeniBildirimVarMi)
                {
                    // Yanıp Sönme Efekti
                    if (isBlinking)
                    {
                        // İkonu Gizle
                        Bildirimler.ImageOptions.Image = null;
                        Bildirimler.ImageOptions.LargeImage = null;
                    }
                    else
                    {
                        // Orijinal İkonu Göster
                        Bildirimler.ImageOptions.Image = orijinalIkon;
                        Bildirimler.ImageOptions.LargeImage = orijinalIkon;
                    }
                    isBlinking = !isBlinking;
                }
                else
                {
                    // Bildirim yoksa orijinal halinde dursun
                    if (Bildirimler.ImageOptions.LargeImage == null && orijinalIkon != null)
                    {
                        Bildirimler.ImageOptions.Image = orijinalIkon;
                        Bildirimler.ImageOptions.LargeImage = orijinalIkon;
                    }
                }
            }
            catch { }
        }

        // --- DİĞER FONKSİYONLARIN AYNEN BURADA ---

        void OtomatikRaporlariKontrolEt()
        {
            try
            {
                DateTime bugun = DateTime.Today;
                bool gunlukVarMi = db.tbl_Bildirimler.Any(x => x.BildirimBaşlık.Contains("GÜNLÜK RAPOR") && x.BildirimTarih >= bugun);
                if (!gunlukVarMi) RaporHesaplaVeKaydet(bugun, bugun.AddDays(1).AddTicks(-1), "GÜNLÜK RAPOR");

                if (bugun.DayOfWeek == DayOfWeek.Monday)
                {
                    bool haftalikVarMi = db.tbl_Bildirimler.Any(x => x.BildirimBaşlık.Contains("HAFTALIK ÖZET") && x.BildirimTarih >= bugun);
                    if (!haftalikVarMi) RaporHesaplaVeKaydet(bugun.AddDays(-7), bugun.AddDays(1).AddTicks(-1), "HAFTALIK ÖZET");
                }

                if (bugun.Day == 1)
                {
                    bool aylikVarMi = db.tbl_Bildirimler.Any(x => x.BildirimBaşlık.Contains("AYLIK BİLANÇO") && x.BildirimTarih >= bugun);
                    if (!aylikVarMi)
                    {
                        DateTime gecenAyBasi = bugun.AddMonths(-1);
                        RaporHesaplaVeKaydet(gecenAyBasi, bugun.AddTicks(-1), "AYLIK BİLANÇO");
                    }
                }
            }
            catch { }
        }

        void RaporHesaplaVeKaydet(DateTime baslangic, DateTime bitis, string anaBaslik)
        {
            var veriler = db.tbl_HesapGecmisi.Where(x => x.HesapGecmisiTarih >= baslangic && x.HesapGecmisiTarih <= bitis).ToList();
            if (veriler.Count == 0) return;

            decimal gelir = veriler.Where(x => x.HesapGecmisiTutar > 0).Sum(x => (decimal)x.HesapGecmisiTutar);
            decimal gider = Math.Abs(veriler.Where(x => x.HesapGecmisiTutar < 0).Sum(x => (decimal)x.HesapGecmisiTutar));
            decimal tasarruf = gelir - gider;
            decimal oran = gelir > 0 ? (tasarruf / gelir) * 100 : 0;

            string mesaj = "";
            string ikon = "";

            if (tasarruf < 0) { ikon = "⚠️"; mesaj = $"Harcamalar aştı! Gider: {gider:C2}, Açık: {Math.Abs(tasarruf):C2}"; }
            else if (oran < 20) { ikon = "📉"; mesaj = $"Tasarruf düşük (%{oran:N0}). Kasa: {tasarruf:C2}"; }
            else { ikon = "🚀"; mesaj = $"Tebrikler! Oran %{oran:N0}. Biriken: {tasarruf:C2}"; }

            tbl_Bildirimler yeni = new tbl_Bildirimler
            {
                BildirimBaşlık = $"{anaBaslik} {ikon}",
                BildirimAçıklama = mesaj,
                BildirimTarih = DateTime.Now
            };
            db.tbl_Bildirimler.Add(yeni);
            db.SaveChanges();
        }

        void KontrolVeOde()
        {
            try
            {
                var aktifTalimatlar = db.tbl_Recurring.Where(x => x.IsActive == true).ToList();
                int islemSayisi = 0;

                foreach (var talimat in aktifTalimatlar)
                {
                    DateTime sonIslem = talimat.SonIslemTarihi;
                    DateTime vadesiGelenTarih = DateTime.Now;

                    if (talimat.Periot == "Günlük") vadesiGelenTarih = sonIslem.AddDays(1);
                    else if (talimat.Periot == "Haftalık") vadesiGelenTarih = sonIslem.AddDays(7);
                    else if (talimat.Periot == "Aylık") vadesiGelenTarih = sonIslem.AddMonths(1);
                    else if (talimat.Periot == "Yıllık") vadesiGelenTarih = sonIslem.AddYears(1);
                    else continue;

                    if (DateTime.Now.Date >= vadesiGelenTarih.Date)
                    {
                        var hesap = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == talimat.AccountName);
                        if (hesap != null)
                        {
                            decimal tutar = talimat.RecurringAmont;
                            if (hesap.AccountBalance >= tutar)
                            {
                                hesap.AccountBalance -= tutar;
                                tbl_HesapGecmisi yeniGecmis = new tbl_HesapGecmisi
                                {
                                    HesapAdi = talimat.AccountName,
                                    HesapGecmisiTutar = tutar * -1,
                                    HesapGecmisiAciklama = $"{talimat.CategoryName} | {talimat.Aciklama} (Otomatik)",
                                    HesapGecmisiTarih = vadesiGelenTarih
                                };
                                db.tbl_HesapGecmisi.Add(yeniGecmis);

                                tbl_Bildirimler basarili = new tbl_Bildirimler
                                {
                                    BildirimBaşlık = "✅ Ödeme Tahsil Edildi",
                                    BildirimAçıklama = $"{talimat.Aciklama} için {tutar:C2} ödendi.",
                                    BildirimTarih = DateTime.Now
                                };
                                db.tbl_Bildirimler.Add(basarili);

                                talimat.SonIslemTarihi = vadesiGelenTarih;
                                islemSayisi++;
                            }
                            else
                            {
                                tbl_Bildirimler hata = new tbl_Bildirimler
                                {
                                    BildirimBaşlık = "⚠️ Yetersiz Bakiye",
                                    BildirimAçıklama = $"{talimat.Aciklama} ödenemedi. Bakiye yetersiz.",
                                    BildirimTarih = DateTime.Now
                                };
                                db.tbl_Bildirimler.Add(hata);
                                islemSayisi++;
                            }
                        }
                    }
                }
                if (islemSayisi > 0) db.SaveChanges();
            }
            catch { }
        }

        // --- MENÜ BUTONLARI ---
        void FormAc(Type formType)
        {
            foreach (Form child in this.MdiChildren) child.Close();
            Form frm = (Form)Activator.CreateInstance(formType);
            frm.MdiParent = this;
            frm.Show();
        }

        private void Bildirimler_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(Bildirimler));
        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(UstBilgiKartları));
        private void esaplarım_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(HesapEkleForm));
        private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(KategoriEkleFrm));
        private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(HesaplarArasıTransfer));
        private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(HarcamaEkleFrm));
        private void barButtonItem14_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(KategoriEkleFrm));
        private void barButtonItem11_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(GelirEkle));
        private void barButtonItem16_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(HesapGecmisi));
        private void barButtonItem17_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(OtomatıkIslemler));
        private void barButtonItem12_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(FisOkuma));

        private void barButtonItem21_ItemClick(object sender, ItemClickEventArgs e)
        {
            
        }

        private void barButtonItem22_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(HedeflerForm1));
        private void barButtonItem23_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(FrmAnaliz));
        private void barButtonItem24_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(FrmLimitler));
        private void barButtonItem25_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(FrmRaporlar));
        private void barButtonItem26_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(FrmDoviz));
        private void ak_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(FrmTakvim));
        private void ribbon_Click(object sender, EventArgs e) { }
        private void barButtonItem31_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(FinansBot));
        private void barButtonItem32_ItemClick(object sender, ItemClickEventArgs e) => FormAc(typeof(AnalizForm));

        private void barButtonItem33_ItemClick(object sender, ItemClickEventArgs e)
        {
            
        }

        private async void button1_Click(object sender, EventArgs e)
        {
        }
        
        
    }
}