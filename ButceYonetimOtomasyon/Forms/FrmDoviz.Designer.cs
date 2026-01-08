namespace ButceYonetimOtomasyon.Forms
{
    partial class FrmDoviz
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Timer timerTicker; // Timer eklendi

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelUst = new System.Windows.Forms.Panel();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlDolar = new DevExpress.XtraEditors.PanelControl();
            this.lblDolarMakas = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDolarSatis = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDolarAlis = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelDolarBaslik = new System.Windows.Forms.Label();
            this.pnlEuro = new DevExpress.XtraEditors.PanelControl();
            this.lblEuroMakas = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblEuroSatis = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblEuroAlis = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.labelEuroBaslik = new System.Windows.Forms.Label();
            this.pnlSterlin = new DevExpress.XtraEditors.PanelControl();
            this.lblSterlinMakas = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblSterlinSatis = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblSterlinAlis = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.labelSterlinBaslik = new System.Windows.Forms.Label();
            this.pnlAlt = new DevExpress.XtraEditors.PanelControl();
            this.lblSonucAciklama = new System.Windows.Forms.Label();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.btnHesapla = new DevExpress.XtraEditors.SimpleButton();
            this.cmbParaBirimi = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtMiktar = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.label12 = new System.Windows.Forms.Label();
            this.pnlTicker = new System.Windows.Forms.Panel();
            this.lblTicker = new System.Windows.Forms.Label();
            this.timerTicker = new System.Windows.Forms.Timer(this.components);
            this.panelUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDolar)).BeginInit();
            this.pnlDolar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlEuro)).BeginInit();
            this.pnlEuro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSterlin)).BeginInit();
            this.pnlSterlin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).BeginInit();
            this.pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbParaBirimi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMiktar.Properties)).BeginInit();
            this.pnlTicker.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelUst
            // 
            this.panelUst.BackColor = System.Drawing.Color.Transparent;
            this.panelUst.Controls.Add(this.btnYenile);
            this.panelUst.Controls.Add(this.lblTarih);
            this.panelUst.Controls.Add(this.lblBaslik);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(900, 73);
            this.panelUst.TabIndex = 0;
            // 
            // btnYenile
            // 
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnYenile.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenile.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Appearance.Options.UseBackColor = true;
            this.btnYenile.Appearance.Options.UseFont = true;
            this.btnYenile.Appearance.Options.UseForeColor = true;
            this.btnYenile.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.Location = new System.Drawing.Point(757, 20);
            this.btnYenile.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(127, 37);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "VERİLERİ TAZELE";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTarih.ForeColor = System.Drawing.Color.Silver;
            this.lblTarih.Location = new System.Drawing.Point(276, 38);
            this.lblTarih.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(93, 19);
            this.lblTarih.TabIndex = 1;
            this.lblTarih.Text = "Son Veri: --:--";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(15, 16);
            this.lblBaslik.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(257, 45);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "PİYASA EKRANI";
            // 
            // pnlDolar
            // 
            this.pnlDolar.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.pnlDolar.Appearance.Options.UseBackColor = true;
            this.pnlDolar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlDolar.Controls.Add(this.lblDolarMakas);
            this.pnlDolar.Controls.Add(this.label3);
            this.pnlDolar.Controls.Add(this.lblDolarSatis);
            this.pnlDolar.Controls.Add(this.label2);
            this.pnlDolar.Controls.Add(this.lblDolarAlis);
            this.pnlDolar.Controls.Add(this.label1);
            this.pnlDolar.Controls.Add(this.labelDolarBaslik);
            this.pnlDolar.Location = new System.Drawing.Point(22, 109);
            this.pnlDolar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlDolar.Name = "pnlDolar";
            this.pnlDolar.Size = new System.Drawing.Size(270, 195);
            this.pnlDolar.TabIndex = 1;
            // 
            // lblDolarMakas
            // 
            this.lblDolarMakas.AutoSize = true;
            this.lblDolarMakas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDolarMakas.ForeColor = System.Drawing.Color.Gray;
            this.lblDolarMakas.Location = new System.Drawing.Point(19, 170);
            this.lblDolarMakas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDolarMakas.Name = "lblDolarMakas";
            this.lblDolarMakas.Size = new System.Drawing.Size(111, 15);
            this.lblDolarMakas.TabIndex = 6;
            this.lblDolarMakas.Text = "Makas Aralığı: 0.000";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(127)))));
            this.label3.Location = new System.Drawing.Point(224, 12);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 32);
            this.label3.TabIndex = 5;
            this.label3.Text = "▲";
            // 
            // lblDolarSatis
            // 
            this.lblDolarSatis.Font = new System.Drawing.Font("Arial Black", 26F, System.Drawing.FontStyle.Bold);
            this.lblDolarSatis.ForeColor = System.Drawing.Color.White;
            this.lblDolarSatis.Location = new System.Drawing.Point(15, 122);
            this.lblDolarSatis.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDolarSatis.Name = "lblDolarSatis";
            this.lblDolarSatis.Size = new System.Drawing.Size(240, 45);
            this.lblDolarSatis.TabIndex = 4;
            this.lblDolarSatis.Text = "00,0000";
            this.lblDolarSatis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(127)))));
            this.label2.Location = new System.Drawing.Point(19, 106);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 19);
            this.label2.TabIndex = 3;
            this.label2.Text = "BANKA SATIŞ";
            // 
            // lblDolarAlis
            // 
            this.lblDolarAlis.Font = new System.Drawing.Font("Arial Black", 26F, System.Drawing.FontStyle.Bold);
            this.lblDolarAlis.ForeColor = System.Drawing.Color.White;
            this.lblDolarAlis.Location = new System.Drawing.Point(15, 61);
            this.lblDolarAlis.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDolarAlis.Name = "lblDolarAlis";
            this.lblDolarAlis.Size = new System.Drawing.Size(240, 45);
            this.lblDolarAlis.TabIndex = 2;
            this.lblDolarAlis.Text = "00,0000";
            this.lblDolarAlis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(127)))));
            this.label1.Location = new System.Drawing.Point(19, 45);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "BANKA ALIŞ";
            // 
            // labelDolarBaslik
            // 
            this.labelDolarBaslik.AutoSize = true;
            this.labelDolarBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelDolarBaslik.ForeColor = System.Drawing.Color.White;
            this.labelDolarBaslik.Location = new System.Drawing.Point(15, 16);
            this.labelDolarBaslik.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDolarBaslik.Name = "labelDolarBaslik";
            this.labelDolarBaslik.Size = new System.Drawing.Size(104, 25);
            this.labelDolarBaslik.TabIndex = 0;
            this.labelDolarBaslik.Text = "USD / TRY";
            // 
            // pnlEuro
            // 
            this.pnlEuro.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.pnlEuro.Appearance.Options.UseBackColor = true;
            this.pnlEuro.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlEuro.Controls.Add(this.lblEuroMakas);
            this.pnlEuro.Controls.Add(this.label4);
            this.pnlEuro.Controls.Add(this.lblEuroSatis);
            this.pnlEuro.Controls.Add(this.label5);
            this.pnlEuro.Controls.Add(this.lblEuroAlis);
            this.pnlEuro.Controls.Add(this.label7);
            this.pnlEuro.Controls.Add(this.labelEuroBaslik);
            this.pnlEuro.Location = new System.Drawing.Point(308, 109);
            this.pnlEuro.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlEuro.Name = "pnlEuro";
            this.pnlEuro.Size = new System.Drawing.Size(270, 195);
            this.pnlEuro.TabIndex = 2;
            // 
            // lblEuroMakas
            // 
            this.lblEuroMakas.AutoSize = true;
            this.lblEuroMakas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEuroMakas.ForeColor = System.Drawing.Color.Gray;
            this.lblEuroMakas.Location = new System.Drawing.Point(19, 170);
            this.lblEuroMakas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEuroMakas.Name = "lblEuroMakas";
            this.lblEuroMakas.Size = new System.Drawing.Size(111, 15);
            this.lblEuroMakas.TabIndex = 7;
            this.lblEuroMakas.Text = "Makas Aralığı: 0.000";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.label4.Location = new System.Drawing.Point(224, 12);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 32);
            this.label4.TabIndex = 6;
            this.label4.Text = "▲";
            // 
            // lblEuroSatis
            // 
            this.lblEuroSatis.Font = new System.Drawing.Font("Arial Black", 26F, System.Drawing.FontStyle.Bold);
            this.lblEuroSatis.ForeColor = System.Drawing.Color.White;
            this.lblEuroSatis.Location = new System.Drawing.Point(15, 122);
            this.lblEuroSatis.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEuroSatis.Name = "lblEuroSatis";
            this.lblEuroSatis.Size = new System.Drawing.Size(240, 45);
            this.lblEuroSatis.TabIndex = 4;
            this.lblEuroSatis.Text = "00,0000";
            this.lblEuroSatis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.label5.Location = new System.Drawing.Point(19, 106);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 19);
            this.label5.TabIndex = 3;
            this.label5.Text = "BANKA SATIŞ";
            // 
            // lblEuroAlis
            // 
            this.lblEuroAlis.Font = new System.Drawing.Font("Arial Black", 26F, System.Drawing.FontStyle.Bold);
            this.lblEuroAlis.ForeColor = System.Drawing.Color.White;
            this.lblEuroAlis.Location = new System.Drawing.Point(15, 61);
            this.lblEuroAlis.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEuroAlis.Name = "lblEuroAlis";
            this.lblEuroAlis.Size = new System.Drawing.Size(240, 45);
            this.lblEuroAlis.TabIndex = 2;
            this.lblEuroAlis.Text = "00,0000";
            this.lblEuroAlis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.label7.Location = new System.Drawing.Point(19, 45);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 19);
            this.label7.TabIndex = 1;
            this.label7.Text = "BANKA ALIŞ";
            // 
            // labelEuroBaslik
            // 
            this.labelEuroBaslik.AutoSize = true;
            this.labelEuroBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelEuroBaslik.ForeColor = System.Drawing.Color.White;
            this.labelEuroBaslik.Location = new System.Drawing.Point(15, 16);
            this.labelEuroBaslik.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelEuroBaslik.Name = "labelEuroBaslik";
            this.labelEuroBaslik.Size = new System.Drawing.Size(101, 25);
            this.labelEuroBaslik.TabIndex = 0;
            this.labelEuroBaslik.Text = "EUR / TRY";
            // 
            // pnlSterlin
            // 
            this.pnlSterlin.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(45)))));
            this.pnlSterlin.Appearance.Options.UseBackColor = true;
            this.pnlSterlin.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlSterlin.Controls.Add(this.lblSterlinMakas);
            this.pnlSterlin.Controls.Add(this.label6);
            this.pnlSterlin.Controls.Add(this.lblSterlinSatis);
            this.pnlSterlin.Controls.Add(this.label9);
            this.pnlSterlin.Controls.Add(this.lblSterlinAlis);
            this.pnlSterlin.Controls.Add(this.label11);
            this.pnlSterlin.Controls.Add(this.labelSterlinBaslik);
            this.pnlSterlin.Location = new System.Drawing.Point(592, 109);
            this.pnlSterlin.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlSterlin.Name = "pnlSterlin";
            this.pnlSterlin.Size = new System.Drawing.Size(270, 195);
            this.pnlSterlin.TabIndex = 3;
            // 
            // lblSterlinMakas
            // 
            this.lblSterlinMakas.AutoSize = true;
            this.lblSterlinMakas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSterlinMakas.ForeColor = System.Drawing.Color.Gray;
            this.lblSterlinMakas.Location = new System.Drawing.Point(19, 170);
            this.lblSterlinMakas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSterlinMakas.Name = "lblSterlinMakas";
            this.lblSterlinMakas.Size = new System.Drawing.Size(111, 15);
            this.lblSterlinMakas.TabIndex = 8;
            this.lblSterlinMakas.Text = "Makas Aralığı: 0.000";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Orchid;
            this.label6.Location = new System.Drawing.Point(224, 12);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 32);
            this.label6.TabIndex = 7;
            this.label6.Text = "▲";
            // 
            // lblSterlinSatis
            // 
            this.lblSterlinSatis.Font = new System.Drawing.Font("Arial Black", 26F, System.Drawing.FontStyle.Bold);
            this.lblSterlinSatis.ForeColor = System.Drawing.Color.White;
            this.lblSterlinSatis.Location = new System.Drawing.Point(15, 122);
            this.lblSterlinSatis.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSterlinSatis.Name = "lblSterlinSatis";
            this.lblSterlinSatis.Size = new System.Drawing.Size(240, 45);
            this.lblSterlinSatis.TabIndex = 4;
            this.lblSterlinSatis.Text = "00,0000";
            this.lblSterlinSatis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Orchid;
            this.label9.Location = new System.Drawing.Point(19, 106);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(95, 19);
            this.label9.TabIndex = 3;
            this.label9.Text = "BANKA SATIŞ";
            // 
            // lblSterlinAlis
            // 
            this.lblSterlinAlis.Font = new System.Drawing.Font("Arial Black", 26F, System.Drawing.FontStyle.Bold);
            this.lblSterlinAlis.ForeColor = System.Drawing.Color.White;
            this.lblSterlinAlis.Location = new System.Drawing.Point(15, 61);
            this.lblSterlinAlis.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSterlinAlis.Name = "lblSterlinAlis";
            this.lblSterlinAlis.Size = new System.Drawing.Size(240, 45);
            this.lblSterlinAlis.TabIndex = 2;
            this.lblSterlinAlis.Text = "00,0000";
            this.lblSterlinAlis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Orchid;
            this.label11.Location = new System.Drawing.Point(19, 45);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(87, 19);
            this.label11.TabIndex = 1;
            this.label11.Text = "BANKA ALIŞ";
            // 
            // labelSterlinBaslik
            // 
            this.labelSterlinBaslik.AutoSize = true;
            this.labelSterlinBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelSterlinBaslik.ForeColor = System.Drawing.Color.White;
            this.labelSterlinBaslik.Location = new System.Drawing.Point(15, 16);
            this.labelSterlinBaslik.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelSterlinBaslik.Name = "labelSterlinBaslik";
            this.labelSterlinBaslik.Size = new System.Drawing.Size(103, 25);
            this.labelSterlinBaslik.TabIndex = 0;
            this.labelSterlinBaslik.Text = "GBP / TRY";
            // 
            // pnlAlt
            // 
            this.pnlAlt.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.pnlAlt.Appearance.Options.UseBackColor = true;
            this.pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAlt.Controls.Add(this.lblSonucAciklama);
            this.pnlAlt.Controls.Add(this.lblSonuc);
            this.pnlAlt.Controls.Add(this.btnHesapla);
            this.pnlAlt.Controls.Add(this.cmbParaBirimi);
            this.pnlAlt.Controls.Add(this.txtMiktar);
            this.pnlAlt.Controls.Add(this.labelControl1);
            this.pnlAlt.Controls.Add(this.label12);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 309);
            this.pnlAlt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(900, 179);
            this.pnlAlt.TabIndex = 4;
            // 
            // lblSonucAciklama
            // 
            this.lblSonucAciklama.AutoSize = true;
            this.lblSonucAciklama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSonucAciklama.ForeColor = System.Drawing.Color.Gray;
            this.lblSonucAciklama.Location = new System.Drawing.Point(450, 114);
            this.lblSonucAciklama.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSonucAciklama.Name = "lblSonucAciklama";
            this.lblSonucAciklama.Size = new System.Drawing.Size(125, 19);
            this.lblSonucAciklama.TabIndex = 7;
            this.lblSonucAciklama.Text = "Hesaplama Sonucu";
            // 
            // lblSonuc
            // 
            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Font = new System.Drawing.Font("Arial Black", 36F, System.Drawing.FontStyle.Bold);
            this.lblSonuc.ForeColor = System.Drawing.Color.Gold;
            this.lblSonuc.Location = new System.Drawing.Point(442, 45);
            this.lblSonuc.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new System.Drawing.Size(189, 68);
            this.lblSonuc.TabIndex = 6;
            this.lblSonuc.Text = "0,00 ₺";
            // 
            // btnHesapla
            // 
            this.btnHesapla.Appearance.BackColor = System.Drawing.Color.Gold;
            this.btnHesapla.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnHesapla.Appearance.ForeColor = System.Drawing.Color.Black;
            this.btnHesapla.Appearance.Options.UseBackColor = true;
            this.btnHesapla.Appearance.Options.UseFont = true;
            this.btnHesapla.Appearance.Options.UseForeColor = true;
            this.btnHesapla.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnHesapla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHesapla.Location = new System.Drawing.Point(262, 65);
            this.btnHesapla.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(135, 41);
            this.btnHesapla.TabIndex = 4;
            this.btnHesapla.Text = "HESAPLA ►";
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);
            // 
            // cmbParaBirimi
            // 
            this.cmbParaBirimi.EditValue = "Dolar -> TL";
            this.cmbParaBirimi.Location = new System.Drawing.Point(30, 89);
            this.cmbParaBirimi.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbParaBirimi.Name = "cmbParaBirimi";
            this.cmbParaBirimi.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(65)))));
            this.cmbParaBirimi.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbParaBirimi.Properties.Appearance.ForeColor = System.Drawing.Color.White;
            this.cmbParaBirimi.Properties.Appearance.Options.UseBackColor = true;
            this.cmbParaBirimi.Properties.Appearance.Options.UseFont = true;
            this.cmbParaBirimi.Properties.Appearance.Options.UseForeColor = true;
            this.cmbParaBirimi.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.cmbParaBirimi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbParaBirimi.Properties.Items.AddRange(new object[] {
            "Dolar -> TL",
            "Euro -> TL",
            "TL -> Dolar",
            "TL -> Euro"});
            this.cmbParaBirimi.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbParaBirimi.Size = new System.Drawing.Size(210, 36);
            this.cmbParaBirimi.TabIndex = 3;
            // 
            // txtMiktar
            // 
            this.txtMiktar.Location = new System.Drawing.Point(30, 53);
            this.txtMiktar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(65)))));
            this.txtMiktar.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtMiktar.Properties.Appearance.ForeColor = System.Drawing.Color.White;
            this.txtMiktar.Properties.Appearance.Options.UseBackColor = true;
            this.txtMiktar.Properties.Appearance.Options.UseFont = true;
            this.txtMiktar.Properties.Appearance.Options.UseForeColor = true;
            this.txtMiktar.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.txtMiktar.Properties.Mask.EditMask = "n2";
            this.txtMiktar.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtMiktar.Size = new System.Drawing.Size(210, 36);
            this.txtMiktar.TabIndex = 2;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(30, 32);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(102, 17);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "Çevrilecek Miktar:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(26, 4);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(181, 25);
            this.label12.TabIndex = 0;
            this.label12.Text = "HIZLI HESAPLAMA";
            // 
            // pnlTicker
            // 
            this.pnlTicker.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.pnlTicker.Controls.Add(this.lblTicker);
            this.pnlTicker.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTicker.Location = new System.Drawing.Point(0, 73);
            this.pnlTicker.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlTicker.Name = "pnlTicker";
            this.pnlTicker.Size = new System.Drawing.Size(900, 28);
            this.pnlTicker.TabIndex = 5;
            // 
            // lblTicker
            // 
            this.lblTicker.AutoSize = true;
            this.lblTicker.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTicker.ForeColor = System.Drawing.Color.Gold;
            this.lblTicker.Location = new System.Drawing.Point(9, 4);
            this.lblTicker.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTicker.Name = "lblTicker";
            this.lblTicker.Size = new System.Drawing.Size(126, 19);
            this.lblTicker.TabIndex = 0;
            this.lblTicker.Text = "Veriler Bekleniyor...";
            // 
            // timerTicker
            // 
            this.timerTicker.Tick += new System.EventHandler(this.timerTicker_Tick);
            // 
            // FrmDoviz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(900, 488);
            this.Controls.Add(this.pnlTicker);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlSterlin);
            this.Controls.Add(this.pnlEuro);
            this.Controls.Add(this.pnlDolar);
            this.Controls.Add(this.panelUst);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmDoviz";
            this.Text = "Canlı Piyasa Ekranı";
            this.Load += new System.EventHandler(this.FrmDoviz_Load);
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlDolar)).EndInit();
            this.pnlDolar.ResumeLayout(false);
            this.pnlDolar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlEuro)).EndInit();
            this.pnlEuro.ResumeLayout(false);
            this.pnlEuro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSterlin)).EndInit();
            this.pnlSterlin.ResumeLayout(false);
            this.pnlSterlin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbParaBirimi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMiktar.Properties)).EndInit();
            this.pnlTicker.ResumeLayout(false);
            this.pnlTicker.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblTarih;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.PanelControl pnlDolar;
        private System.Windows.Forms.Label labelDolarBaslik;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDolarAlis;
        private System.Windows.Forms.Label lblDolarSatis;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.PanelControl pnlEuro;
        private System.Windows.Forms.Label lblEuroSatis;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblEuroAlis;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label labelEuroBaslik;
        private DevExpress.XtraEditors.PanelControl pnlSterlin;
        private System.Windows.Forms.Label lblSterlinSatis;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblSterlinAlis;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label labelSterlinBaslik;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private System.Windows.Forms.Label label12;
        private DevExpress.XtraEditors.TextEdit txtMiktar;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.SimpleButton btnHesapla;
        private DevExpress.XtraEditors.ComboBoxEdit cmbParaBirimi;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.Label lblSonucAciklama;
        private System.Windows.Forms.Panel pnlTicker;
        private System.Windows.Forms.Label lblTicker;
        private System.Windows.Forms.Label lblDolarMakas;
        private System.Windows.Forms.Label lblEuroMakas;
        private System.Windows.Forms.Label lblSterlinMakas;
    }
}