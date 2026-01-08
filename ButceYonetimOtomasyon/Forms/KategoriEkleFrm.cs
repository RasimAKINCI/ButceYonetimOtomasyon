using ButceYonetimOtomasyon.Entitiy;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class KategoriEkleFrm : DevExpress.XtraEditors.XtraForm
    {
        public KategoriEkleFrm()
        {
            InitializeComponent();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        private void KategoriEkleFrm_Load(object sender, EventArgs e)
        {
            GridViewAyarlariniYap();
            Listele();
            Temizle();
        }

        void GridViewAyarlariniYap()
        {
            // Grid Olayları
            gridView1.MouseDown -= gridView1_MouseDown;
            gridView1.MouseDown += gridView1_MouseDown;

            // Görünüm Ayarları (Extra)
            gridView1.FocusRectStyle = DrawFocusRectStyle.None;
            gridView1.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            gridView1.OptionsView.ShowHorizontalLines = DefaultBoolean.False;
        }

        void Listele()
        {
            var kategoriler = (from x in db.tbl_Categories
                               select new
                               {
                                   ID = x.CategoryID,
                                   KategoriAdi = x.CategoryName
                               }).ToList();

            gridControl1.DataSource = kategoriler;

            if (gridView1.Columns["ID"] != null) gridView1.Columns["ID"].Visible = false;
            if (gridView1.Columns["KategoriAdi"] != null) gridView1.Columns["KategoriAdi"].Caption = "Kategori Adı";

            gridView1.BestFitColumns();
        }

        // --- TIKLAMA İLE VERİ ÇEKME ---
        private void gridView1_MouseDown(object sender, MouseEventArgs e)
        {
            GridView view = sender as GridView;
            GridHitInfo hitInfo = view.CalcHitInfo(e.Location);

            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                int satirNo = hitInfo.RowHandle;
                var idDegeri = view.GetRowCellValue(satirNo, "ID");
                var adDegeri = view.GetRowCellValue(satirNo, "KategoriAdi");

                if (idDegeri != null)
                {
                    txtID.Text = idDegeri.ToString();
                    txtName.Text = adDegeri != null ? adDegeri.ToString() : "";
                }
            }
            else
            {
                Temizle(); // Boşluğa tıklayınca temizle
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e) // EKLE
        {
            try
            {
                if (string.IsNullOrEmpty(txtName.Text))
                {
                    MessageBox.Show("Lütfen bir kategori adı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                tbl_Categories t = new tbl_Categories();
                t.CategoryName = txtName.Text;

                db.tbl_Categories.Add(t);
                db.SaveChanges();

                MessageBox.Show("Kategori Başarıyla Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void simpleButton3_Click(object sender, EventArgs e) // SİL
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text))
                {
                    MessageBox.Show("Lütfen listeden silinecek bir kategori seçin!", "Uyarı"); return;
                }

                int id = Convert.ToInt32(txtID.Text);
                var kategori = db.tbl_Categories.Find(id);

                if (kategori != null)
                {
                    if (MessageBox.Show($"'{kategori.CategoryName}' kategorisini silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        db.tbl_Categories.Remove(kategori);
                        db.SaveChanges();
                        MessageBox.Show("Kategori Silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Temizle();
                        Listele();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme Hatası: " + ex.Message);
            }
        }

        private void simpleButton4_Click(object sender, EventArgs e) // GÜNCELLE
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text))
                {
                    MessageBox.Show("Lütfen listeden güncellenecek bir kategori seçin!", "Uyarı"); return;
                }

                int id = Convert.ToInt32(txtID.Text);
                var kategori = db.tbl_Categories.Find(id);

                if (kategori != null)
                {
                    kategori.CategoryName = txtName.Text;
                    db.SaveChanges();
                    MessageBox.Show("Kategori Güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Temizle();
                    Listele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme Hatası: " + ex.Message);
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e) // TEMİZLE
        {
            Temizle();
        }

        void Temizle()
        {
            txtID.Text = "";
            txtName.Text = "";
            gridView1.FocusedRowHandle = GridControl.InvalidRowHandle;
        }
    }
}