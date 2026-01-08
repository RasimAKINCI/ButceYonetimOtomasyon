namespace ButceYonetimOtomasyon.Forms
{
    partial class AnalizForm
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
            DevExpress.XtraCharts.SimpleDiagram simpleDiagram1 = new DevExpress.XtraCharts.SimpleDiagram();
            DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.DoughnutSeriesLabel doughnutSeriesLabel1 = new DevExpress.XtraCharts.DoughnutSeriesLabel();
            DevExpress.XtraCharts.DoughnutSeriesView doughnutSeriesView1 = new DevExpress.XtraCharts.DoughnutSeriesView();

            this.pnlUst = new DevExpress.XtraEditors.PanelControl();
            this.tglIslemTuru = new DevExpress.XtraEditors.ToggleSwitch();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.btnYillik = new DevExpress.XtraEditors.SimpleButton();
            this.btn6Aylik = new DevExpress.XtraEditors.SimpleButton();
            this.btn3Aylik = new DevExpress.XtraEditors.SimpleButton();
            this.btnAylik = new DevExpress.XtraEditors.SimpleButton();
            this.btnHaftalik = new DevExpress.XtraEditors.SimpleButton();
            this.btnGunluk = new DevExpress.XtraEditors.SimpleButton();
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.splitMain = new DevExpress.XtraEditors.SplitContainerControl();
            this.chartControl1 = new DevExpress.XtraCharts.ChartControl();
            this.lblToplamTutar = new DevExpress.XtraEditors.LabelControl();
            this.lblDonemBilgi = new DevExpress.XtraEditors.LabelControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tglIslemTuru.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel1)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel2)).BeginInit();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(simpleDiagram1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();

            // 
            // pnlUst
            // 
            this.pnlUst.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.pnlUst.Appearance.Options.UseBackColor = true;
            this.pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlUst.Controls.Add(this.tglIslemTuru);
            this.pnlUst.Controls.Add(this.labelControl2);
            this.pnlUst.Controls.Add(this.btnYillik);
            this.pnlUst.Controls.Add(this.btn6Aylik);
            this.pnlUst.Controls.Add(this.btn3Aylik);
            this.pnlUst.Controls.Add(this.btnAylik);
            this.pnlUst.Controls.Add(this.btnHaftalik);
            this.pnlUst.Controls.Add(this.btnGunluk);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1200, 90);
            this.pnlUst.TabIndex = 0;

            // 
            // tglIslemTuru
            // 
            this.tglIslemTuru.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tglIslemTuru.Location = new System.Drawing.Point(1000, 32);
            this.tglIslemTuru.Name = "tglIslemTuru";
            this.tglIslemTuru.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tglIslemTuru.Properties.Appearance.ForeColor = System.Drawing.Color.White;
            this.tglIslemTuru.Properties.Appearance.Options.UseFont = true;
            this.tglIslemTuru.Properties.Appearance.Options.UseForeColor = true;
            this.tglIslemTuru.Properties.OffText = "GİDERLER";
            this.tglIslemTuru.Properties.OnText = "GELİRLER";
            this.tglIslemTuru.Size = new System.Drawing.Size(180, 27);
            this.tglIslemTuru.TabIndex = 8;
            this.tglIslemTuru.Toggled += new System.EventHandler(this.tglIslemTuru_Toggled);

            // 
            // labelControl2
            // 
            this.labelControl2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(920, 34);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(71, 23);
            this.labelControl2.TabIndex = 7;
            this.labelControl2.Text = "Görünüm:";

            // 
            // BUTONLAR
            // 
            this.btnYillik.Location = new System.Drawing.Point(800, 30);
            this.btnYillik.Name = "btnYillik";
            this.btnYillik.Size = new System.Drawing.Size(90, 35);
            this.btnYillik.TabIndex = 6;
            this.btnYillik.Text = "YILLIK";
            this.btnYillik.Click += new System.EventHandler(this.FiltreButonu_Click);

            this.btn6Aylik.Location = new System.Drawing.Point(700, 30);
            this.btn6Aylik.Name = "btn6Aylik";
            this.btn6Aylik.Size = new System.Drawing.Size(90, 35);
            this.btn6Aylik.TabIndex = 5;
            this.btn6Aylik.Text = "6 AYLIK";
            this.btn6Aylik.Click += new System.EventHandler(this.FiltreButonu_Click);

            this.btn3Aylik.Location = new System.Drawing.Point(600, 30);
            this.btn3Aylik.Name = "btn3Aylik";
            this.btn3Aylik.Size = new System.Drawing.Size(90, 35);
            this.btn3Aylik.TabIndex = 4;
            this.btn3Aylik.Text = "3 AYLIK";
            this.btn3Aylik.Click += new System.EventHandler(this.FiltreButonu_Click);

            this.btnAylik.Location = new System.Drawing.Point(500, 30);
            this.btnAylik.Name = "btnAylik";
            this.btnAylik.Size = new System.Drawing.Size(90, 35);
            this.btnAylik.TabIndex = 3;
            this.btnAylik.Text = "BU AY";
            this.btnAylik.Click += new System.EventHandler(this.FiltreButonu_Click);

            this.btnHaftalik.Location = new System.Drawing.Point(400, 30);
            this.btnHaftalik.Name = "btnHaftalik";
            this.btnHaftalik.Size = new System.Drawing.Size(90, 35);
            this.btnHaftalik.TabIndex = 2;
            this.btnHaftalik.Text = "BU HAFTA";
            this.btnHaftalik.Click += new System.EventHandler(this.FiltreButonu_Click);

            this.btnGunluk.Location = new System.Drawing.Point(300, 30);
            this.btnGunluk.Name = "btnGunluk";
            this.btnGunluk.Size = new System.Drawing.Size(90, 35);
            this.btnGunluk.TabIndex = 1;
            this.btnGunluk.Text = "BUGÜN";
            this.btnGunluk.Click += new System.EventHandler(this.FiltreButonu_Click);

            // 
            // lblBaslik
            // 
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Appearance.Options.UseForeColor = true;
            this.lblBaslik.Location = new System.Drawing.Point(20, 25);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(262, 41);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "FİNANSAL ANALİZ";

            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 90);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.chartControl1);
            this.splitMain.Panel1.Controls.Add(this.lblToplamTutar);
            this.splitMain.Panel1.Controls.Add(this.lblDonemBilgi);
            this.splitMain.Panel1.Text = "Panel1";
            this.splitMain.Panel2.Controls.Add(this.gridControl1);
            this.splitMain.Panel2.Text = "Panel2";
            this.splitMain.Size = new System.Drawing.Size(1200, 610);
            this.splitMain.SplitterPosition = 650;
            this.splitMain.TabIndex = 1;

            // 
            // chartControl1
            // 
            this.chartControl1.AppearanceNameSerializable = "Dark Flat";
            this.chartControl1.BackColor = System.Drawing.Color.Transparent;
            this.chartControl1.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;

            this.chartControl1.Diagram = simpleDiagram1;
            this.chartControl1.Dock = System.Windows.Forms.DockStyle.Fill;

            // LEGEND GİZLİ
            this.chartControl1.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

            this.chartControl1.Location = new System.Drawing.Point(0, 0);
            this.chartControl1.Name = "chartControl1";

            // ETIKET AYARLARI
            doughnutSeriesLabel1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            doughnutSeriesLabel1.TextPattern = "{A}\n%{VP:p0}";
            doughnutSeriesLabel1.Position = DevExpress.XtraCharts.PieSeriesLabelPosition.Outside;
            series1.Label = doughnutSeriesLabel1;
            series1.Name = "Analiz";

            // --- FIRLAMA AYARLARI (BURAYI DÜZELTTİK) ---
            doughnutSeriesView1.ExplodeMode = DevExpress.XtraCharts.PieExplodeMode.UsePoints;
            doughnutSeriesView1.RuntimeExploding = true; // TIKLAYINCA FIRLAR

            doughnutSeriesView1.HoleRadiusPercent = 55;
            series1.View = doughnutSeriesView1;

            this.chartControl1.SeriesSerializable = new DevExpress.XtraCharts.Series[] { series1 };
            this.chartControl1.Size = new System.Drawing.Size(650, 470);
            this.chartControl1.TabIndex = 0;

            // 
            // lblToplamTutar
            // 
            this.lblToplamTutar.Appearance.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblToplamTutar.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblToplamTutar.Appearance.Options.UseFont = true;
            this.lblToplamTutar.Appearance.Options.UseForeColor = true;
            this.lblToplamTutar.Appearance.Options.UseTextOptions = true;
            this.lblToplamTutar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblToplamTutar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblToplamTutar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblToplamTutar.Location = new System.Drawing.Point(0, 470);
            this.lblToplamTutar.Name = "lblToplamTutar";
            this.lblToplamTutar.Size = new System.Drawing.Size(650, 110);
            this.lblToplamTutar.TabIndex = 1;
            this.lblToplamTutar.Text = "0.00 TL";

            // 
            // lblDonemBilgi
            // 
            this.lblDonemBilgi.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDonemBilgi.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblDonemBilgi.Appearance.Options.UseFont = true;
            this.lblDonemBilgi.Appearance.Options.UseForeColor = true;
            this.lblDonemBilgi.Appearance.Options.UseTextOptions = true;
            this.lblDonemBilgi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblDonemBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDonemBilgi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDonemBilgi.Location = new System.Drawing.Point(0, 580);
            this.lblDonemBilgi.Name = "lblDonemBilgi";
            this.lblDonemBilgi.Size = new System.Drawing.Size(650, 30);
            this.lblDonemBilgi.TabIndex = 2;
            this.lblDonemBilgi.Text = "SEÇİLEN DÖNEM TOPLAMI";

            // 
            // gridControl1
            // 
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(540, 610);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});

            // 
            // gridView1
            // 
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowIndicator = false;

            // 
            // AnalizForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlUst);
            this.Name = "AnalizForm";
            this.Text = "Detaylı Gider Analizi";
            this.Load += new System.EventHandler(this.AnalizForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tglIslemTuru.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel1)).EndInit();
            this.splitMain.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain.Panel2)).EndInit();
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(simpleDiagram1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.SimpleButton btnYillik;
        private DevExpress.XtraEditors.SimpleButton btn6Aylik;
        private DevExpress.XtraEditors.SimpleButton btn3Aylik;
        private DevExpress.XtraEditors.SimpleButton btnAylik;
        private DevExpress.XtraEditors.SimpleButton btnHaftalik;
        private DevExpress.XtraEditors.SimpleButton btnGunluk;
        private DevExpress.XtraEditors.SplitContainerControl splitMain;
        private DevExpress.XtraCharts.ChartControl chartControl1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.LabelControl lblToplamTutar;
        private DevExpress.XtraEditors.LabelControl lblDonemBilgi;
        private DevExpress.XtraEditors.ToggleSwitch tglIslemTuru;
        private DevExpress.XtraEditors.LabelControl labelControl2;
    }
}