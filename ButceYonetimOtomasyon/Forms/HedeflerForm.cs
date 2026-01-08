using ButceYonetimOtomasyon.Entitiy;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class HedeflerForm1 : Form
    {
        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // --- RENKLER ---
        Color cArkaPlan = Color.FromArgb(30, 30, 35);
        Color cPanel = Color.FromArgb(40, 40, 45);
        Color cInput = Color.FromArgb(50, 50, 55);
        Color cYazi = Color.White;
        Color cMavi = Color.FromArgb(0, 122, 204);

        public HedeflerForm1()
        {
            InitializeComponent();
        }

        private void HedeflerForm1_Load(object sender, EventArgs e)
        {
            gridView1.MouseDown -= gridView1_MouseDown;
            gridView1.MouseDown += gridView1_MouseDown;

            ModernTasarimUygula();

            LookUpDoldur();
            Listele();
            Temizle();
        }

        void ModernTasarimUygula()
        {
            // SAĞ PANEL RENKLERİ (Koyu Tema Devam)
            this.BackColor = cArkaPlan;
            pnlSag.BackColor = cPanel;
            groupIslemler.BackColor = Color.Transparent;
            groupParaEkle.BackColor = Color.Transparent;

            // --- TABLO (GRID) AYARLARI ---
            // "Flat" stili kaldırdım, eski haline döndü.
            // Sadece Başlık Rengini Mavi bıraktım.
            gridView1.Appearance.HeaderPanel.ForeColor = cMavi;
            gridView1.Appearance.HeaderPanel.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Input Stil Verme
            StilVer(txtName); StilVer(txtTarget); StilVer(txtBaslangicTutar);
            StilVer(dateDeadline); StilVer(lookUpHesap); StilVer(lookUpKategori);
            StilVer(lookUpHesapTransfer); StilVer(txtEklenecekTutar);
        }

        void StilVer(BaseEdit arac)
        {
            arac.Properties.Appearance.BackColor = cInput;
            arac.Properties.Appearance.ForeColor = cYazi;
            arac.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            arac.Properties.Appearance.Font = new Font("Segoe UI", 11);
        }

        private void gridView1_MouseDown(object sender, MouseEventArgs e)
        {
            GridView view = sender as GridView;
            GridHitInfo hitInfo = view.CalcHitInfo(e.Location);

            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                int satirNo = hitInfo.RowHandle;

                txtID.Text = view.GetRowCellValue(satirNo, "ID")?.ToString();
                txtName.Text = view.GetRowCellValue(satirNo, "HamAd")?.ToString();
                txtTarget.EditValue = view.GetRowCellValue(satirNo, "Hedeflenen");
                dateDeadline.EditValue = view.GetRowCellValue(satirNo, "Vade");
                txtBaslangicTutar.EditValue = view.GetRowCellValue(satirNo, "Biriken");

                txtBaslangicTutar.Enabled = false;
                lookUpHesap.Enabled = false;

                var katIdObj = view.GetRowCellValue(satirNo, "KatID");
                if (katIdObj != null) lookUpKategori.EditValue = Convert.ToInt32(katIdObj);
            }
            else
            {
                Temizle();
            }
        }

        void Listele()
        {
            try
            {
                var rawGoals = db.tbl_Goals.AsNoTracking().ToList();
                var rawCats = db.tbl_Categories.AsNoTracking().ToList();

                var hedefler = rawGoals.Select(x =>
                {
                    string[] parcalar = x.GoalName.Split('|');
                    string gercekHedefAdi = parcalar[0];
                    int gizliKatID = parcalar.Length > 1 ? Convert.ToInt32(parcalar[1]) : 0;

                    var katBul = rawCats.FirstOrDefault(c => c.CategoryID == gizliKatID);
                    string katAdi = katBul != null ? katBul.CategoryName : "-";

                    return new
                    {
                        ID = x.GoalID,
                        KatID = gizliKatID,
                        HamAd = gercekHedefAdi,
                        Hedef = gercekHedefAdi + " (" + katAdi + ")",
                        Hedeflenen = x.TargetAmount,
                        Biriken = x.CurrentAmount,
                        Kalan = x.TargetAmount - x.CurrentAmount,
                        Vade = x.DeadLine,
                        Oran = x.TargetAmount > 0 ? (int)((x.CurrentAmount / x.TargetAmount) * 100) : 0
                    };
                }).ToList();

                gridControl1.DataSource = hedefler;
                GridAyarlari();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        void LookUpDoldur()
        {
            try
            {
                var hesapListesi = db.tbl_Accounts.AsNoTracking().ToList()
                    .Select(x => new { ID = x.AccountID, Ad = x.AccountName + " (" + x.AccountBalance + " TL)" })
                    .ToList();

                var kategoriListesi = db.tbl_Categories.AsNoTracking().ToList()
                    .Select(x => new { ID = x.CategoryID, Ad = x.CategoryName })
                    .ToList();

                AyarlarLookUp(lookUpHesap, hesapListesi);
                AyarlarLookUp(lookUpHesapTransfer, hesapListesi);
                AyarlarLookUp(lookUpKategori, kategoriListesi);
            }
            catch { }
        }

        void AyarlarLookUp(LookUpEdit lookup, object dataSource)
        {
            lookup.Properties.DataSource = dataSource;
            lookup.Properties.DisplayMember = "Ad";
            lookup.Properties.ValueMember = "ID";
            lookup.Properties.NullText = "Seçiniz...";
            lookup.Properties.Columns.Clear();
            lookup.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Adı"));
            lookup.Properties.ShowHeader = false;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtName.Text)) { MessageBox.Show("Hedef adı giriniz!"); return; }
                if (lookUpHesap.EditValue == null) { MessageBox.Show("Hesap seçiniz!"); return; }
                if (lookUpKategori.EditValue == null) { MessageBox.Show("Kategori seçiniz!"); return; }

                decimal baslangicTutar = Convert.ToDecimal(txtBaslangicTutar.EditValue);
                int hesapID = Convert.ToInt32(lookUpHesap.EditValue);
                int katID = Convert.ToInt32(lookUpKategori.EditValue);

                var hesap = db.tbl_Accounts.Find(hesapID);

                if (hesap.AccountBalance < baslangicTutar)
                {
                    MessageBox.Show("Yetersiz Bakiye!", "Hata");
                    return;
                }

                tbl_Goals yeniHedef = new tbl_Goals();
                yeniHedef.GoalName = txtName.Text + "|" + katID;
                yeniHedef.TargetAmount = Convert.ToDecimal(txtTarget.EditValue);
                yeniHedef.CurrentAmount = baslangicTutar;
                yeniHedef.DeadLine = dateDeadline.EditValue != null ? dateDeadline.DateTime : (DateTime?)null;
                yeniHedef.GoalStatus = true;

                db.tbl_Goals.Add(yeniHedef);
                hesap.AccountBalance -= baslangicTutar;

                if (baslangicTutar > 0)
                {
                    tbl_HesapGecmisi gecmis = new tbl_HesapGecmisi();
                    gecmis.HesapAdi = hesap.AccountName;
                    gecmis.HesapGecmisiTutar = baslangicTutar * -1;
                    gecmis.HesapGecmisiAciklama = $"Hedef Başlangıç | {txtName.Text}";
                    gecmis.HesapGecmisiTarih = DateTime.Now;
                    db.tbl_HesapGecmisi.Add(gecmis);
                }

                db.SaveChanges();
                MessageBox.Show("Hedef Başarıyla Oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Ekleme Hatası: " + ex.Message); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text)) return;
                int id = int.Parse(txtID.Text);
                var hedef = db.tbl_Goals.Find(id);

                if (hedef != null)
                {
                    string secilenKatID = lookUpKategori.EditValue != null ? lookUpKategori.EditValue.ToString() : "0";
                    hedef.GoalName = txtName.Text + "|" + secilenKatID;
                    hedef.TargetAmount = Convert.ToDecimal(txtTarget.EditValue);
                    hedef.DeadLine = dateDeadline.EditValue != null ? dateDeadline.DateTime : (DateTime?)null;

                    db.SaveChanges();
                    Listele();
                    MessageBox.Show("Hedef Güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Temizle();
                }
            }
            catch (Exception ex) { MessageBox.Show("Güncelleme Hatası: " + ex.Message); }
        }

        private void btnParaYatir_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text)) { MessageBox.Show("Lütfen listeden bir hedef seçiniz."); return; }
                if (lookUpHesapTransfer.EditValue == null) { MessageBox.Show("Lütfen kaynak hesap seçiniz."); return; }

                decimal eklenecek = Convert.ToDecimal(txtEklenecekTutar.EditValue);
                if (eklenecek <= 0) return;

                int hedefID = int.Parse(txtID.Text);
                int hesapID = Convert.ToInt32(lookUpHesapTransfer.EditValue);

                var hedef = db.tbl_Goals.Find(hedefID);
                var hesap = db.tbl_Accounts.Find(hesapID);

                if (hesap.AccountBalance < eklenecek) { MessageBox.Show("Seçilen hesapta yeterli bakiye yok."); return; }

                hesap.AccountBalance -= eklenecek;
                hedef.CurrentAmount += eklenecek;

                tbl_HesapGecmisi gecmis = new tbl_HesapGecmisi();
                gecmis.HesapAdi = hesap.AccountName;
                gecmis.HesapGecmisiTutar = eklenecek * -1;

                string temizAd = hedef.GoalName.Split('|')[0];
                gecmis.HesapGecmisiAciklama = $"Hedef Yatırım | {temizAd}";
                gecmis.HesapGecmisiTarih = DateTime.Now;
                db.tbl_HesapGecmisi.Add(gecmis);

                db.SaveChanges();
                MessageBox.Show("Para başarıyla aktarıldı!", "Harika", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                txtEklenecekTutar.Text = "";
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text)) return;
                int id = int.Parse(txtID.Text);
                var hedef = db.tbl_Goals.Find(id);
                if (MessageBox.Show("Bu hedefi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    db.tbl_Goals.Remove(hedef);
                    db.SaveChanges();
                    Listele();
                    Temizle();
                }
            }
            catch { }
        }

        private void btnTemizle_Click(object sender, EventArgs e) => Temizle();

        void Temizle()
        {
            txtID.Text = "";
            txtName.Text = "";
            txtTarget.EditValue = 0;
            txtBaslangicTutar.EditValue = 0;

            txtBaslangicTutar.Enabled = true;
            lookUpHesap.Enabled = true;

            dateDeadline.EditValue = null;
            lookUpHesap.EditValue = null;
            lookUpKategori.EditValue = null;
            lookUpHesapTransfer.EditValue = null;
        }

        void GridAyarlari()
        {
            if (gridView1.Columns["ID"] != null) gridView1.Columns["ID"].Visible = false;
            if (gridView1.Columns["KatID"] != null) gridView1.Columns["KatID"].Visible = false;
            if (gridView1.Columns["HamAd"] != null) gridView1.Columns["HamAd"].Visible = false;

            if (gridView1.Columns["Hedeflenen"] != null) gridView1.Columns["Hedeflenen"].DisplayFormat.FormatString = "c2";
            if (gridView1.Columns["Biriken"] != null) gridView1.Columns["Biriken"].DisplayFormat.FormatString = "c2";
            if (gridView1.Columns["Kalan"] != null) gridView1.Columns["Kalan"].DisplayFormat.FormatString = "c2";

            // Progress Bar Ayarı (RENKLİ ÇUBUK)
            RepositoryItemProgressBar rpi = new RepositoryItemProgressBar();
            rpi.ShowTitle = true;
            rpi.PercentView = true;
            rpi.StartColor = Color.FromArgb(231, 76, 60); // Kırmızıdan
            rpi.EndColor = Color.FromArgb(46, 204, 113);   // Yeşile
            rpi.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            rpi.LookAndFeel.UseDefaultLookAndFeel = false;

            gridControl1.RepositoryItems.Add(rpi);
            if (gridView1.Columns["Oran"] != null) gridView1.Columns["Oran"].ColumnEdit = rpi;

            gridView1.BestFitColumns();
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {

        }
    }
}