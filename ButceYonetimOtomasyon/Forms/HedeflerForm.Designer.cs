namespace ButceYonetimOtomasyon.Forms
{
    partial class HedeflerForm1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnlSag = new DevExpress.XtraEditors.PanelControl();
            this.groupParaEkle = new DevExpress.XtraEditors.GroupControl();
            this.btnParaYatir = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.txtEklenecekTutar = new DevExpress.XtraEditors.TextEdit();
            this.lookUpHesapTransfer = new DevExpress.XtraEditors.LookUpEdit();
            this.lblBaslikTransfer = new DevExpress.XtraEditors.LabelControl();
            this.groupIslemler = new DevExpress.XtraEditors.GroupControl();
            this.btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnGuncelle = new DevExpress.XtraEditors.SimpleButton();
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.lookUpKategori = new DevExpress.XtraEditors.LookUpEdit();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.lookUpHesap = new DevExpress.XtraEditors.LookUpEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.dateDeadline = new DevExpress.XtraEditors.DateEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.txtBaslangicTutar = new DevExpress.XtraEditors.TextEdit();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.txtTarget = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.txtName = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.txtID = new DevExpress.XtraEditors.TextEdit();
            this.lblBaslikIslem = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSag)).BeginInit();
            this.pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupParaEkle)).BeginInit();
            this.groupParaEkle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtEklenecekTutar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpHesapTransfer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupIslemler)).BeginInit();
            this.groupIslemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpKategori.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpHesap.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateDeadline.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateDeadline.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaslangicTutar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTarget.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtID.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(1029, 700);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsEditForm.PopupEditFormWidth = 914;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowIndicator = false;
            this.gridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            // 
            // pnlSag
            // 
            this.pnlSag.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.pnlSag.Appearance.Options.UseBackColor = true;
            this.pnlSag.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlSag.Controls.Add(this.groupParaEkle);
            this.pnlSag.Controls.Add(this.groupIslemler);
            this.pnlSag.Controls.Add(this.txtID);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSag.Location = new System.Drawing.Point(1029, 0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.pnlSag.Size = new System.Drawing.Size(400, 700);
            this.pnlSag.TabIndex = 1;
            // 
            // groupParaEkle
            // 
            this.groupParaEkle.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.groupParaEkle.Appearance.Options.UseBackColor = true;
            this.groupParaEkle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.groupParaEkle.Controls.Add(this.btnParaYatir);
            this.groupParaEkle.Controls.Add(this.labelControl6);
            this.groupParaEkle.Controls.Add(this.labelControl5);
            this.groupParaEkle.Controls.Add(this.txtEklenecekTutar);
            this.groupParaEkle.Controls.Add(this.lookUpHesapTransfer);
            this.groupParaEkle.Controls.Add(this.lblBaslikTransfer);
            this.groupParaEkle.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupParaEkle.Location = new System.Drawing.Point(11, 448);
            this.groupParaEkle.Name = "groupParaEkle";
            this.groupParaEkle.ShowCaption = false;
            this.groupParaEkle.Size = new System.Drawing.Size(378, 243);
            this.groupParaEkle.TabIndex = 1;
            // 
            // btnParaYatir
            // 
            this.btnParaYatir.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnParaYatir.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnParaYatir.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnParaYatir.Appearance.Options.UseBackColor = true;
            this.btnParaYatir.Appearance.Options.UseFont = true;
            this.btnParaYatir.Appearance.Options.UseForeColor = true;
            this.btnParaYatir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnParaYatir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnParaYatir.Location = new System.Drawing.Point(11, 185);
            this.btnParaYatir.Name = "btnParaYatir";
            this.btnParaYatir.Size = new System.Drawing.Size(354, 44);
            this.btnParaYatir.TabIndex = 4;
            this.btnParaYatir.Text = "BAKİYE AKTAR";
            this.btnParaYatir.Click += new System.EventHandler(this.btnParaYatir_Click);
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelControl6.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Appearance.Options.UseForeColor = true;
            this.labelControl6.Location = new System.Drawing.Point(11, 115);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(103, 20);
            this.labelControl6.TabIndex = 3;
            this.labelControl6.Text = "Eklenecek Tutar";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelControl5.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Appearance.Options.UseForeColor = true;
            this.labelControl5.Location = new System.Drawing.Point(11, 50);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(93, 20);
            this.labelControl5.TabIndex = 2;
            this.labelControl5.Text = "Kaynak Hesap";
            // 
            // txtEklenecekTutar
            // 
            this.txtEklenecekTutar.Location = new System.Drawing.Point(11, 140);
            this.txtEklenecekTutar.Name = "txtEklenecekTutar";
            this.txtEklenecekTutar.Properties.AutoHeight = false;
            this.txtEklenecekTutar.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtEklenecekTutar.Properties.MaskSettings.Set("mask", "c");
            this.txtEklenecekTutar.Properties.UseMaskAsDisplayFormat = true;
            this.txtEklenecekTutar.Size = new System.Drawing.Size(354, 30);
            this.txtEklenecekTutar.TabIndex = 1;
            // 
            // lookUpHesapTransfer
            // 
            this.lookUpHesapTransfer.Location = new System.Drawing.Point(11, 75);
            this.lookUpHesapTransfer.Name = "lookUpHesapTransfer";
            this.lookUpHesapTransfer.Properties.AutoHeight = false;
            this.lookUpHesapTransfer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpHesapTransfer.Properties.NullText = "Seçiniz...";
            this.lookUpHesapTransfer.Size = new System.Drawing.Size(354, 30);
            this.lookUpHesapTransfer.TabIndex = 0;
            // 
            // lblBaslikTransfer
            // 
            this.lblBaslikTransfer.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBaslikTransfer.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.lblBaslikTransfer.Appearance.Options.UseFont = true;
            this.lblBaslikTransfer.Appearance.Options.UseForeColor = true;
            this.lblBaslikTransfer.Location = new System.Drawing.Point(11, 10);
            this.lblBaslikTransfer.Name = "lblBaslikTransfer";
            this.lblBaslikTransfer.Size = new System.Drawing.Size(232, 31);
            this.lblBaslikTransfer.TabIndex = 21;
            this.lblBaslikTransfer.Text = "HEDEFE PARA AKTAR";
            // 
            // groupIslemler
            // 
            this.groupIslemler.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.groupIslemler.Appearance.Options.UseBackColor = true;
            this.groupIslemler.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.groupIslemler.Controls.Add(this.btnTemizle);
            this.groupIslemler.Controls.Add(this.btnSil);
            this.groupIslemler.Controls.Add(this.btnGuncelle);
            this.groupIslemler.Controls.Add(this.btnEkle);
            this.groupIslemler.Controls.Add(this.lookUpKategori);
            this.groupIslemler.Controls.Add(this.labelControl7);
            this.groupIslemler.Controls.Add(this.lookUpHesap);
            this.groupIslemler.Controls.Add(this.labelControl3);
            this.groupIslemler.Controls.Add(this.dateDeadline);
            this.groupIslemler.Controls.Add(this.labelControl4);
            this.groupIslemler.Controls.Add(this.txtBaslangicTutar);
            this.groupIslemler.Controls.Add(this.labelControl8);
            this.groupIslemler.Controls.Add(this.txtTarget);
            this.groupIslemler.Controls.Add(this.labelControl2);
            this.groupIslemler.Controls.Add(this.txtName);
            this.groupIslemler.Controls.Add(this.labelControl1);
            this.groupIslemler.Controls.Add(this.lblBaslikIslem);
            this.groupIslemler.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupIslemler.Location = new System.Drawing.Point(11, 10);
            this.groupIslemler.Name = "groupIslemler";
            this.groupIslemler.ShowCaption = false;
            this.groupIslemler.Size = new System.Drawing.Size(378, 438);
            this.groupIslemler.TabIndex = 0;
            // 
            // btnTemizle
            // 
            this.btnTemizle.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnTemizle.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Appearance.Options.UseBackColor = true;
            this.btnTemizle.Appearance.Options.UseFont = true;
            this.btnTemizle.Appearance.Options.UseForeColor = true;
            this.btnTemizle.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.Location = new System.Drawing.Point(194, 365);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(171, 40);
            this.btnTemizle.TabIndex = 11;
            this.btnTemizle.Text = "TEMİZLE";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnSil.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSil.Appearance.Options.UseBackColor = true;
            this.btnSil.Appearance.Options.UseFont = true;
            this.btnSil.Appearance.Options.UseForeColor = true;
            this.btnSil.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Location = new System.Drawing.Point(11, 365);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(171, 40);
            this.btnSil.TabIndex = 10;
            this.btnSil.Text = "SİL";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnGuncelle.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Appearance.Options.UseBackColor = true;
            this.btnGuncelle.Appearance.Options.UseFont = true;
            this.btnGuncelle.Appearance.Options.UseForeColor = true;
            this.btnGuncelle.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Location = new System.Drawing.Point(194, 320);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(171, 40);
            this.btnGuncelle.TabIndex = 7;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnEkle.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEkle.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Appearance.Options.UseBackColor = true;
            this.btnEkle.Appearance.Options.UseFont = true;
            this.btnEkle.Appearance.Options.UseForeColor = true;
            this.btnEkle.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.Location = new System.Drawing.Point(11, 320);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(171, 40);
            this.btnEkle.TabIndex = 6;
            this.btnEkle.Text = "OLUŞTUR";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // lookUpKategori
            // 
            this.lookUpKategori.Location = new System.Drawing.Point(194, 275);
            this.lookUpKategori.Name = "lookUpKategori";
            this.lookUpKategori.Properties.AutoHeight = false;
            this.lookUpKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpKategori.Properties.NullText = "Seçiniz...";
            this.lookUpKategori.Size = new System.Drawing.Size(171, 30);
            this.lookUpKategori.TabIndex = 13;
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelControl7.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Appearance.Options.UseForeColor = true;
            this.labelControl7.Location = new System.Drawing.Point(194, 255);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(57, 20);
            this.labelControl7.TabIndex = 12;
            this.labelControl7.Text = "Kategori";
            // 
            // lookUpHesap
            // 
            this.lookUpHesap.Location = new System.Drawing.Point(11, 275);
            this.lookUpHesap.Name = "lookUpHesap";
            this.lookUpHesap.Properties.AutoHeight = false;
            this.lookUpHesap.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpHesap.Properties.NullText = "Seçiniz...";
            this.lookUpHesap.Size = new System.Drawing.Size(171, 30);
            this.lookUpHesap.TabIndex = 9;
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelControl3.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Appearance.Options.UseForeColor = true;
            this.labelControl3.Location = new System.Drawing.Point(11, 255);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(93, 20);
            this.labelControl3.TabIndex = 8;
            this.labelControl3.Text = "Kaynak Hesap";
            // 
            // dateDeadline
            // 
            this.dateDeadline.EditValue = null;
            this.dateDeadline.Location = new System.Drawing.Point(11, 220);
            this.dateDeadline.Name = "dateDeadline";
            this.dateDeadline.Properties.AutoHeight = false;
            this.dateDeadline.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateDeadline.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateDeadline.Size = new System.Drawing.Size(354, 30);
            this.dateDeadline.TabIndex = 5;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelControl4.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Appearance.Options.UseForeColor = true;
            this.labelControl4.Location = new System.Drawing.Point(11, 200);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(69, 20);
            this.labelControl4.TabIndex = 4;
            this.labelControl4.Text = "Bitiş Tarihi";
            // 
            // txtBaslangicTutar
            // 
            this.txtBaslangicTutar.Location = new System.Drawing.Point(11, 165);
            this.txtBaslangicTutar.Name = "txtBaslangicTutar";
            this.txtBaslangicTutar.Properties.AutoHeight = false;
            this.txtBaslangicTutar.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtBaslangicTutar.Properties.MaskSettings.Set("mask", "c");
            this.txtBaslangicTutar.Properties.UseMaskAsDisplayFormat = true;
            this.txtBaslangicTutar.Size = new System.Drawing.Size(354, 30);
            this.txtBaslangicTutar.TabIndex = 15;
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelControl8.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl8.Appearance.Options.UseFont = true;
            this.labelControl8.Appearance.Options.UseForeColor = true;
            this.labelControl8.Location = new System.Drawing.Point(11, 145);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(105, 20);
            this.labelControl8.TabIndex = 14;
            this.labelControl8.Text = "Başlangıç Tutarı";
            // 
            // txtTarget
            // 
            this.txtTarget.Location = new System.Drawing.Point(11, 110);
            this.txtTarget.Name = "txtTarget";
            this.txtTarget.Properties.AutoHeight = false;
            this.txtTarget.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtTarget.Properties.MaskSettings.Set("mask", "c");
            this.txtTarget.Properties.UseMaskAsDisplayFormat = true;
            this.txtTarget.Size = new System.Drawing.Size(354, 30);
            this.txtTarget.TabIndex = 3;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(11, 90);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(115, 20);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Hedeflenen Tutar";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(11, 55);
            this.txtName.Name = "txtName";
            this.txtName.Properties.AutoHeight = false;
            this.txtName.Size = new System.Drawing.Size(354, 30);
            this.txtName.TabIndex = 1;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(11, 35);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(68, 20);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Hedef Adı";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(331, 13);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(143, 34);
            this.txtID.TabIndex = 16;
            this.txtID.Visible = false;
            // 
            // lblBaslikIslem
            // 
            this.lblBaslikIslem.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBaslikIslem.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblBaslikIslem.Appearance.Options.UseFont = true;
            this.lblBaslikIslem.Appearance.Options.UseForeColor = true;
            this.lblBaslikIslem.Location = new System.Drawing.Point(11, 0);
            this.lblBaslikIslem.Name = "lblBaslikIslem";
            this.lblBaslikIslem.Size = new System.Drawing.Size(180, 31);
            this.lblBaslikIslem.TabIndex = 20;
            this.lblBaslikIslem.Text = "HEDEF BİLGİLERİ";
            // 
            // HedeflerForm1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1429, 700);
            this.Controls.Add(this.gridControl1);
            this.Controls.Add(this.pnlSag);
            this.Name = "HedeflerForm1";
            this.Text = "Hedefler ve Birikim";
            this.Load += new System.EventHandler(this.HedeflerForm1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSag)).EndInit();
            this.pnlSag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupParaEkle)).EndInit();
            this.groupParaEkle.ResumeLayout(false);
            this.groupParaEkle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtEklenecekTutar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpHesapTransfer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupIslemler)).EndInit();
            this.groupIslemler.ResumeLayout(false);
            this.groupIslemler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpKategori.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpHesap.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateDeadline.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateDeadline.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaslangicTutar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTarget.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtID.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.PanelControl pnlSag;
        private DevExpress.XtraEditors.GroupControl groupIslemler;
        private DevExpress.XtraEditors.GroupControl groupParaEkle;
        private DevExpress.XtraEditors.SimpleButton btnParaYatir;
        private DevExpress.XtraEditors.TextEdit txtEklenecekTutar;
        private DevExpress.XtraEditors.LookUpEdit lookUpHesapTransfer;
        private DevExpress.XtraEditors.LookUpEdit lookUpKategori;
        private DevExpress.XtraEditors.LookUpEdit lookUpHesap;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.DateEdit dateDeadline;
        private DevExpress.XtraEditors.TextEdit txtTarget;
        private DevExpress.XtraEditors.TextEdit txtName;
        private DevExpress.XtraEditors.TextEdit txtID;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.TextEdit txtBaslangicTutar;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.LabelControl lblBaslikIslem;
        private DevExpress.XtraEditors.LabelControl lblBaslikTransfer;
    }
}