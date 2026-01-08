namespace ButceYonetimOtomasyon.Forms
{
    partial class FrmAnaliz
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
            this.panelUst = new System.Windows.Forms.Panel();
            this.btnYil = new DevExpress.XtraEditors.SimpleButton();
            this.btnAy = new DevExpress.XtraEditors.SimpleButton();
            this.btnHafta = new DevExpress.XtraEditors.SimpleButton();
            this.btnBugun = new DevExpress.XtraEditors.SimpleButton();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.panelBilgi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblOran = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblTasarruf = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblGider = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblGelir = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.chartAnaliz = new DevExpress.XtraCharts.ChartControl();
            this.pnlAltYorum = new System.Windows.Forms.Panel();
            this.lblYorum = new System.Windows.Forms.Label();
            this.panelUst.SuspendLayout();
            this.panelBilgi.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAnaliz)).BeginInit();
            this.pnlAltYorum.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelUst
            // 
            this.panelUst.Controls.Add(this.btnYil);
            this.panelUst.Controls.Add(this.btnAy);
            this.panelUst.Controls.Add(this.btnHafta);
            this.panelUst.Controls.Add(this.btnBugun);
            this.panelUst.Controls.Add(this.lblBaslik);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(1200, 70);
            this.panelUst.TabIndex = 0;
            // 
            // btnYil
            // 
            this.btnYil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYil.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.btnYil.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYil.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnYil.Appearance.Options.UseBackColor = true;
            this.btnYil.Appearance.Options.UseFont = true;
            this.btnYil.Appearance.Options.UseForeColor = true;
            this.btnYil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYil.Location = new System.Drawing.Point(1088, 18);
            this.btnYil.Name = "btnYil";
            this.btnYil.Size = new System.Drawing.Size(100, 35);
            this.btnYil.TabIndex = 4;
            this.btnYil.Text = "Yıllık";
            this.btnYil.Click += new System.EventHandler(this.btnYil_Click);
            // 
            // btnAy
            // 
            this.btnAy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAy.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.btnAy.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAy.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnAy.Appearance.Options.UseBackColor = true;
            this.btnAy.Appearance.Options.UseFont = true;
            this.btnAy.Appearance.Options.UseForeColor = true;
            this.btnAy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAy.Location = new System.Drawing.Point(982, 18);
            this.btnAy.Name = "btnAy";
            this.btnAy.Size = new System.Drawing.Size(100, 35);
            this.btnAy.TabIndex = 3;
            this.btnAy.Text = "Aylık";
            this.btnAy.Click += new System.EventHandler(this.btnAy_Click);
            // 
            // btnHafta
            // 
            this.btnHafta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHafta.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.btnHafta.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHafta.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnHafta.Appearance.Options.UseBackColor = true;
            this.btnHafta.Appearance.Options.UseFont = true;
            this.btnHafta.Appearance.Options.UseForeColor = true;
            this.btnHafta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHafta.Location = new System.Drawing.Point(876, 18);
            this.btnHafta.Name = "btnHafta";
            this.btnHafta.Size = new System.Drawing.Size(100, 35);
            this.btnHafta.TabIndex = 2;
            this.btnHafta.Text = "Haftalık";
            this.btnHafta.Click += new System.EventHandler(this.btnHafta_Click);
            // 
            // btnBugun
            // 
            this.btnBugun.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBugun.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.btnBugun.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBugun.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnBugun.Appearance.Options.UseBackColor = true;
            this.btnBugun.Appearance.Options.UseFont = true;
            this.btnBugun.Appearance.Options.UseForeColor = true;
            this.btnBugun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBugun.Location = new System.Drawing.Point(770, 18);
            this.btnBugun.Name = "btnBugun";
            this.btnBugun.Size = new System.Drawing.Size(100, 35);
            this.btnBugun.TabIndex = 1;
            this.btnBugun.Text = "Günlük";
            this.btnBugun.Click += new System.EventHandler(this.btnBugun_Click);
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(12, 13);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(437, 46);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Analiz ve Tasarruf Paneli";
            // 
            // panelBilgi
            // 
            this.panelBilgi.ColumnCount = 4;
            this.panelBilgi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panelBilgi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panelBilgi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panelBilgi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panelBilgi.Controls.Add(this.pnlCard4, 3, 0);
            this.panelBilgi.Controls.Add(this.pnlCard3, 2, 0);
            this.panelBilgi.Controls.Add(this.pnlCard2, 1, 0);
            this.panelBilgi.Controls.Add(this.pnlCard1, 0, 0);
            this.panelBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBilgi.Location = new System.Drawing.Point(0, 70);
            this.panelBilgi.Name = "panelBilgi";
            this.panelBilgi.Padding = new System.Windows.Forms.Padding(10);
            this.panelBilgi.RowCount = 1;
            this.panelBilgi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelBilgi.Size = new System.Drawing.Size(1200, 130);
            this.panelBilgi.TabIndex = 1;
            // 
            // pnlCard4
            // 
            this.pnlCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.pnlCard4.Controls.Add(this.lblOran);
            this.pnlCard4.Controls.Add(this.label8);
            this.pnlCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard4.Location = new System.Drawing.Point(898, 13);
            this.pnlCard4.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(289, 104);
            this.pnlCard4.TabIndex = 3;
            // 
            // lblOran
            // 
            this.lblOran.AutoSize = true;
            this.lblOran.BackColor = System.Drawing.Color.Transparent;
            this.lblOran.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblOran.ForeColor = System.Drawing.Color.White;
            this.lblOran.Location = new System.Drawing.Point(10, 40);
            this.lblOran.Name = "lblOran";
            this.lblOran.Size = new System.Drawing.Size(60, 41);
            this.lblOran.TabIndex = 1;
            this.lblOran.Text = "%0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label8.ForeColor = System.Drawing.Color.LightGray;
            this.label8.Location = new System.Drawing.Point(10, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(150, 23);
            this.label8.TabIndex = 0;
            this.label8.Text = "TASARRUF ORANI";
            // 
            // pnlCard3
            // 
            this.pnlCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.pnlCard3.Controls.Add(this.lblTasarruf);
            this.pnlCard3.Controls.Add(this.label6);
            this.pnlCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard3.Location = new System.Drawing.Point(603, 13);
            this.pnlCard3.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(282, 104);
            this.pnlCard3.TabIndex = 2;
            // 
            // lblTasarruf
            // 
            this.lblTasarruf.AutoSize = true;
            this.lblTasarruf.BackColor = System.Drawing.Color.Transparent;
            this.lblTasarruf.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTasarruf.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblTasarruf.Location = new System.Drawing.Point(10, 40);
            this.lblTasarruf.Name = "lblTasarruf";
            this.lblTasarruf.Size = new System.Drawing.Size(96, 41);
            this.lblTasarruf.TabIndex = 1;
            this.lblTasarruf.Text = "₺0,00";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label6.ForeColor = System.Drawing.Color.LightGray;
            this.label6.Location = new System.Drawing.Point(10, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(127, 23);
            this.label6.TabIndex = 0;
            this.label6.Text = "NET TASARRUF";
            // 
            // pnlCard2
            // 
            this.pnlCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.pnlCard2.Controls.Add(this.lblGider);
            this.pnlCard2.Controls.Add(this.label4);
            this.pnlCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard2.Location = new System.Drawing.Point(308, 13);
            this.pnlCard2.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(282, 104);
            this.pnlCard2.TabIndex = 1;
            // 
            // lblGider
            // 
            this.lblGider.AutoSize = true;
            this.lblGider.BackColor = System.Drawing.Color.Transparent;
            this.lblGider.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblGider.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
            this.lblGider.Location = new System.Drawing.Point(10, 40);
            this.lblGider.Name = "lblGider";
            this.lblGider.Size = new System.Drawing.Size(96, 41);
            this.lblGider.TabIndex = 1;
            this.lblGider.Text = "₺0,00";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label4.ForeColor = System.Drawing.Color.LightGray;
            this.label4.Location = new System.Drawing.Point(10, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 23);
            this.label4.TabIndex = 0;
            this.label4.Text = "TOPLAM GİDER";
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.pnlCard1.Controls.Add(this.lblGelir);
            this.pnlCard1.Controls.Add(this.label1);
            this.pnlCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard1.Location = new System.Drawing.Point(13, 13);
            this.pnlCard1.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(282, 104);
            this.pnlCard1.TabIndex = 0;
            // 
            // lblGelir
            // 
            this.lblGelir.AutoSize = true;
            this.lblGelir.BackColor = System.Drawing.Color.Transparent;
            this.lblGelir.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblGelir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(127)))));
            this.lblGelir.Location = new System.Drawing.Point(10, 40);
            this.lblGelir.Name = "lblGelir";
            this.lblGelir.Size = new System.Drawing.Size(96, 41);
            this.lblGelir.TabIndex = 1;
            this.lblGelir.Text = "₺0,00";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.LightGray;
            this.label1.Location = new System.Drawing.Point(10, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "TOPLAM GELİR";
            // 
            // chartAnaliz
            // 
            this.chartAnaliz.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartAnaliz.Location = new System.Drawing.Point(0, 200);
            this.chartAnaliz.Name = "chartAnaliz";
            this.chartAnaliz.Size = new System.Drawing.Size(1200, 340);
            this.chartAnaliz.TabIndex = 2;
            // 
            // pnlAltYorum
            // 
            this.pnlAltYorum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.pnlAltYorum.Controls.Add(this.lblYorum);
            this.pnlAltYorum.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAltYorum.Location = new System.Drawing.Point(0, 540);
            this.pnlAltYorum.Name = "pnlAltYorum";
            this.pnlAltYorum.Size = new System.Drawing.Size(1200, 60);
            this.pnlAltYorum.TabIndex = 3;
            // 
            // lblYorum
            // 
            this.lblYorum.AutoSize = true;
            this.lblYorum.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblYorum.ForeColor = System.Drawing.Color.White;
            this.lblYorum.Location = new System.Drawing.Point(12, 16);
            this.lblYorum.Name = "lblYorum";
            this.lblYorum.Size = new System.Drawing.Size(325, 28);
            this.lblYorum.TabIndex = 0;
            this.lblYorum.Text = "🤖 ASİSTAN YORUMU BEKLENİYOR...";
            // 
            // FrmAnaliz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.chartAnaliz);
            this.Controls.Add(this.pnlAltYorum);
            this.Controls.Add(this.panelBilgi);
            this.Controls.Add(this.panelUst);
            this.Name = "FrmAnaliz";
            this.Text = "Analiz ve Tasarruf";
            this.Load += new System.EventHandler(this.FrmAnaliz_Load);
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            this.panelBilgi.ResumeLayout(false);
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAnaliz)).EndInit();
            this.pnlAltYorum.ResumeLayout(false);
            this.pnlAltYorum.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelUst;
        private System.Windows.Forms.Label lblBaslik;
        private DevExpress.XtraEditors.SimpleButton btnBugun;
        private DevExpress.XtraEditors.SimpleButton btnHafta;
        private DevExpress.XtraEditors.SimpleButton btnAy;
        private DevExpress.XtraEditors.SimpleButton btnYil;
        private System.Windows.Forms.TableLayoutPanel panelBilgi;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblGelir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblGider;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblTasarruf;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblOran;
        private System.Windows.Forms.Label label8;
        private DevExpress.XtraCharts.ChartControl chartAnaliz;
        private System.Windows.Forms.Panel pnlAltYorum;
        private System.Windows.Forms.Label lblYorum;
    }
}