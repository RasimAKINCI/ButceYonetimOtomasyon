using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ButceYonetimOtomasyon.Entitiy;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class HesapEkleForm : DevExpress.XtraEditors.XtraForm
    {
        public HesapEkleForm()
        {
            InitializeComponent();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        private void HesapEkleForm_Load(object sender, EventArgs e)
        {
            gridView1.MouseDown -= gridView1_MouseDown;
            gridView1.MouseDown += gridView1_MouseDown;

            GridAyarla(); // Grid Görüntüsünü Ayarla
            listele();
            temizle();
        }

        // --- MODERN GRİD AYARLARI ---
        void GridAyarla()
        {
            // Grid Renkleri (Koyu Tema)
            gridView1.Appearance.HeaderPanel.BackColor = Color.FromArgb(40, 40, 45);
            gridView1.Appearance.HeaderPanel.ForeColor = Color.White;
            gridView1.Appearance.HeaderPanel.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            gridView1.Appearance.Row.BackColor = Color.FromArgb(30, 30, 35);
            gridView1.Appearance.Row.ForeColor = Color.WhiteSmoke;
            gridView1.Appearance.Row.Font = new Font("Segoe UI", 9);

            gridView1.Appearance.SelectedRow.BackColor = Color.FromArgb(60, 60, 70);
            gridView1.Appearance.SelectedRow.ForeColor = Color.Gold;

            // Çizgileri Kaldır
            gridView1.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            gridView1.OptionsView.ShowHorizontalLines = DefaultBoolean.False;
            gridView1.FocusRectStyle = DrawFocusRectStyle.None;
        }

        private void gridView1_MouseDown(object sender, MouseEventArgs e)
        {
            GridView view = sender as GridView;
            GridHitInfo hitInfo = view.CalcHitInfo(e.Location);

            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                int satirNo = hitInfo.RowHandle;

                var idDegeri = view.GetRowCellValue(satirNo, "ID");
                var nameDegeri = view.GetRowCellValue(satirNo, "HesapAdi");
                var balanceDegeri = view.GetRowCellValue(satirNo, "Bakiye");
                var typeDegeri = view.GetRowCellValue(satirNo, "Tur");

                if (idDegeri != null)
                {
                    txtID.Text = idDegeri.ToString();
                    txtName.Text = nameDegeri != null ? nameDegeri.ToString() : "";
                    txtBalance.Text = balanceDegeri != null ? balanceDegeri.ToString() : "";
                    txtType.Text = typeDegeri != null ? typeDegeri.ToString() : "";

                    // GÜNCELLEME MODUNDA BAKİYE KİLİTLİ OLSUN
                    txtBalance.Enabled = false;
                }
            }
            else
            {
                temizle();
            }
        }

        void listele()
        {
            try
            {
                var hesaplar = (from x in db.tbl_Accounts
                                select new
                                {
                                    ID = x.AccountID,
                                    HesapAdi = x.AccountName,
                                    Bakiye = x.AccountBalance,
                                    Tur = x.AccountType,
                                    Tarih = x.AccountTarih
                                }).ToList();

                gridControl1.DataSource = hesaplar;

                if (gridView1.Columns["ID"] != null) gridView1.Columns["ID"].Visible = false;

                if (gridView1.Columns["Tarih"] != null)
                {
                    gridView1.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                    gridView1.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                }

                if (gridView1.Columns["Bakiye"] != null)
                {
                    gridView1.Columns["Bakiye"].DisplayFormat.FormatType = FormatType.Numeric;
                    gridView1.Columns["Bakiye"].DisplayFormat.FormatString = "c2";
                }

                gridView1.BestFitColumns();
            }
            catch { }
        }

        private void simpleButton1_Click(object sender, EventArgs e) // EKLE
        {
            try
            {
                if (string.IsNullOrEmpty(txtName.Text))
                {
                    MessageBox.Show("Hesap adı boş olamaz!", "Uyarı"); return;
                }

                tbl_Accounts t = new tbl_Accounts();
                t.AccountName = txtName.Text;

                if (txtBalance.EditValue != null && decimal.TryParse(txtBalance.EditValue.ToString(), out decimal gelenBakiye))
                {
                    t.AccountBalance = gelenBakiye;
                }
                else
                {
                    t.AccountBalance = 0;
                }

                t.AccountType = txtType.Text;
                t.AccountTarih = DateTime.Now;

                db.tbl_Accounts.Add(t);
                db.SaveChanges();

                MessageBox.Show("Hesap Eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                temizle();
                listele();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void simpleButton2_Click(object sender, EventArgs e) // TEMİZLE
        {
            temizle();
        }

        // --- SİLME ---
        private void simpleButton3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text))
                {
                    MessageBox.Show("Lütfen silinecek bir hesap seçin!", "Uyarı"); return;
                }

                int id = Convert.ToInt32(txtID.Text);
                var hesap = db.tbl_Accounts.Find(id);

                if (hesap != null)
                {
                    if (MessageBox.Show($"'{hesap.AccountName}' hesabını silmek istediğinize emin misiniz?\n\nBu hesaba ait veriler 'SİLİNEN HESAP' olarak işaretlenecek.",
                                        "Kritik Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        string eskiHesapAdi = hesap.AccountName;

                        // Geçmişi Güncelle
                        var gecmisIslemler = db.tbl_HesapGecmisi.Where(x => x.HesapAdi == eskiHesapAdi).ToList();
                        foreach (var islem in gecmisIslemler) { islem.HesapAdi = "SİLİNEN HESAP"; }

                        // Talimatları Pasif Yap
                        var talimatlar = db.tbl_Recurring.Where(x => x.AccountName == eskiHesapAdi).ToList();
                        foreach (var talimat in talimatlar)
                        {
                            talimat.AccountName = "SİLİNEN HESAP";
                            talimat.IsActive = false;
                        }

                        // Transferleri Güncelle
                        var gidenTransferler = db.tbl_Transactions.Where(x => x.SenderAccountName == eskiHesapAdi).ToList();
                        foreach (var tr in gidenTransferler) { tr.SenderAccountName = "SİLİNEN HESAP"; }

                        var gelenTransferler = db.tbl_Transactions.Where(x => x.RecivierAccountName == eskiHesapAdi).ToList();
                        foreach (var tr in gelenTransferler) { tr.RecivierAccountName = "SİLİNEN HESAP"; }

                        db.tbl_Accounts.Remove(hesap);
                        db.SaveChanges();

                        MessageBox.Show("Hesap silindi.", "Bilgi");
                        temizle();
                        listele();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Silme hatası: " + ex.Message, "Hata"); }
        }

        // --- GÜNCELLEME (BAKİYE DEĞİŞEMEZ) ---
        private void simpleButton4_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text)) return;

                int id = Convert.ToInt32(txtID.Text);
                var hesap = db.tbl_Accounts.Find(id);

                if (hesap != null)
                {
                    hesap.AccountName = txtName.Text;
                    hesap.AccountType = txtType.Text;

                    // ÖNEMLİ: Bakiye güncelleme satırı kaldırıldı. 
                    // Sadece İsim ve Tür güncellenir.

                    db.SaveChanges();
                    MessageBox.Show("Hesap Bilgileri Güncellendi (Bakiye etkilenmez).", "Bilgi");
                    temizle();
                    listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Güncelleme hatası: " + ex.Message); }
        }

        void temizle()
        {
            txtID.Text = "";
            txtName.Text = "";
            txtBalance.Text = "";
            txtType.Text = "";

            // Temizleyince bakiye girişi aktif olsun (Yeni kayıt için)
            txtBalance.Enabled = true;
        }
    }
}