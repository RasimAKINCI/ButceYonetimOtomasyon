namespace ButceYonetimOtomasyon.Forms
{
    partial class HesaplarArasıTransfer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelIslemler = new DevExpress.XtraEditors.PanelControl();
            this.separatorControl1 = new DevExpress.XtraEditors.SeparatorControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.btnGonder = new DevExpress.XtraEditors.SimpleButton();
            this.txtAciklama = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.txtTutar = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.lueAlanHesap = new DevExpress.XtraEditors.GridLookUpEdit();
            this.tblAccountsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dbButceOtomasyonDataSet4 = new ButceYonetimOtomasyon.DbButceOtomasyonDataSet4();
            this.gridLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.lueGonderenHesap = new DevExpress.XtraEditors.GridLookUpEdit();
            this.tblAccountsBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.dbButceOtomasyonDataSet5 = new ButceYonetimOtomasyon.DbButceOtomasyonDataSet5();
            this.gridLookUpEdit2View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tbl_AccountsTableAdapter = new ButceYonetimOtomasyon.DbButceOtomasyonDataSet4TableAdapters.tbl_AccountsTableAdapter();
            this.tbl_AccountsTableAdapter1 = new ButceYonetimOtomasyon.DbButceOtomasyonDataSet5TableAdapters.tbl_AccountsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.panelIslemler)).BeginInit();
            this.panelIslemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTutar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueAlanHesap.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblAccountsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dbButceOtomasyonDataSet4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueGonderenHesap.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblAccountsBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dbButceOtomasyonDataSet5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit2View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelIslemler
            // 
            this.panelIslemler.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.panelIslemler.Appearance.Options.UseBackColor = true;
            this.panelIslemler.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelIslemler.Controls.Add(this.separatorControl1);
            this.panelIslemler.Controls.Add(this.labelControl5);
            this.panelIslemler.Controls.Add(this.btnGonder);
            this.panelIslemler.Controls.Add(this.txtAciklama);
            this.panelIslemler.Controls.Add(this.labelControl4);
            this.panelIslemler.Controls.Add(this.txtTutar);
            this.panelIslemler.Controls.Add(this.labelControl3);
            this.panelIslemler.Controls.Add(this.lueAlanHesap);
            this.panelIslemler.Controls.Add(this.labelControl2);
            this.panelIslemler.Controls.Add(this.lueGonderenHesap);
            this.panelIslemler.Controls.Add(this.labelControl1);
            this.panelIslemler.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelIslemler.Location = new System.Drawing.Point(0, 0);
            this.panelIslemler.Name = "panelIslemler";
            this.panelIslemler.Size = new System.Drawing.Size(1200, 320);
            this.panelIslemler.TabIndex = 0;
            // 
            // separatorControl1
            // 
            this.separatorControl1.LineColor = System.Drawing.Color.DimGray;
            this.separatorControl1.Location = new System.Drawing.Point(38, 55);
            this.separatorControl1.Name = "separatorControl1";
            this.separatorControl1.Size = new System.Drawing.Size(1100, 23);
            this.separatorControl1.TabIndex = 98;
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelControl5.Appearance.ForeColor = System.Drawing.Color.White;
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Appearance.Options.UseForeColor = true;
            this.labelControl5.Location = new System.Drawing.Point(38, 21);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(262, 30);
            this.labelControl5.TabIndex = 99;
            this.labelControl5.Text = "HESAPLAR ARASI TRANSFER";
            // 
            // btnGonder
            // 
            this.btnGonder.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnGonder.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGonder.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnGonder.Appearance.Options.UseBackColor = true;
            this.btnGonder.Appearance.Options.UseFont = true;
            this.btnGonder.Appearance.Options.UseForeColor = true;
            this.btnGonder.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnGonder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGonder.Location = new System.Drawing.Point(838, 230);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(300, 50);
            this.btnGonder.TabIndex = 5;
            this.btnGonder.Text = "TRANSFERİ TAMAMLA";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(438, 235);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.txtAciklama.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAciklama.Properties.Appearance.ForeColor = System.Drawing.Color.White;
            this.txtAciklama.Properties.Appearance.Options.UseBackColor = true;
            this.txtAciklama.Properties.Appearance.Options.UseFont = true;
            this.txtAciklama.Properties.Appearance.Options.UseForeColor = true;
            this.txtAciklama.Properties.AutoHeight = false;
            this.txtAciklama.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtAciklama.Properties.NullText = "Opsiyonel açıklama...";
            this.txtAciklama.Size = new System.Drawing.Size(350, 40);
            this.txtAciklama.TabIndex = 4;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.labelControl4.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Appearance.Options.UseForeColor = true;
            this.labelControl4.Location = new System.Drawing.Point(438, 212);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(64, 17);
            this.labelControl4.TabIndex = 6;
            this.labelControl4.Text = "AÇIKLAMA";
            // 
            // txtTutar
            // 
            this.txtTutar.Location = new System.Drawing.Point(38, 235);
            this.txtTutar.Name = "txtTutar";
            this.txtTutar.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.txtTutar.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.txtTutar.Properties.Appearance.ForeColor = System.Drawing.Color.Gold;
            this.txtTutar.Properties.Appearance.Options.UseBackColor = true;
            this.txtTutar.Properties.Appearance.Options.UseFont = true;
            this.txtTutar.Properties.Appearance.Options.UseForeColor = true;
            this.txtTutar.Properties.AutoHeight = false;
            this.txtTutar.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtTutar.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtTutar.Properties.MaskSettings.Set("mask", "c");
            this.txtTutar.Size = new System.Drawing.Size(350, 40);
            this.txtTutar.TabIndex = 3;
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.labelControl3.Appearance.ForeColor = System.Drawing.Color.Gold;
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Appearance.Options.UseForeColor = true;
            this.labelControl3.Location = new System.Drawing.Point(38, 212);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(112, 17);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "TRANSFER TUTARI";
            // 
            // lueAlanHesap
            // 
            this.lueAlanHesap.Location = new System.Drawing.Point(438, 130);
            this.lueAlanHesap.Name = "lueAlanHesap";
            this.lueAlanHesap.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.lueAlanHesap.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lueAlanHesap.Properties.Appearance.ForeColor = System.Drawing.Color.White;
            this.lueAlanHesap.Properties.Appearance.Options.UseBackColor = true;
            this.lueAlanHesap.Properties.Appearance.Options.UseFont = true;
            this.lueAlanHesap.Properties.Appearance.Options.UseForeColor = true;
            this.lueAlanHesap.Properties.AppearanceDropDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.lueAlanHesap.Properties.AppearanceDropDown.ForeColor = System.Drawing.Color.White;
            this.lueAlanHesap.Properties.AppearanceDropDown.Options.UseBackColor = true;
            this.lueAlanHesap.Properties.AppearanceDropDown.Options.UseForeColor = true;
            this.lueAlanHesap.Properties.AutoHeight = false;
            this.lueAlanHesap.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.lueAlanHesap.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueAlanHesap.Properties.DataSource = this.tblAccountsBindingSource;
            this.lueAlanHesap.Properties.DisplayMember = "AccountName";
            this.lueAlanHesap.Properties.NullText = "Seçiniz...";
            this.lueAlanHesap.Properties.PopupView = this.gridLookUpEdit1View;
            this.lueAlanHesap.Properties.ValueMember = "AccountName";
            this.lueAlanHesap.Size = new System.Drawing.Size(350, 40);
            this.lueAlanHesap.TabIndex = 2;
            // 
            // tblAccountsBindingSource
            // 
            this.tblAccountsBindingSource.DataMember = "tbl_Accounts";
            this.tblAccountsBindingSource.DataSource = this.dbButceOtomasyonDataSet4;
            // 
            // dbButceOtomasyonDataSet4
            // 
            this.dbButceOtomasyonDataSet4.DataSetName = "DbButceOtomasyonDataSet4";
            this.dbButceOtomasyonDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridLookUpEdit1View
            // 
            this.gridLookUpEdit1View.Appearance.Row.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gridLookUpEdit1View.Appearance.Row.Options.UseFont = true;
            this.gridLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridLookUpEdit1View.Name = "gridLookUpEdit1View";
            this.gridLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.SpringGreen;
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(438, 107);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(117, 17);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "ALAN HESAP (Alıcı)";
            // 
            // lueGonderenHesap
            // 
            this.lueGonderenHesap.Location = new System.Drawing.Point(38, 130);
            this.lueGonderenHesap.Name = "lueGonderenHesap";
            this.lueGonderenHesap.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.lueGonderenHesap.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lueGonderenHesap.Properties.Appearance.ForeColor = System.Drawing.Color.White;
            this.lueGonderenHesap.Properties.Appearance.Options.UseBackColor = true;
            this.lueGonderenHesap.Properties.Appearance.Options.UseFont = true;
            this.lueGonderenHesap.Properties.Appearance.Options.UseForeColor = true;
            this.lueGonderenHesap.Properties.AppearanceDropDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.lueGonderenHesap.Properties.AppearanceDropDown.ForeColor = System.Drawing.Color.White;
            this.lueGonderenHesap.Properties.AppearanceDropDown.Options.UseBackColor = true;
            this.lueGonderenHesap.Properties.AppearanceDropDown.Options.UseForeColor = true;
            this.lueGonderenHesap.Properties.AutoHeight = false;
            this.lueGonderenHesap.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.lueGonderenHesap.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueGonderenHesap.Properties.DataSource = this.tblAccountsBindingSource1;
            this.lueGonderenHesap.Properties.DisplayMember = "AccountName";
            this.lueGonderenHesap.Properties.NullText = "Seçiniz...";
            this.lueGonderenHesap.Properties.PopupView = this.gridLookUpEdit2View;
            this.lueGonderenHesap.Properties.ValueMember = "AccountName";
            this.lueGonderenHesap.Size = new System.Drawing.Size(350, 40);
            this.lueGonderenHesap.TabIndex = 1;
            // 
            // tblAccountsBindingSource1
            // 
            this.tblAccountsBindingSource1.DataMember = "tbl_Accounts";
            this.tblAccountsBindingSource1.DataSource = this.dbButceOtomasyonDataSet5;
            // 
            // dbButceOtomasyonDataSet5
            // 
            this.dbButceOtomasyonDataSet5.DataSetName = "DbButceOtomasyonDataSet5";
            this.dbButceOtomasyonDataSet5.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridLookUpEdit2View
            // 
            this.gridLookUpEdit2View.Appearance.Row.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gridLookUpEdit2View.Appearance.Row.Options.UseFont = true;
            this.gridLookUpEdit2View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridLookUpEdit2View.Name = "gridLookUpEdit2View";
            this.gridLookUpEdit2View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridLookUpEdit2View.OptionsView.ShowGroupPanel = false;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Tomato;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(38, 107);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(155, 17);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "GÖNDEREN HESAP (Eksi)";
            // 
            // gridControl1
            // 
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 320);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(1200, 380);
            this.gridControl1.TabIndex = 1;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.gridView1.Appearance.Empty.Options.UseBackColor = true;
            this.gridView1.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.White;
            this.gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.gridView1.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridView1.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gridView1.Appearance.Row.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.gridView1.Appearance.Row.Options.UseBackColor = true;
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.Appearance.Row.Options.UseForeColor = true;
            this.gridView1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsEditForm.PopupEditFormWidth = 1000;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowIndicator = false;
            this.gridView1.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            this.gridView1.RowHeight = 40;
            this.gridView1.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.gridView1_RowCellStyle);
            // 
            // tbl_AccountsTableAdapter
            // 
            this.tbl_AccountsTableAdapter.ClearBeforeFill = true;
            // 
            // tbl_AccountsTableAdapter1
            // 
            this.tbl_AccountsTableAdapter1.ClearBeforeFill = true;
            // 
            // HesaplarArasıTransfer
            // 
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.gridControl1);
            this.Controls.Add(this.panelIslemler);
            this.Name = "HesaplarArasıTransfer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hesaplar Arası Transfer";
            this.Load += new System.EventHandler(this.HesaplarArasıTransfer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelIslemler)).EndInit();
            this.panelIslemler.ResumeLayout(false);
            this.panelIslemler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTutar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueAlanHesap.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblAccountsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dbButceOtomasyonDataSet4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueGonderenHesap.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblAccountsBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dbButceOtomasyonDataSet5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit2View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelIslemler;
        private DevExpress.XtraEditors.SeparatorControl separatorControl1;
        private DevExpress.XtraEditors.SimpleButton btnGonder;
        private DevExpress.XtraEditors.TextEdit txtAciklama;
        private DevExpress.XtraEditors.TextEdit txtTutar;
        private DevExpress.XtraEditors.GridLookUpEdit lueGonderenHesap;
        private DevExpress.XtraGrid.Views.Grid.GridView gridLookUpEdit2View;
        private DevExpress.XtraEditors.GridLookUpEdit lueAlanHesap;
        private DevExpress.XtraGrid.Views.Grid.GridView gridLookUpEdit1View;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DbButceOtomasyonDataSet4 dbButceOtomasyonDataSet4;
        private System.Windows.Forms.BindingSource tblAccountsBindingSource;
        private DbButceOtomasyonDataSet4TableAdapters.tbl_AccountsTableAdapter tbl_AccountsTableAdapter;
        private DbButceOtomasyonDataSet5 dbButceOtomasyonDataSet5;
        private System.Windows.Forms.BindingSource tblAccountsBindingSource1;
        private DbButceOtomasyonDataSet5TableAdapters.tbl_AccountsTableAdapter tbl_AccountsTableAdapter1;

        // Yeni Etiketler
        private DevExpress.XtraEditors.LabelControl labelControl1; // Gönderen
        private DevExpress.XtraEditors.LabelControl labelControl2; // Alan
        private DevExpress.XtraEditors.LabelControl labelControl3; // Tutar
        private DevExpress.XtraEditors.LabelControl labelControl4; // Açıklama
        private DevExpress.XtraEditors.LabelControl labelControl5; // Başlık
    }
}