namespace ButceYonetimOtomasyon.Forms
{
    partial class RegisterForm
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
            this.pnlSol = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblMarka = new System.Windows.Forms.Label();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.btnGeriDon = new System.Windows.Forms.Label();
            this.btnKayitOl = new System.Windows.Forms.Button();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.pnlLine3 = new System.Windows.Forms.Panel();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.pnlLine2 = new System.Windows.Forms.Panel();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.pnlLine1 = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnCikis = new System.Windows.Forms.Label();
            this.pnlSol.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlSol
            // 
            this.pnlSol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.pnlSol.Controls.Add(this.label1);
            this.pnlSol.Controls.Add(this.lblMarka);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSol.Location = new System.Drawing.Point(0, 0);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new System.Drawing.Size(300, 420);
            this.pnlSol.TabIndex = 0;
            // DİKKAT: Buradaki Paint ve MouseDown olaylarını sildim, kod tarafına taşıdım.

            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(40, 200);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(206, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Bütçeni Yönetmeye Başla";

            // lblMarka
            // 
            this.lblMarka.AutoSize = true;
            this.lblMarka.BackColor = System.Drawing.Color.Transparent;
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblMarka.ForeColor = System.Drawing.Color.White;
            this.lblMarka.Location = new System.Drawing.Point(30, 150);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(248, 41);
            this.lblMarka.TabIndex = 0;
            this.lblMarka.Text = "ARAMIZA KATIL";

            // 
            // pnlSag
            // 
            this.pnlSag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlSag.Controls.Add(this.btnGeriDon);
            this.pnlSag.Controls.Add(this.btnKayitOl);
            this.pnlSag.Controls.Add(this.txtSifre);
            this.pnlSag.Controls.Add(this.pnlLine3);
            this.pnlSag.Controls.Add(this.txtKullaniciAdi);
            this.pnlSag.Controls.Add(this.pnlLine2);
            this.pnlSag.Controls.Add(this.txtAdSoyad);
            this.pnlSag.Controls.Add(this.pnlLine1);
            this.pnlSag.Controls.Add(this.lblBaslik);
            this.pnlSag.Controls.Add(this.btnCikis);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(300, 0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(550, 420);
            this.pnlSag.TabIndex = 1;
            // MouseDown olayını sildim, kod tarafına taşıdım.

            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(180, 30);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(176, 37);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "YENİ HESAP";

            // txtAdSoyad
            // 
            this.txtAdSoyad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAdSoyad.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAdSoyad.ForeColor = System.Drawing.Color.Silver;
            this.txtAdSoyad.Location = new System.Drawing.Point(75, 100);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(400, 25);
            this.txtAdSoyad.TabIndex = 3;
            this.txtAdSoyad.Text = "Ad Soyad";
            // DİKKAT: Enter ve Leave olaylarını sildim, kod tarafına taşıdım.

            // pnlLine1
            // 
            this.pnlLine1.BackColor = System.Drawing.Color.DimGray;
            this.pnlLine1.Location = new System.Drawing.Point(75, 125);
            this.pnlLine1.Name = "pnlLine1";
            this.pnlLine1.Size = new System.Drawing.Size(400, 2);
            this.pnlLine1.TabIndex = 2;

            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtKullaniciAdi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKullaniciAdi.ForeColor = System.Drawing.Color.Silver;
            this.txtKullaniciAdi.Location = new System.Drawing.Point(75, 160);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(400, 25);
            this.txtKullaniciAdi.TabIndex = 5;
            this.txtKullaniciAdi.Text = "Kullanıcı Adı";
            // DİKKAT: Enter ve Leave olaylarını sildim, kod tarafına taşıdım.

            // pnlLine2
            // 
            this.pnlLine2.BackColor = System.Drawing.Color.DimGray;
            this.pnlLine2.Location = new System.Drawing.Point(75, 185);
            this.pnlLine2.Name = "pnlLine2";
            this.pnlLine2.Size = new System.Drawing.Size(400, 2);
            this.pnlLine2.TabIndex = 4;

            // txtSifre
            // 
            this.txtSifre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSifre.ForeColor = System.Drawing.Color.Silver;
            this.txtSifre.Location = new System.Drawing.Point(75, 220);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(400, 25);
            this.txtSifre.TabIndex = 7;
            this.txtSifre.Text = "Şifre";
            // DİKKAT: Enter ve Leave olaylarını sildim, kod tarafına taşıdım.

            // pnlLine3
            // 
            this.pnlLine3.BackColor = System.Drawing.Color.DimGray;
            this.pnlLine3.Location = new System.Drawing.Point(75, 245);
            this.pnlLine3.Name = "pnlLine3";
            this.pnlLine3.Size = new System.Drawing.Size(400, 2);
            this.pnlLine3.TabIndex = 6;

            // btnKayitOl
            // 
            this.btnKayitOl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnKayitOl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKayitOl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKayitOl.ForeColor = System.Drawing.Color.White;
            this.btnKayitOl.Location = new System.Drawing.Point(75, 290);
            this.btnKayitOl.Name = "btnKayitOl";
            this.btnKayitOl.Size = new System.Drawing.Size(400, 45);
            this.btnKayitOl.TabIndex = 8;
            this.btnKayitOl.Text = "KAYIT OL";
            this.btnKayitOl.UseVisualStyleBackColor = false;
            this.btnKayitOl.Click += new System.EventHandler(this.btnKayitOl_Click);

            // btnGeriDon
            // 
            this.btnGeriDon.AutoSize = true;
            this.btnGeriDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeriDon.ForeColor = System.Drawing.Color.Gray;
            this.btnGeriDon.Location = new System.Drawing.Point(210, 360);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(129, 17);
            this.btnGeriDon.TabIndex = 9;
            this.btnGeriDon.Text = "Giriş Ekranına Dön";
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);

            // btnCikis
            // 
            this.btnCikis.AutoSize = true;
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.Gray;
            this.btnCikis.Location = new System.Drawing.Point(515, 5);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(25, 28);
            this.btnCikis.TabIndex = 0;
            this.btnCikis.Text = "X";
            // DİKKAT: Click olayını sildim, kod tarafına taşıdım.

            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 420);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSol);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegisterForm";
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label btnGeriDon;
        private System.Windows.Forms.Button btnKayitOl;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Panel pnlLine3;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Panel pnlLine2;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Panel pnlLine1;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label btnCikis;
    }
}