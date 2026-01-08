namespace ButceYonetimOtomasyon.Forms
{
    partial class FrmLimitler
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
            this.panelSol = new DevExpress.XtraEditors.PanelControl();
            this.separatorControl1 = new DevExpress.XtraEditors.SeparatorControl();
            this.cmbEklemePeriyot = new DevExpress.XtraEditors.ComboBoxEdit();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.txtLimit = new DevExpress.XtraEditors.TextEdit();
            this.label2 = new System.Windows.Forms.Label();
            this.lueKategori = new DevExpress.XtraEditors.LookUpEdit();
            this.label1 = new System.Windows.Forms.Label();
            this.flowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.panelUst = new DevExpress.XtraEditors.PanelControl();
            this.btnFiltreHaftalik = new DevExpress.XtraEditors.SimpleButton();
            this.btnFiltreAylik = new DevExpress.XtraEditors.SimpleButton();
            this.btnFiltreTumu = new DevExpress.XtraEditors.SimpleButton();
            this.lblBaslik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.panelSol)).BeginInit();
            this.panelSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEklemePeriyot.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLimit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueKategori.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelUst)).BeginInit();
            this.panelUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSol
            // 
            this.panelSol.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this.panelSol.Appearance.Options.UseBackColor = true;
            this.panelSol.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSol.Controls.Add(this.separatorControl1);
            this.panelSol.Controls.Add(this.cmbEklemePeriyot);
            this.panelSol.Controls.Add(this.label4);
            this.panelSol.Controls.Add(this.label3);
            this.panelSol.Controls.Add(this.btnSil);
            this.panelSol.Controls.Add(this.btnKaydet);
            this.panelSol.Controls.Add(this.txtLimit);
            this.panelSol.Controls.Add(this.label2);
            this.panelSol.Controls.Add(this.lueKategori);
            this.panelSol.Controls.Add(this.label1);
            this.panelSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSol.Location = new System.Drawing.Point(0, 80);
            this.panelSol.Name = "panelSol";
            this.panelSol.Size = new System.Drawing.Size(380, 520);
            this.panelSol.TabIndex = 0;
            // 
            // separatorControl1
            // 
            this.separatorControl1.LineColor = System.Drawing.Color.Gray;
            this.separatorControl1.Location = new System.Drawing.Point(30, 360);
            this.separatorControl1.Name = "separatorControl1";
            this.separatorControl1.Size = new System.Drawing.Size(320, 23);
            this.separatorControl1.TabIndex = 100;
            // 
            // cmbEklemePeriyot
            // 
            this.cmbEklemePeriyot.Location = new System.Drawing.Point(30, 140);
            this.cmbEklemePeriyot.Name = "cmbEklemePeriyot";
            this.cmbEklemePeriyot.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.cmbEklemePeriyot.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbEklemePeriyot.Properties.Appearance.ForeColor = System.Drawing.Color.White;
            this.cmbEklemePeriyot.Properties.Appearance.Options.UseBackColor = true;
            this.cmbEklemePeriyot.Properties.Appearance.Options.UseFont = true;
            this.cmbEklemePeriyot.Properties.Appearance.Options.UseForeColor = true;
            this.cmbEklemePeriyot.Properties.AppearanceDropDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.cmbEklemePeriyot.Properties.AppearanceDropDown.ForeColor = System.Drawing.Color.White;
            this.cmbEklemePeriyot.Properties.AppearanceDropDown.Options.UseBackColor = true;
            this.cmbEklemePeriyot.Properties.AppearanceDropDown.Options.UseForeColor = true;
            this.cmbEklemePeriyot.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.cmbEklemePeriyot.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbEklemePeriyot.Properties.Items.AddRange(new object[] {
            "AYLIK",
            "HAFTALIK"});
            this.cmbEklemePeriyot.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbEklemePeriyot.Size = new System.Drawing.Size(320, 28);
            this.cmbEklemePeriyot.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Silver;
            this.label4.Location = new System.Drawing.Point(30, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 19);
            this.label4.TabIndex = 99;
            this.label4.Text = "Süre Seçimi :";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(30, 390);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(320, 80);
            this.label3.TabIndex = 6;
            this.label3.Text = "ℹ️ BİLGİ:\r\nSağ taraftaki karta tıklayarak o limiti düzenleyebilir veya silebilirsi" +
    "niz.\r\n\r\nLimitler harcamalarınızı kontrol etmeniz içindir.";
            // 
            // btnSil
            // 
            this.btnSil.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnSil.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSil.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSil.Appearance.Options.UseBackColor = true;
            this.btnSil.Appearance.Options.UseFont = true;
            this.btnSil.Appearance.Options.UseForeColor = true;
            this.btnSil.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnSil.AppearanceHovered.Options.UseBackColor = true;
            this.btnSil.AppearancePressed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSil.AppearancePressed.Options.UseBackColor = true;
            this.btnSil.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Location = new System.Drawing.Point(200, 290);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(150, 50);
            this.btnSil.TabIndex = 5;
            this.btnSil.Text = "SİL";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(180)))), ((int)(((byte)(100)))));
            this.btnKaydet.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Appearance.Options.UseBackColor = true;
            this.btnKaydet.Appearance.Options.UseFont = true;
            this.btnKaydet.Appearance.Options.UseForeColor = true;
            this.btnKaydet.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(220)))), ((int)(((byte)(120)))));
            this.btnKaydet.AppearanceHovered.Options.UseBackColor = true;
            this.btnKaydet.AppearancePressed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(140)))), ((int)(((byte)(80)))));
            this.btnKaydet.AppearancePressed.Options.UseBackColor = true;
            this.btnKaydet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.Location = new System.Drawing.Point(30, 290);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(160, 50);
            this.btnKaydet.TabIndex = 4;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // txtLimit
            // 
            this.txtLimit.Location = new System.Drawing.Point(30, 220);
            this.txtLimit.Name = "txtLimit";
            this.txtLimit.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.txtLimit.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.txtLimit.Properties.Appearance.ForeColor = System.Drawing.Color.Gold;
            this.txtLimit.Properties.Appearance.Options.UseBackColor = true;
            this.txtLimit.Properties.Appearance.Options.UseFont = true;
            this.txtLimit.Properties.Appearance.Options.UseForeColor = true;
            this.txtLimit.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.txtLimit.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtLimit.Properties.MaskSettings.Set("MaskManagerSignature", "allowNull=False");
            this.txtLimit.Properties.MaskSettings.Set("mask", "c");
            this.txtLimit.Size = new System.Drawing.Size(320, 32);
            this.txtLimit.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Silver;
            this.label2.Location = new System.Drawing.Point(30, 195);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "Limit Tutarı :";
            // 
            // lueKategori
            // 
            this.lueKategori.Location = new System.Drawing.Point(30, 60);
            this.lueKategori.Name = "lueKategori";
            this.lueKategori.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.lueKategori.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lueKategori.Properties.Appearance.ForeColor = System.Drawing.Color.White;
            this.lueKategori.Properties.Appearance.Options.UseBackColor = true;
            this.lueKategori.Properties.Appearance.Options.UseFont = true;
            this.lueKategori.Properties.Appearance.Options.UseForeColor = true;
            this.lueKategori.Properties.AppearanceDropDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.lueKategori.Properties.AppearanceDropDown.ForeColor = System.Drawing.Color.White;
            this.lueKategori.Properties.AppearanceDropDown.Options.UseBackColor = true;
            this.lueKategori.Properties.AppearanceDropDown.Options.UseForeColor = true;
            this.lueKategori.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.lueKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lueKategori.Properties.NullText = "Kategori Seçiniz...";
            this.lueKategori.Size = new System.Drawing.Size(320, 28);
            this.lueKategori.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Silver;
            this.label1.Location = new System.Drawing.Point(30, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kategori :";
            // 
            // flowPanel
            // 
            this.flowPanel.AutoScroll = true;
            this.flowPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.flowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowPanel.Location = new System.Drawing.Point(380, 80);
            this.flowPanel.Name = "flowPanel";
            this.flowPanel.Padding = new System.Windows.Forms.Padding(20);
            this.flowPanel.Size = new System.Drawing.Size(820, 520);
            this.flowPanel.TabIndex = 1;
            // 
            // panelUst
            // 
            this.panelUst.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.panelUst.Appearance.Options.UseBackColor = true;
            this.panelUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelUst.Controls.Add(this.btnFiltreHaftalik);
            this.panelUst.Controls.Add(this.btnFiltreAylik);
            this.panelUst.Controls.Add(this.btnFiltreTumu);
            this.panelUst.Controls.Add(this.lblBaslik);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(1200, 80);
            this.panelUst.TabIndex = 2;
            // 
            // btnFiltreHaftalik
            // 
            this.btnFiltreHaftalik.AllowFocus = false;
            this.btnFiltreHaftalik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFiltreHaftalik.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.btnFiltreHaftalik.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFiltreHaftalik.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.btnFiltreHaftalik.Appearance.Options.UseBackColor = true;
            this.btnFiltreHaftalik.Appearance.Options.UseFont = true;
            this.btnFiltreHaftalik.Appearance.Options.UseForeColor = true;
            this.btnFiltreHaftalik.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnFiltreHaftalik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltreHaftalik.Location = new System.Drawing.Point(1050, 20);
            this.btnFiltreHaftalik.Name = "btnFiltreHaftalik";
            this.btnFiltreHaftalik.Size = new System.Drawing.Size(110, 40);
            this.btnFiltreHaftalik.TabIndex = 3;
            this.btnFiltreHaftalik.Text = "HAFTALIK";
            this.btnFiltreHaftalik.Click += new System.EventHandler(this.FiltreButon_Click);
            // 
            // btnFiltreAylik
            // 
            this.btnFiltreAylik.AllowFocus = false;
            this.btnFiltreAylik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFiltreAylik.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.btnFiltreAylik.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFiltreAylik.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.btnFiltreAylik.Appearance.Options.UseBackColor = true;
            this.btnFiltreAylik.Appearance.Options.UseFont = true;
            this.btnFiltreAylik.Appearance.Options.UseForeColor = true;
            this.btnFiltreAylik.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnFiltreAylik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltreAylik.Location = new System.Drawing.Point(940, 20);
            this.btnFiltreAylik.Name = "btnFiltreAylik";
            this.btnFiltreAylik.Size = new System.Drawing.Size(100, 40);
            this.btnFiltreAylik.TabIndex = 2;
            this.btnFiltreAylik.Text = "AYLIK";
            this.btnFiltreAylik.Click += new System.EventHandler(this.FiltreButon_Click);
            // 
            // btnFiltreTumu
            // 
            this.btnFiltreTumu.AllowFocus = false;
            this.btnFiltreTumu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFiltreTumu.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.btnFiltreTumu.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFiltreTumu.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.btnFiltreTumu.Appearance.Options.UseBackColor = true;
            this.btnFiltreTumu.Appearance.Options.UseFont = true;
            this.btnFiltreTumu.Appearance.Options.UseForeColor = true;
            this.btnFiltreTumu.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnFiltreTumu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltreTumu.Location = new System.Drawing.Point(830, 20);
            this.btnFiltreTumu.Name = "btnFiltreTumu";
            this.btnFiltreTumu.Size = new System.Drawing.Size(100, 40);
            this.btnFiltreTumu.TabIndex = 1;
            this.btnFiltreTumu.Text = "TÜMÜ";
            this.btnFiltreTumu.Click += new System.EventHandler(this.FiltreButon_Click);
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(24, 25);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(262, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "HARCAMA LİMİTLERİ";
            // 
            // FrmLimitler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.flowPanel);
            this.Controls.Add(this.panelSol);
            this.Controls.Add(this.panelUst);
            this.Name = "FrmLimitler";
            this.Text = "Harcama Limitleri";
            this.Load += new System.EventHandler(this.FrmLimitler_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelSol)).EndInit();
            this.panelSol.ResumeLayout(false);
            this.panelSol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEklemePeriyot.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLimit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueKategori.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelUst)).EndInit();
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelSol;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.LookUpEdit lueKategori;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.TextEdit txtLimit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private DevExpress.XtraEditors.ComboBoxEdit cmbEklemePeriyot;
        private System.Windows.Forms.FlowLayoutPanel flowPanel;
        private DevExpress.XtraEditors.PanelControl panelUst;
        private System.Windows.Forms.Label lblBaslik;
        private DevExpress.XtraEditors.SeparatorControl separatorControl1;
        private DevExpress.XtraEditors.SimpleButton btnFiltreTumu;
        private DevExpress.XtraEditors.SimpleButton btnFiltreAylik;
        private DevExpress.XtraEditors.SimpleButton btnFiltreHaftalik;
    }
}