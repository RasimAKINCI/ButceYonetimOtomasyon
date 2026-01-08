using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Xml;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class FrmDoviz : Form
    {
        public FrmDoviz()
        {
            InitializeComponent();
        }

        // Koyu Ana Tema Rengi
        Color cArkaPlan = Color.FromArgb(20, 20, 25);
        Color cMakasNormal = Color.Gray;
        Color cMakasYuksek = Color.Gold;

        // Kurları hafızada tutalım
        decimal dolarAlis = 0, dolarSatis = 0;
        decimal euroAlis = 0, euroSatis = 0;
        decimal sterlinAlis = 0, sterlinSatis = 0;

        private void FrmDoviz_Load(object sender, EventArgs e)
        {
            this.BackColor = cArkaPlan;
            lblTarih.Text = "Son Veri: " + DateTime.Now.ToString("HH:mm:ss");

            Application.DoEvents();
            KurlariCek();

            // Kayan Yazı Timer'ını Başlat
            timerTicker.Interval = 30; // Hız ayarı
            timerTicker.Start();
        }

        void KurlariCek()
        {
            try
            {
                string tcmbUrl = "https://www.tcmb.gov.tr/kurlar/today.xml";
                var xmlDoc = new XmlDocument();
                xmlDoc.Load(tcmbUrl);

                // --- DOLAR (USD) ---
                dolarAlis = Convert.ToDecimal(xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/ForexBuying").InnerXml.Replace('.', ','));
                dolarSatis = Convert.ToDecimal(xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='USD']/ForexSelling").InnerXml.Replace('.', ','));

                lblDolarAlis.Text = dolarAlis.ToString("N4");
                lblDolarSatis.Text = dolarSatis.ToString("N4");
                MakasHesapla(dolarAlis, dolarSatis, lblDolarMakas);

                // --- EURO (EUR) ---
                euroAlis = Convert.ToDecimal(xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/ForexBuying").InnerXml.Replace('.', ','));
                euroSatis = Convert.ToDecimal(xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='EUR']/ForexSelling").InnerXml.Replace('.', ','));

                lblEuroAlis.Text = euroAlis.ToString("N4");
                lblEuroSatis.Text = euroSatis.ToString("N4");
                MakasHesapla(euroAlis, euroSatis, lblEuroMakas);

                // --- STERLİN (GBP) ---
                sterlinAlis = Convert.ToDecimal(xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='GBP']/ForexBuying").InnerXml.Replace('.', ','));
                sterlinSatis = Convert.ToDecimal(xmlDoc.SelectSingleNode("Tarih_Date/Currency[@Kod='GBP']/ForexSelling").InnerXml.Replace('.', ','));

                lblSterlinAlis.Text = sterlinAlis.ToString("N4");
                lblSterlinSatis.Text = sterlinSatis.ToString("N4");
                MakasHesapla(sterlinAlis, sterlinSatis, lblSterlinMakas);

                // Ticker içeriğini güncelle
                UpdateTickerText();
            }
            catch (Exception ex)
            {
                // Hata durumunda sessiz kal veya logla
            }
        }

        // --- WOW FAKTÖRÜ: MAKAS (SPREAD) HESAPLAMA ---
        void MakasHesapla(decimal alis, decimal satis, Label lblMakas)
        {
            if (alis == 0) return;
            decimal fark = satis - alis;
            decimal yuzde = (fark / alis) * 100;

            lblMakas.Text = $"Makas Aralığı: {fark:N4} (%{yuzde:N2})";

            // Makas %1'in üzerindeyse rengi değiştir (Dikkat çeksin)
            lblMakas.ForeColor = yuzde > 1.0m ? cMakasYuksek : cMakasNormal;
        }

        // --- WOW FAKTÖRÜ: KAYAN YAZI (TICKER) ---
        private void timerTicker_Tick(object sender, EventArgs e)
        {
            lblTicker.Left -= 2; // Sola doğru kaydır
            if (lblTicker.Right < 0) // Ekrandan çıkarsa başa al
            {
                lblTicker.Left = pnlTicker.Width;
            }
        }

        void UpdateTickerText()
        {
            // Kayan yazı içeriği
            lblTicker.Text = $"CANLI PİYASA ÖZETİ ► USD/TRY Satış: {dolarSatis:N4} | EUR/TRY Satış: {euroSatis:N4} | GBP/TRY Satış: {sterlinSatis:N4} ► Veriler TCMB üzerinden anlık çekilmektedir. ► Piyasalar hareketli, makas aralıklarına dikkat ediniz. ► ";
        }

        // --- HESAPLAMA MOTORU ---
        private void btnHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMiktar.Text)) return;
                decimal miktar = Convert.ToDecimal(txtMiktar.EditValue);
                decimal sonuc = 0;
                string sembol = "";
                string kaynakBirim = "";

                if (cmbParaBirimi.SelectedIndex == 0) { sonuc = miktar * dolarSatis; sembol = "₺"; kaynakBirim = "USD"; }
                else if (cmbParaBirimi.SelectedIndex == 1) { sonuc = miktar * euroSatis; sembol = "₺"; kaynakBirim = "EUR"; }
                else if (cmbParaBirimi.SelectedIndex == 2) { sonuc = miktar / dolarSatis; sembol = "$"; kaynakBirim = "TL"; }
                else if (cmbParaBirimi.SelectedIndex == 3) { sonuc = miktar / euroSatis; sembol = "€"; kaynakBirim = "TL"; }

                lblSonuc.Text = $"{sonuc:N2} {sembol}";
                lblSonucAciklama.Text = $"{miktar:N0} {kaynakBirim} karşılığı (Güncel Satış Kurundan)";
            }
            catch { lblSonuc.Text = "HATA"; }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            btnYenile.Enabled = false; btnYenile.Text = "YENİLENİYOR..."; Cursor = Cursors.WaitCursor;
            KurlariCek();
            lblTarih.Text = "Son Veri: " + DateTime.Now.ToString("HH:mm:ss");
            Cursor = Cursors.Default; btnYenile.Text = "VERİLERİ TAZELE"; btnYenile.Enabled = true;
        }
    }
}