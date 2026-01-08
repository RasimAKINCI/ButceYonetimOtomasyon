using ButceYonetimOtomasyon.Entitiy;
using DevExpress.XtraBars.Ribbon;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class LoginForm : Form
    {
        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // Pencere Sürükleme Kodları
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")] private extern static void ReleaseCapture();
        [DllImport("user32.dll", EntryPoint = "SendMessage")] private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        public LoginForm()
        {
            InitializeComponent();

            // --- OLAYLARI BURADA TANIMLIYORUZ ---

            // 1. Şifremi Unuttum Tıklama
            this.lblSifremiUnuttum.Click += new EventHandler(this.lblSifremiUnuttum_Click);
            this.lblSifremiUnuttum.MouseEnter += (s, e) => this.lblSifremiUnuttum.ForeColor = Color.FromArgb(0, 122, 204);
            this.lblSifremiUnuttum.MouseLeave += (s, e) => this.lblSifremiUnuttum.ForeColor = Color.DimGray;

            // 2. Hesap Oluştur Tıklama
            this.label2.Click += new EventHandler(this.label2_Click);

            // 3. Giriş Butonu Olayları
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            this.btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            this.btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(40, 40, 40);

            // 4. Çıkış Butonu
            this.btnCikis.Click += (s, e) => Application.Exit();
            this.btnCikis.MouseEnter += (s, e) => btnCikis.ForeColor = Color.Red;
            this.btnCikis.MouseLeave += (s, e) => btnCikis.ForeColor = Color.Gray;

            // 5. Panel Sürükleme ve Boyama
            this.pnlSol.MouseDown += Panel_MouseDown;
            this.pnlSag.MouseDown += Panel_MouseDown;
            this.pnlSol.Paint += pnlSol_Paint;

            // 6. Yazı Kutusu Efektleri (Tıklandığında yazı silinmesi vb.)
            txtUsername.Enter += (s, e) => { if (txtUsername.Text == "Kullanıcı Adı") { txtUsername.Text = ""; txtUsername.ForeColor = Color.White; } pnlUserLine.BackColor = Color.FromArgb(0, 122, 204); };
            txtUsername.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtUsername.Text)) { txtUsername.Text = "Kullanıcı Adı"; txtUsername.ForeColor = Color.Silver; } pnlUserLine.BackColor = Color.DimGray; };

            txtPassword.Enter += (s, e) => { if (txtPassword.Text == "Şifre") { txtPassword.Text = ""; txtPassword.ForeColor = Color.White; txtPassword.UseSystemPasswordChar = true; } pnlPassLine.BackColor = Color.FromArgb(0, 122, 204); };
            txtPassword.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtPassword.Text)) { txtPassword.Text = "Şifre"; txtPassword.ForeColor = Color.Silver; txtPassword.UseSystemPasswordChar = false; } pnlPassLine.BackColor = Color.DimGray; };
        }

        private void Panel_MouseDown(object sender, MouseEventArgs e) { ReleaseCapture(); SendMessage(this.Handle, 0x112, 0xf012, 0); }

        private void pnlSol_Paint(object sender, PaintEventArgs e)
        {
            Color c1 = Color.FromArgb(0, 122, 204);
            Color c2 = Color.FromArgb(100, 30, 200);
            using (LinearGradientBrush brush = new LinearGradientBrush(this.pnlSol.ClientRectangle, c1, c2, 45F))
            {
                e.Graphics.FillRectangle(brush, this.pnlSol.ClientRectangle);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            if (user == "Kullanıcı Adı" || pass == "Şifre" || string.IsNullOrWhiteSpace(user))
            {
                MessageBox.Show("Lütfen bilgilerinizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var kullanici = db.tbl_Users.FirstOrDefault(x => x.Username == user && x.Password == pass);

                if (kullanici != null)
                {
                    try
                    {
                        FrmAnaSayfa anaEkran = new FrmAnaSayfa();
                        this.Hide();
                        anaEkran.ShowDialog();
                        Application.Exit();
                    }
                    catch (Exception exForm)
                    {
                        MessageBox.Show("Ana form hatası: " + exForm.Message);
                        this.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception exDb)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + exDb.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            RegisterForm kayit = new RegisterForm();
            kayit.Show();
            this.Hide();
        }

        private void lblSifremiUnuttum_Click(object sender, EventArgs e)
        {
            SifremiUnuttumForm unuttum = new SifremiUnuttumForm();
            unuttum.Show();
            this.Hide();
        }

        private void pnlSag_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}