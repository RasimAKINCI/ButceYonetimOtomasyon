namespace ButceYonetimOtomasyon.Forms
{
    partial class SifremiUnuttumForm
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
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.pnlLine3 = new System.Windows.Forms.Panel();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.pnlLine2 = new System.Windows.Forms.Panel();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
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
            this.pnlSol.Size = new System.Drawing.Size(300, 400);
            this.pnlSol.TabIndex = 0;
            // DİKKAT: Hata veren Paint ve MouseDown olayları buradan silindi.

            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(40, 190);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(182, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Hesabını Güvenceye Al";

            // lblMarka
            // 
            this.lblMarka.AutoSize = true;
            this.lblMarka.BackColor = System.Drawing.Color.Transparent;
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblMarka.ForeColor = System.Drawing.Color.White;
            this.lblMarka.Location = new System.Drawing.Point(30, 150);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(206, 41);
            this.lblMarka.TabIndex = 0;
            this.lblMarka.Text = "ŞİFRE YENİLE";

            // 
            // pnlSag
            // 
            this.pnlSag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlSag.Controls.Add(this.btnGeriDon);
            this.pnlSag.Controls.Add(this.btnGuncelle);
            this.pnlSag.Controls.Add(this.txtYeniSifre);
            this.pnlSag.Controls.Add(this.pnlLine3);
            this.pnlSag.Controls.Add(this.txtAdSoyad);
            this.pnlSag.Controls.Add(this.pnlLine2);
            this.pnlSag.Controls.Add(this.txtKullaniciAdi);
            this.pnlSag.Controls.Add(this.pnlLine1);
            this.pnlSag.Controls.Add(this.lblBaslik);
            this.pnlSag.Controls.Add(this.btnCikis);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(300, 0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(530, 400);
            this.pnlSag.TabIndex = 1;
            // DİKKAT: Hata veren MouseDown olayı buradan silindi.

            // btnGeriDon
            // 
            this.btnGeriDon.AutoSize = true;
            this.btnGeriDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeriDon.ForeColor = System.Drawing.Color.Gray;
            this.btnGeriDon.Location = new System.Drawing.Point(200, 340);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(129, 17);
            this.btnGeriDon.TabIndex = 9;
            this.btnGeriDon.Text = "Giriş Ekranına Dön";
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);

            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnGuncelle.Location = new System.Drawing.Point(60, 280);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(400, 40);
            this.btnGuncelle.TabIndex = 8;
            this.btnGuncelle.Text = "ŞİFREYİ GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            // txtYeniSifre
            // 
            this.txtYeniSifre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtYeniSifre.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtYeniSifre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtYeniSifre.ForeColor = System.Drawing.Color.Silver;
            this.txtYeniSifre.Location = new System.Drawing.Point(60, 210);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.Size = new System.Drawing.Size(400, 25);
            this.txtYeniSifre.TabIndex = 7;
            this.txtYeniSifre.Text = "Yeni Şifre";
            // DİKKAT: Hata veren Enter/Leave olayları silindi.

            // pnlLine3
            // 
            this.pnlLine3.BackColor = System.Drawing.Color.DimGray;
            this.pnlLine3.Location = new System.Drawing.Point(60, 235);
            this.pnlLine3.Name = "pnlLine3";
            this.pnlLine3.Size = new System.Drawing.Size(400, 2);
            this.pnlLine3.TabIndex = 6;

            // txtAdSoyad
            // 
            this.txtAdSoyad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAdSoyad.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAdSoyad.ForeColor = System.Drawing.Color.Silver;
            this.txtAdSoyad.Location = new System.Drawing.Point(60, 150);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(400, 25);
            this.txtAdSoyad.TabIndex = 3;
            this.txtAdSoyad.Text = "Ad Soyad (Doğrulama)";
            // DİKKAT: Hata veren Enter/Leave olayları silindi.

            // pnlLine2
            // 
            this.pnlLine2.BackColor = System.Drawing.Color.DimGray;
            this.pnlLine2.Location = new System.Drawing.Point(60, 175);
            this.pnlLine2.Name = "pnlLine2";
            this.pnlLine2.Size = new System.Drawing.Size(400, 2);
            this.pnlLine2.TabIndex = 4;

            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtKullaniciAdi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKullaniciAdi.ForeColor = System.Drawing.Color.Silver;
            this.txtKullaniciAdi.Location = new System.Drawing.Point(60, 90);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(400, 25);
            this.txtKullaniciAdi.TabIndex = 5;
            this.txtKullaniciAdi.Text = "Kullanıcı Adı";
            // DİKKAT: Hata veren Enter/Leave olayları silindi.

            // pnlLine1
            // 
            this.pnlLine1.BackColor = System.Drawing.Color.DimGray;
            this.pnlLine1.Location = new System.Drawing.Point(60, 115);
            this.pnlLine1.Name = "pnlLine1";
            this.pnlLine1.Size = new System.Drawing.Size(400, 2);
            this.pnlLine1.TabIndex = 2;

            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(150, 30);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(217, 32);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "ŞİFRE SIFIRLAMA";

            // btnCikis
            // 
            this.btnCikis.AutoSize = true;
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.Gray;
            this.btnCikis.Location = new System.Drawing.Point(490, 5);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(25, 28);
            this.btnCikis.TabIndex = 0;
            this.btnCikis.Text = "X";
            // DİKKAT: Hata veren Click olayı silindi.

            // SifremiUnuttumForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 400);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSol);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SifremiUnuttumForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SifremiUnuttumForm";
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
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.Panel pnlLine3;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Panel pnlLine2;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Panel pnlLine1;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label btnCikis;
    }
}