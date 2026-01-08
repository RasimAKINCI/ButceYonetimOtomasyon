using ButceYonetimOtomasyon.Entitiy;
using DevExpress.XtraEditors;
using DevExpress.XtraExport.Helpers;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid; // Grid işlemleri
using System;
using System.Data;
using System.Diagnostics; // Dosyayı açmak için lazım
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class FrmRaporlar : Form
    {
        public FrmRaporlar()
        {
            InitializeComponent();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // Neon Renkler
        Color cArkaPlan = Color.FromArgb(30, 30, 30);
        Color cPanel = Color.FromArgb(45, 45, 48);
        Color cExcel = Color.FromArgb(33, 115, 70);  // Excel Yeşili
        Color cPdf = Color.FromArgb(200, 30, 30);    // PDF Kırmızısı

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            this.BackColor = cArkaPlan;

            // Başlangıç Tarihleri (Son 30 Gün)
            dtBaslangic.DateTime = DateTime.Now.AddDays(-30);
            dtBitis.DateTime = DateTime.Now;

            VerileriListele();
            GridTasariminiAyarla();
        }

        // --- VERİLERİ ÇEKME VE LİSTELEME ---
        void VerileriListele()
        {
            try
            {
                DateTime baslangic = dtBaslangic.DateTime.Date;
                DateTime bitis = dtBitis.DateTime.Date.AddDays(1).AddSeconds(-1); // Günün sonuna kadar

                var veriler = db.tbl_HesapGecmisi
                    .Where(x => x.HesapGecmisiTarih >= baslangic && x.HesapGecmisiTarih <= bitis)
                    .OrderByDescending(x => x.HesapGecmisiTarih)
                    .Select(x => new
                    {
                        ID = x.HesapGecmisID,
                        Hesap = x.HesapAdi,
                        Kategori = x.HesapGecmisiAciklama, // Kategori ismi açıklamada gizli olabilir, düzeltilebilir
                        Tutar = x.HesapGecmisiTutar,
                        Tarih = x.HesapGecmisiTarih
                    }).ToList();

                gridControl1.DataSource = veriler;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri çekme hatası: " + ex.Message);
            }
        }

        // --- EXCEL ÇIKTISI ALMA (WOW FAKTÖRÜ: DOSYAYI AÇAYIM MI?) ---
        private void btnExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = $"HarcamaRaporu_{DateTime.Now:dd_MM_yyyy}.xlsx"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                gridControl1.ExportToXlsx(dialog.FileName);
                DosyayiAc(dialog.FileName);
            }
        }

        // --- PDF ÇIKTISI ALMA ---
        private void btnPdf_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"HarcamaRaporu_{DateTime.Now:dd_MM_yyyy}.pdf"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                gridControl1.ExportToPdf(dialog.FileName);
                DosyayiAc(dialog.FileName);
            }
        }

        // --- YARDIMCI: DOSYAYI AÇAYIM MI DİYE SOR ---
        void DosyayiAc(string dosyaYolu)
        {
            if (MessageBox.Show("Rapor başarıyla oluşturuldu.\n\nDosyayı şimdi açmak ister misiniz?", "İşlem Tamam", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Process.Start(new ProcessStartInfo(dosyaYolu) { UseShellExecute = true });
                }
                catch { MessageBox.Show("Dosya açılırken bir sorun oluştu."); }
            }
        }

        // --- FİLTRELE BUTONU ---
        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            VerileriListele();
        }

        // --- GRİD GÖRSELLİĞİ (RENKLENDİRME) ---
        void GridTasariminiAyarla()
        {
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            gridView1.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            // Kolon gizleme ve formatlama
            if (gridView1.Columns["ID"] != null) gridView1.Columns["ID"].Visible = false;

            if (gridView1.Columns["Tutar"] != null)
            {
                gridView1.Columns["Tutar"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gridView1.Columns["Tutar"].DisplayFormat.FormatString = "c2";
            }

            // Koşullu Biçimlendirme (Giderler Kırmızı, Gelirler Yeşil)
            gridView1.RowCellStyle += (s, e) =>
            {
                if (e.Column.FieldName == "Tutar")
                {
                    var view = s as GridView;
                    decimal tutar = Convert.ToDecimal(view.GetRowCellValue(e.RowHandle, "Tutar"));
                    e.Appearance.ForeColor = tutar < 0 ? Color.FromArgb(255, 80, 80) : Color.FromArgb(80, 255, 120);
                    e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                }
            };
        }
    }
}