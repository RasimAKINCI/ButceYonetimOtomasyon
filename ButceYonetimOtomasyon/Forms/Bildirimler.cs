using ButceYonetimOtomasyon.Entitiy;
using System;
using System.Data;
using System.Drawing; // Font ve Renkler için gerekli
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors.Repository; // MemoEdit (Alt satıra geçme) için gerekli

namespace ButceYonetimOtomasyon.Forms
{
    public partial class Bildirimler : Form
    {
        public Bildirimler()
        {
            InitializeComponent();
        }

        private void Bildirimler_Load(object sender, EventArgs e)
        {
            DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

            var bildirimler = (from x in db.tbl_Bildirimler
                               orderby x.BildirimTarih descending
                               select new
                               {
                                   ID = x.BildirimID,
                                   Baslik = x.BildirimBaşlık,
                                   Aciklama = x.BildirimAçıklama,
                                   Tarih = x.BildirimTarih
                               }).ToList();

            gridControl1.DataSource = bildirimler;

            // --- MODERNLEŞTİRME AYARLARI ---

            // 1. ID Sütununu Gizle (Kullanıcının işine yaramaz)
            if (gridView1.Columns["ID"] != null) gridView1.Columns["ID"].Visible = false;

            // 2. Başlık Sütunu Ayarları
            if (gridView1.Columns["Baslik"] != null)
            {
                gridView1.Columns["Baslik"].Caption = "KONU";
                gridView1.Columns["Baslik"].Width = 150;
                // Başlık kalın olsun
                gridView1.Columns["Baslik"].AppearanceCell.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                gridView1.Columns["Baslik"].AppearanceCell.ForeColor = Color.Orange; // Dikkat çeksin
            }

            // 3. Açıklama Sütunu (WordWrap - Alt Satıra Geçme)
            if (gridView1.Columns["Aciklama"] != null)
            {
                gridView1.Columns["Aciklama"].Caption = "DETAY";
                // RepositoryItemMemoEdit ekleyerek metnin aşağı kaymasını sağlıyoruz
                RepositoryItemMemoEdit memoEdit = new RepositoryItemMemoEdit();
                gridControl1.RepositoryItems.Add(memoEdit);
                gridView1.Columns["Aciklama"].ColumnEdit = memoEdit;
            }

            // 4. Tarih Sütunu
            if (gridView1.Columns["Tarih"] != null)
            {
                gridView1.Columns["Tarih"].Caption = "ZAMAN";
                gridView1.Columns["Tarih"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                gridView1.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                gridView1.Columns["Tarih"].Width = 120;
                gridView1.Columns["Tarih"].AppearanceCell.ForeColor = Color.Gray;
            }

            // 5. Genel Grid Ayarları
            gridView1.OptionsView.RowAutoHeight = true; // Satır yüksekliği içeriğe göre uzasın
            gridView1.OptionsView.ShowColumnHeaders = true; // Sütun başlıkları görünsün
            gridView1.OptionsView.ShowGroupPanel = false; // "Buraya sürükleyin" yazısı kalksın
            gridView1.OptionsView.ShowIndicator = false; // Sol baştaki ok kalksın
            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false; // Hücreye tıklayınca rengi değişmesin

            // Satırlar arası hafif boşluk hissi ve okuma kolaylığı
            gridView1.RowSeparatorHeight = 2;
        }
    }
}