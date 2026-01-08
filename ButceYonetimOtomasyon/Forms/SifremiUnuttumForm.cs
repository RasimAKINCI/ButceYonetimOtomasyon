using ButceYonetimOtomasyon.Entitiy;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class SifremiUnuttumForm : Form
    {
        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // Pencere Sürükleme Kodları
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")] private extern static void ReleaseCapture();
        [DllImport("user32.dll", EntryPoint = "SendMessage")] private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        public SifremiUnuttumForm()
        {
            InitializeComponent();

            // --- HATALARI ÇÖZEN KISIM: Olayları Burada Tanımlıyoruz ---

            // 1. Kullanıcı Adı Efektleri
            txtKullaniciAdi.Enter += (s, e) => { if (txtKullaniciAdi.Text == "Kullanıcı Adı") { txtKullaniciAdi.Text = ""; txtKullaniciAdi.ForeColor = Color.White; } pnlLine1.BackColor = Color.FromArgb(0, 122, 204); };
            txtKullaniciAdi.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text)) { txtKullaniciAdi.Text = "Kullanıcı Adı"; txtKullaniciAdi.ForeColor = Color.Silver; } pnlLine1.BackColor = Color.DimGray; };

            // 2. Ad Soyad Efektleri
            txtAdSoyad.Enter += (s, e) => { if (txtAdSoyad.Text == "Ad Soyad (Doğrulama)") { txtAdSoyad.Text = ""; txtAdSoyad.ForeColor = Color.White; } pnlLine2.BackColor = Color.FromArgb(0, 122, 204); };
            txtAdSoyad.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtAdSoyad.Text)) { txtAdSoyad.Text = "Ad Soyad (Doğrulama)"; txtAdSoyad.ForeColor = Color.Silver; } pnlLine2.BackColor = Color.DimGray; };

            // 3. Yeni Şifre Efektleri
            txtYeniSifre.Enter += (s, e) => { if (txtYeniSifre.Text == "Yeni Şifre") { txtYeniSifre.Text = ""; txtYeniSifre.ForeColor = Color.White; txtYeniSifre.UseSystemPasswordChar = true; } pnlLine3.BackColor = Color.FromArgb(0, 122, 204); };
            txtYeniSifre.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtYeniSifre.Text)) { txtYeniSifre.Text = "Yeni Şifre"; txtYeniSifre.ForeColor = Color.Silver; txtYeniSifre.UseSystemPasswordChar = false; } pnlLine3.BackColor = Color.DimGray; };

            // 4. Panel Sürükleme ve Boyama
            pnlSol.Paint += pnlSol_Paint;
            pnlSol.MouseDown += Panel_MouseDown;
            pnlSag.MouseDown += Panel_MouseDown;

            // 5. Çıkış Butonu
            btnCikis.Click += (s, e) => Application.Exit();
            btnCikis.MouseEnter += (s, e) => btnCikis.ForeColor = Color.Red;
            btnCikis.MouseLeave += (s, e) => btnCikis.ForeColor = Color.Gray;
        }

        private void Panel_MouseDown(object sender, MouseEventArgs e) { ReleaseCapture(); SendMessage(this.Handle, 0x112, 0xf012, 0); }

        private void pnlSol_Paint(object sender, PaintEventArgs e)
        {
            // Mavi tonlu gradyan (Login ile aynı)
            Color c1 = Color.FromArgb(0, 122, 204);
            Color c2 = Color.FromArgb(100, 30, 200);
            using (LinearGradientBrush brush = new LinearGradientBrush(this.pnlSol.ClientRectangle, c1, c2, 45F))
            {
                e.Graphics.FillRectangle(brush, this.pnlSol.ClientRectangle);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            string user = txtKullaniciAdi.Text;
            string fullName = txtAdSoyad.Text;
            string newPass = txtYeniSifre.Text;

            if (user == "Kullanıcı Adı" || fullName == "Ad Soyad (Doğrulama)" || newPass == "Yeni Şifre")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kullanici = db.tbl_Users.FirstOrDefault(x => x.Username == user && x.FullName == fullName);

            if (kullanici != null)
            {
                kullanici.Password = newPass;
                db.SaveChanges();

                MessageBox.Show("Şifreniz başarıyla güncellendi!\nYeni şifrenizle giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya Ad Soyad uyuşmuyor.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        public FrmRaporlar FrmRaporlar
        {
            get => default;
            set
            {
            }
        }
    }
}