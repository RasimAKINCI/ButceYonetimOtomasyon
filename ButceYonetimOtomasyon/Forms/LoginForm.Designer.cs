namespace ButceYonetimOtomasyon.Forms
{
    partial class LoginForm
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
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblMarka = new System.Windows.Forms.Label();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.chkBeniHatirla = new System.Windows.Forms.CheckBox();
            this.lblSifremiUnuttum = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.pnlPassLine = new System.Windows.Forms.Panel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.pnlUserLine = new System.Windows.Forms.Panel();
            this.lblGirisBaslik = new System.Windows.Forms.Label();
            this.btnCikis = new System.Windows.Forms.Label();
            this.pnlSol.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSol
            // 
            this.pnlSol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.pnlSol.Controls.Add(this.lblSlogan);
            this.pnlSol.Controls.Add(this.lblMarka);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSol.Location = new System.Drawing.Point(0, 0);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new System.Drawing.Size(250, 330);
            this.pnlSol.TabIndex = 0;
            // 
            // lblSlogan
            // 
            this.lblSlogan.AutoSize = true;
            this.lblSlogan.BackColor = System.Drawing.Color.Transparent;
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSlogan.ForeColor = System.Drawing.Color.White;
            this.lblSlogan.Location = new System.Drawing.Point(55, 160);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(120, 20);
            this.lblSlogan.TabIndex = 1;
            this.lblSlogan.Text = "Geleceğini Yönet";
            // 
            // lblMarka
            // 
            this.lblMarka.AutoSize = true;
            this.lblMarka.BackColor = System.Drawing.Color.Transparent;
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMarka.ForeColor = System.Drawing.Color.White;
            this.lblMarka.Location = new System.Drawing.Point(45, 120);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(151, 37);
            this.lblMarka.TabIndex = 0;
            this.lblMarka.Text = "FİNANSIM";
            // 
            // pnlSag
            // 
            this.pnlSag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlSag.Controls.Add(this.chkBeniHatirla);
            this.pnlSag.Controls.Add(this.lblSifremiUnuttum);
            this.pnlSag.Controls.Add(this.label2);
            this.pnlSag.Controls.Add(this.label1);
            this.pnlSag.Controls.Add(this.btnLogin);
            this.pnlSag.Controls.Add(this.txtPassword);
            this.pnlSag.Controls.Add(this.pnlPassLine);
            this.pnlSag.Controls.Add(this.txtUsername);
            this.pnlSag.Controls.Add(this.pnlUserLine);
            this.pnlSag.Controls.Add(this.lblGirisBaslik);
            this.pnlSag.Controls.Add(this.btnCikis);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(250, 0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(530, 330);
            this.pnlSag.TabIndex = 1;
            this.pnlSag.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSag_Paint);
            // 
            // chkBeniHatirla
            // 
            this.chkBeniHatirla.AutoSize = true;
            this.chkBeniHatirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkBeniHatirla.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkBeniHatirla.ForeColor = System.Drawing.Color.Gray;
            this.chkBeniHatirla.Location = new System.Drawing.Point(100, 200);
            this.chkBeniHatirla.Name = "chkBeniHatirla";
            this.chkBeniHatirla.Size = new System.Drawing.Size(109, 24);
            this.chkBeniHatirla.TabIndex = 9;
            this.chkBeniHatirla.Text = "Beni Hatırla";
            this.chkBeniHatirla.UseVisualStyleBackColor = true;
            // 
            // lblSifremiUnuttum
            // 
            this.lblSifremiUnuttum.AutoSize = true;
            this.lblSifremiUnuttum.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSifremiUnuttum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSifremiUnuttum.ForeColor = System.Drawing.Color.DimGray;
            this.lblSifremiUnuttum.Location = new System.Drawing.Point(320, 200);
            this.lblSifremiUnuttum.Name = "lblSifremiUnuttum";
            this.lblSifremiUnuttum.Size = new System.Drawing.Size(124, 20);
            this.lblSifremiUnuttum.TabIndex = 8;
            this.lblSifremiUnuttum.Text = "Şifremi Unuttum?";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(220, 290);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Hesap Oluştur";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(100, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 6;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(100, 235);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(330, 40);
            this.btnLogin.TabIndex = 0;
            this.btnLogin.Text = "GİRİŞ";
            this.btnLogin.UseVisualStyleBackColor = false;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.ForeColor = System.Drawing.Color.Silver;
            this.txtPassword.Location = new System.Drawing.Point(100, 165);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(330, 25);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.Text = "Şifre";
            // 
            // pnlPassLine
            // 
            this.pnlPassLine.BackColor = System.Drawing.Color.DimGray;
            this.pnlPassLine.Location = new System.Drawing.Point(100, 190);
            this.pnlPassLine.Name = "pnlPassLine";
            this.pnlPassLine.Size = new System.Drawing.Size(330, 2);
            this.pnlPassLine.TabIndex = 4;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsername.ForeColor = System.Drawing.Color.Silver;
            this.txtUsername.Location = new System.Drawing.Point(100, 105);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(330, 25);
            this.txtUsername.TabIndex = 3;
            this.txtUsername.Text = "Kullanıcı Adı";
            // 
            // pnlUserLine
            // 
            this.pnlUserLine.BackColor = System.Drawing.Color.DimGray;
            this.pnlUserLine.Location = new System.Drawing.Point(100, 130);
            this.pnlUserLine.Name = "pnlUserLine";
            this.pnlUserLine.Size = new System.Drawing.Size(330, 2);
            this.pnlUserLine.TabIndex = 2;
            // 
            // lblGirisBaslik
            // 
            this.lblGirisBaslik.AutoSize = true;
            this.lblGirisBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblGirisBaslik.ForeColor = System.Drawing.Color.White;
            this.lblGirisBaslik.Location = new System.Drawing.Point(190, 30);
            this.lblGirisBaslik.Name = "lblGirisBaslik";
            this.lblGirisBaslik.Size = new System.Drawing.Size(128, 32);
            this.lblGirisBaslik.TabIndex = 1;
            this.lblGirisBaslik.Text = "GİRİŞ YAP";
            // 
            // btnCikis
            // 
            this.btnCikis.AutoSize = true;
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.Gray;
            this.btnCikis.Location = new System.Drawing.Point(500, 5);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(25, 28);
            this.btnCikis.TabIndex = 0;
            this.btnCikis.Text = "X";
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 330);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSol);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Label btnCikis;
        private System.Windows.Forms.Label lblGirisBaslik;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Panel pnlUserLine;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Panel pnlPassLine;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblSifremiUnuttum;
        private System.Windows.Forms.CheckBox chkBeniHatirla;
    }
}