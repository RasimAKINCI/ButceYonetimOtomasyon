using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D; // Gradient için
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using ButceYonetimOtomasyon.Entitiy;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class FrmAnaliz : Form
    {
        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // --- NEON RENK PALETİ ---
        Color cArkaPlan = Color.FromArgb(30, 30, 35);
        Color cGelir = Color.FromArgb(0, 255, 127);    // Neon Yeşil
        Color cGider = Color.FromArgb(255, 0, 60);     // Neon Kırmızı
        Color cTasarruf = Color.FromArgb(0, 191, 255); // Neon Mavi
        Color cOran = Color.FromArgb(255, 215, 0);     // Altın Sarısı

        public FrmAnaliz()
        {
            InitializeComponent();

            // Kartlara Gradient (Renk Geçişi) Efekti Ekle
            KartEfektiVer(pnlCard1, cGelir);
            KartEfektiVer(pnlCard2, cGider);
            KartEfektiVer(pnlCard3, cTasarruf);
            KartEfektiVer(pnlCard4, cOran);
        }

        private void FrmAnaliz_Load(object sender, EventArgs e)
        {
            this.BackColor = cArkaPlan;

            // Başlangıçta bu ayı getir (Günün sonuna kadar kapsasın)
            DateTime ayBasi = DateTime.Now.AddDays(-30);
            DateTime bugunSonu = DateTime.Today.AddDays(1).AddTicks(-1);

            VerileriAnalizEt(ayBasi, bugunSonu, "Son 30 Günlük");
        }

        // --- KARTLARI BOYAMA EFEKTİ ---
        void KartEfektiVer(Panel pnl, Color renk)
        {
            pnl.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    pnl.ClientRectangle,
                    Color.FromArgb(45, 45, 50),
                    Color.FromArgb(60, 60, 65),
                    45F))
                {
                    e.Graphics.FillRectangle(brush, pnl.ClientRectangle);
                }
                using (Pen pen = new Pen(renk, 4))
                {
                    e.Graphics.DrawLine(pen, 0, pnl.Height - 2, pnl.Width, pnl.Height - 2);
                }
            };
        }

        // --- ANA ANALİZ MOTORU ---
        void VerileriAnalizEt(DateTime baslangic, DateTime bitis, string baslik)
        {
            try
            {
                lblBaslik.Text = baslik.ToUpper() + " FİNANSAL RAPOR";

                // 1. Verileri Çek
                var veriler = db.tbl_HesapGecmisi
                    .Where(x => x.HesapGecmisiTarih >= baslangic && x.HesapGecmisiTarih <= bitis)
                    .ToList();

                // 2. Hesaplamalar
                decimal toplamGelir = veriler.Where(x => x.HesapGecmisiTutar > 0).Sum(x => (decimal)x.HesapGecmisiTutar);
                decimal toplamGider = veriler.Where(x => x.HesapGecmisiTutar < 0).Sum(x => Math.Abs((decimal)x.HesapGecmisiTutar));
                decimal netTasarruf = toplamGelir - toplamGider;
                decimal tasarrufOrani = toplamGelir > 0 ? (netTasarruf / toplamGelir) * 100 : 0;

                // 3. Etiketleri Güncelle
                lblGelir.Text = toplamGelir.ToString("C2");
                lblGider.Text = toplamGider.ToString("C2");
                lblTasarruf.Text = netTasarruf.ToString("C2");
                lblOran.Text = "%" + tasarrufOrani.ToString("N1");

                // Renklendirme
                lblTasarruf.ForeColor = netTasarruf >= 0 ? cTasarruf : cGider;
                lblOran.ForeColor = tasarrufOrani > 20 ? cGelir : (tasarrufOrani > 0 ? cOran : cGider);

                // 4. Grafiği Hazırla
                GrafigiDoldur(veriler);

                // 5. Yapay Zeka Yorumu (Ekrana Yazar)
                YapayZekaYorumuYap(toplamGelir, toplamGider, tasarrufOrani);

                // 6. BİLDİRİM TETİKLEME (Veritabanına Kaydeder)
                // Sadece "Bugün" veya "Güncel" analiz yapılıyorsa bildirim gönder
                if (baslik.Contains("Gün") || baslik.Contains("Bugün"))
                {
                    BildirimKaydet(tasarrufOrani, netTasarruf);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // --- VERİTABANINA BİLDİRİM KAYDETME (SENİN TABLONA GÖRE) ---
        void BildirimKaydet(decimal oran, decimal netDurum)
        {
            string baslik = "";
            string mesaj = "";
            bool kayitGerekli = false;

            // Duruma Göre Mesaj Belirle
            if (netDurum < 0)
            {
                baslik = "KRİTİK UYARI ⚠️";
                mesaj = "Harcamalar geliri aştı! Eksi bakiyedesin, dikkat et.";
                kayitGerekli = true;
            }
            else if (oran < 10)
            {
                baslik = "Düşük Tasarruf 📉";
                mesaj = $"Tasarruf oranın %{oran:N0}. Bu oran riskli seviyede.";
                kayitGerekli = true;
            }
            else if (oran > 30)
            {
                baslik = "Tebrikler 🚀";
                mesaj = $"Mükemmel yönetim! Gelirinin %{oran:N0}'ı cebinde kaldı.";
                kayitGerekli = true;
            }

            // Eğer kayda değer bir durum varsa veritabanına ekle
            if (kayitGerekli)
            {
                try
                {
                    // Aynı gün içinde aynı başlıklı bildirim varsa tekrar atma (Spam engelleme)
                    DateTime bugun = DateTime.Today;
                    var varMi = db.tbl_Bildirimler.Any(x => x.BildirimBaşlık == baslik && x.BildirimTarih >= bugun);

                    if (!varMi)
                    {
                        tbl_Bildirimler yeni = new tbl_Bildirimler();
                        yeni.BildirimBaşlık = baslik;      // Senin Tablo Sütunun
                        yeni.BildirimAçıklama = mesaj;    // Senin Tablo Sütunun
                        yeni.BildirimTarih = DateTime.Now; // Senin Tablo Sütunun

                        db.tbl_Bildirimler.Add(yeni);
                        db.SaveChanges();
                    }
                }
                catch
                {
                    // Hata olursa kullanıcıya yansıtma, sessizce geç
                }
            }
        }

        void GrafigiDoldur(System.Collections.Generic.List<tbl_HesapGecmisi> veriler)
        {
            chartAnaliz.Series.Clear();

            var grafikVeri = veriler
                .GroupBy(x => x.HesapGecmisiTarih.Date)
                .Select(g => new
                {
                    Tarih = g.Key,
                    Gelir = g.Where(x => x.HesapGecmisiTutar > 0).Sum(x => (decimal)x.HesapGecmisiTutar),
                    Gider = g.Where(x => x.HesapGecmisiTutar < 0).Sum(x => Math.Abs((decimal)x.HesapGecmisiTutar))
                })
                .OrderBy(x => x.Tarih)
                .ToList();

            Series sGelir = new Series("Gelir", ViewType.Bar);
            Series sGider = new Series("Gider", ViewType.Bar);

            foreach (var item in grafikVeri)
            {
                sGelir.Points.Add(new SeriesPoint(item.Tarih, item.Gelir));
                sGider.Points.Add(new SeriesPoint(item.Tarih, item.Gider));
            }

            sGelir.View.Color = cGelir;
            sGider.View.Color = cGider;

            chartAnaliz.Series.Add(sGelir);
            chartAnaliz.Series.Add(sGider);

            // Grafik Görünüm Ayarları
            if (chartAnaliz.Diagram is XYDiagram diagram)
            {
                diagram.DefaultPane.BackColor = Color.Transparent;
                diagram.DefaultPane.BorderVisible = false;

                diagram.AxisX.Label.TextColor = Color.LightGray;
                diagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
                diagram.AxisX.GridLines.Visible = false;

                diagram.AxisY.Label.TextColor = Color.LightGray;
                diagram.AxisY.GridLines.Color = Color.FromArgb(50, 100, 100, 100);
                diagram.AxisY.Label.TextPattern = "{V:C0}";
            }

            chartAnaliz.Legend.TextColor = Color.White;
            chartAnaliz.Legend.BackColor = Color.Transparent;
            chartAnaliz.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chartAnaliz.BackColor = Color.Transparent;
        }

        void YapayZekaYorumuYap(decimal gelir, decimal gider, decimal oran)
        {
            string yorum = "";

            if (gelir == 0)
                yorum = "Henüz veri girişi yok. Para girişi bekliyoruz.";
            else if (gider > gelir)
                yorum = "⚠️ DİKKAT: Harcamalar geliri aştı! Acil önlem almalısın.";
            else if (oran < 10)
                yorum = "Dengeyi kurdun ama tasarruf payın düşük. Biraz daha kısabilirsin.";
            else if (oran < 30)
                yorum = "Gayet iyi gidiyorsun! Bütçen sağlıklı.";
            else
                yorum = "👑 MÜKEMMEL! Tam bir finans dehasısın. Yatırım yapmalısın.";

            lblYorum.Text = "🤖 ASİSTAN YORUMU: " + yorum;
        }

        // Butonlar (Tarih Aralığını Gün Sonuna Kadar Kapsayacak Şekilde)
        private void btnBugun_Click(object sender, EventArgs e) => VerileriAnalizEt(DateTime.Today, DateTime.Today.AddDays(1).AddTicks(-1), "Bugünkü");
        private void btnHafta_Click(object sender, EventArgs e) => VerileriAnalizEt(DateTime.Now.AddDays(-7), DateTime.Now.Date.AddDays(1).AddTicks(-1), "Bu Haftaki");
        private void btnAy_Click(object sender, EventArgs e) => VerileriAnalizEt(DateTime.Now.AddDays(-30), DateTime.Now.Date.AddDays(1).AddTicks(-1), "Aylık");
        private void btnYil_Click(object sender, EventArgs e) => VerileriAnalizEt(DateTime.Now.AddDays(-365), DateTime.Now.Date.AddDays(1).AddTicks(-1), "Yıllık");
    }
}