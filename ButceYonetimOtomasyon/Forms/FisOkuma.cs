using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ButceYonetimOtomasyon.Entitiy;
using Tesseract;
using System.Text.RegularExpressions;
using System.IO;
using DevExpress.XtraEditors.Controls;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class FisOkuma : DevExpress.XtraEditors.XtraForm
    {
        public FisOkuma()
        {
            InitializeComponent();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();
        string secilenDosyaYolu = "";

        private void FisOkuma_Load(object sender, EventArgs e)
        {
            VerileriYukle();
            dtTarih.DateTime = DateTime.Now;
        }

        void VerileriYukle()
        {
            try
            {
                var kategoriler = db.tbl_Categories.Select(x => new { Ad = x.CategoryName, ID = x.CategoryID }).ToList();
                lueKategori.Properties.DataSource = kategoriler;
                lueKategori.Properties.DisplayMember = "Ad";
                lueKategori.Properties.ValueMember = "ID";
                lueKategori.Properties.Columns.Clear();
                lueKategori.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Kategori Adı"));
                lueKategori.Properties.NullText = "Kategori Seçiniz...";

                var hesaplar = db.tbl_Accounts.Select(x => new { Ad = x.AccountName, ID = x.AccountID }).ToList();
                lueHesap.Properties.DataSource = hesaplar;
                lueHesap.Properties.DisplayMember = "Ad";
                lueHesap.Properties.ValueMember = "ID";
                lueHesap.Properties.Columns.Clear();
                lueHesap.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Hesap Adı"));
                lueHesap.Properties.NullText = "Hesap Seçiniz...";
            }
            catch { }
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                secilenDosyaYolu = openFileDialog1.FileName;

                try
                {
                    // 1. Resmi GÜVENLİ Şekilde Yükle (MemoryStream Yöntemi)
                    // Dosyayı byte olarak oku -> RAM'e al -> Resme çevir.
                    // Bu yöntem dosyayı kilitlemez ve stream hatası vermez.
                    byte[] resimByte = File.ReadAllBytes(secilenDosyaYolu);
                    MemoryStream ms = new MemoryStream(resimByte);
                    pictureEdit1.Image = Image.FromStream(ms);

                    // Not: 'ms' nesnesini burada kapatmıyoruz (using kullanmıyoruz), 
                    // çünkü PictureEdit resmi göstermek için ona ihtiyaç duyuyor.
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Resim yüklenirken bir sorun oluştu (Dosya bozuk veya çok büyük olabilir).\n" + ex.Message);
                    return;
                }

                btnResimSec.Text = "Fiş Analiz Ediliyor...";
                btnResimSec.Enabled = false;
                Application.DoEvents(); // Arayüzün donmasını engelle

                try
                {
                    // OCR İşlemini Başlat
                    FisiOkuVeDoldur(secilenDosyaYolu);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Okuma Hatası: " + ex.Message);
                }
                finally
                {
                    btnResimSec.Text = "GÖRSEL SEÇ VE OKU";
                    btnResimSec.Enabled = true;
                }
            }
        }

        void FisiOkuVeDoldur(string imagePath)
        {
            string tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

            // 1. ADIM: Bellek Dostu Görüntü İşleme
            using (var islenmisPix = AkilliResimIsleme(imagePath))
            {
                // 2. ADIM: Motoru Başlat
                using (var engine = new TesseractEngine(tessDataPath, "tur", EngineMode.Default))
                {
                    // Sadece Rakam ve Harfleri Oku (Gürültü Engelleme)
                    engine.SetVariable("tessedit_char_whitelist", "0123456789.,:TOPLAMGENKRDİ/abcdefghıijklmnopqrstuvwxyzABCDEFGHIİJKLMNOPQRSTUVWXYZ- ");

                    using (var page = engine.Process(islenmisPix, PageSegMode.Auto))
                    {
                        string okunanMetin = page.GetText();
                        float guven = page.GetMeanConfidence();

                        txtAciklama.Text = okunanMetin;

                        TarihBul(okunanMetin);
                        TutarBul(okunanMetin);

                        MessageBox.Show($"Analiz Tamamlandı.\nGüven Skoru: %{guven * 100:F0}", "Bilgi");
                    }
                }
            }
        }

        // --- RAM DOSTU AKILLI GÖRÜNTÜ İŞLEME ---
        private Pix AkilliResimIsleme(string path)
        {
            using (var original = new Bitmap(path))
            {
                // Eğer resim çok büyükse (4000px üstü), RAM şişmesin diye küçült
                int maxBoyut = 2000;
                int w = original.Width;
                int h = original.Height;

                if (w > maxBoyut || h > maxBoyut)
                {
                    float oran = (float)maxBoyut / Math.Max(w, h);
                    w = (int)(w * oran);
                    h = (int)(h * oran);
                }
                // Resim çok küçükse (500px altı) büyüt (Upscale)
                else if (w < 1000)
                {
                    w *= 2;
                    h *= 2;
                }

                using (var resized = new Bitmap(w, h))
                using (var g = Graphics.FromImage(resized))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(original, 0, 0, w, h);

                    // Gri Tonlamaya Çevirip Kaydet
                    using (var stream = new MemoryStream())
                    {
                        // Sadece formatı değiştirip Tesseract'a veriyoruz,
                        // Tesseract kendi içinde binary thresholding yapar.
                        resized.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                        return Pix.LoadFromMemory(stream.ToArray());
                    }
                }
            }
        }

        void TarihBul(string metin)
        {
            string tarihPattern = @"\b(\d{1,2})[./-](\d{1,2})[./-](\d{4})\b";
            Match tarihMatch = Regex.Match(metin, tarihPattern);
            if (tarihMatch.Success)
            {
                if (DateTime.TryParse(tarihMatch.Value, new System.Globalization.CultureInfo("tr-TR"), System.Globalization.DateTimeStyles.None, out DateTime bulunanTarih))
                {
                    dtTarih.DateTime = bulunanTarih;
                }
            }
        }

        void TutarBul(string metin)
        {
            decimal enBuyuk = 0;
            string[] satirlar = metin.Split('\n');

            foreach (var satir in satirlar)
            {
                string temiz = satir.ToUpper().Replace(" ", "");
                if (temiz.Contains("TOPLAM") || temiz.Contains("TOP") || temiz.Contains("GENEL") || temiz.Contains("TUTAR"))
                {
                    enBuyuk = Math.Max(enBuyuk, SatirdanSayiAl(satir));
                }
            }

            if (enBuyuk == 0)
            {
                foreach (var satir in satirlar)
                {
                    if (Regex.IsMatch(satir, @"\d{2}[./-]\d{2}[./-]\d{4}")) continue;
                    decimal sayi = SatirdanSayiAl(satir);
                    if (sayi > enBuyuk && sayi < 50000) enBuyuk = sayi;
                }
            }

            if (enBuyuk > 0) txtTutar.Text = enBuyuk.ToString("N2");
        }

        decimal SatirdanSayiAl(string satir)
        {
            MatchCollection matches = Regex.Matches(satir, @"\d+[.,]\d{2}");
            decimal max = 0;
            foreach (Match m in matches)
            {
                string val = m.Value.Replace(" ", "").Replace(",", ".");
                if (val.Count(c => c == '.') > 1)
                {
                    int last = val.LastIndexOf('.');
                    val = val.Substring(0, last).Replace(".", "") + val.Substring(last);
                }
                if (decimal.TryParse(val, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal d))
                {
                    if (d > max) max = d;
                }
            }
            return max;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTutar.Text)) { MessageBox.Show("Lütfen tutar giriniz."); return; }
                if (lueKategori.EditValue == null) { MessageBox.Show("Lütfen kategori seçiniz."); return; }
                if (lueHesap.EditValue == null) { MessageBox.Show("Lütfen hesap seçiniz."); return; }

                decimal tutar = Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Trim());
                string kategoriAdi = lueKategori.Text;
                string hesapAdi = lueHesap.Text;

                var hesap = db.tbl_Accounts.FirstOrDefault(x => x.AccountName == hesapAdi);
                if (hesap != null)
                {
                    hesap.AccountBalance -= tutar;
                    tbl_HesapGecmisi hg = new tbl_HesapGecmisi
                    {
                        HesapAdi = hesapAdi,
                        HesapGecmisiTutar = tutar * -1,
                        HesapGecmisiAciklama = kategoriAdi + " (Fiş Okuma)",
                        HesapGecmisiTarih = dtTarih.DateTime
                    };
                    db.tbl_HesapGecmisi.Add(hg);
                    db.SaveChanges();
                    MessageBox.Show("Kayıt Başarılı!", "Bilgi");

                    pictureEdit1.Image = null;
                    txtTutar.Text = "";
                    txtAciklama.Text = "";
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }
    }
}