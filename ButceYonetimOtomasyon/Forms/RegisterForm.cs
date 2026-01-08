using ButceYonetimOtomasyon.Entitiy;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class RegisterForm : Form
    {
        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // Pencere Sürükleme Kodları
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")] private extern static void ReleaseCapture();
        [DllImport("user32.dll", EntryPoint = "SendMessage")] private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        public RegisterForm()
        {
            InitializeComponent();

            // --- HATAYI ÇÖZEN KISIM: EFEKTLERİ BURADA TANIYORUZ ---

            // 1. Ad Soyad Efektleri
            txtAdSoyad.Enter += (s, e) => { if (txtAdSoyad.Text == "Ad Soyad") { txtAdSoyad.Text = ""; txtAdSoyad.ForeColor = Color.White; } pnlLine1.BackColor = Color.FromArgb(0, 122, 204); };
            txtAdSoyad.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtAdSoyad.Text)) { txtAdSoyad.Text = "Ad Soyad"; txtAdSoyad.ForeColor = Color.Silver; } pnlLine1.BackColor = Color.DimGray; };

            // 2. Kullanıcı Adı Efektleri
            txtKullaniciAdi.Enter += (s, e) => { if (txtKullaniciAdi.Text == "Kullanıcı Adı") { txtKullaniciAdi.Text = ""; txtKullaniciAdi.ForeColor = Color.White; } pnlLine2.BackColor = Color.FromArgb(0, 122, 204); };
            txtKullaniciAdi.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text)) { txtKullaniciAdi.Text = "Kullanıcı Adı"; txtKullaniciAdi.ForeColor = Color.Silver; } pnlLine2.BackColor = Color.DimGray; };

            // 3. Şifre Efektleri
            txtSifre.Enter += (s, e) => { if (txtSifre.Text == "Şifre") { txtSifre.Text = ""; txtSifre.ForeColor = Color.White; txtSifre.UseSystemPasswordChar = true; } pnlLine3.BackColor = Color.FromArgb(0, 122, 204); };
            txtSifre.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtSifre.Text)) { txtSifre.Text = "Şifre"; txtSifre.ForeColor = Color.Silver; txtSifre.UseSystemPasswordChar = false; } pnlLine3.BackColor = Color.DimGray; };

            // 4. Panel Sürükleme ve Boyama Olayları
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
            // Yeşil Tonlu Modern Gradyan
            Color c1 = Color.FromArgb(40, 167, 69);
            Color c2 = Color.FromArgb(30, 200, 100);
            using (LinearGradientBrush brush = new LinearGradientBrush(this.pnlSol.ClientRectangle, c1, c2, 45F))
            {
                e.Graphics.FillRectangle(brush, this.pnlSol.ClientRectangle);
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (txtAdSoyad.Text == "Ad Soyad" || txtKullaniciAdi.Text == "Kullanıcı Adı" || txtSifre.Text == "Şifre")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var kontrol = db.tbl_Users.FirstOrDefault(x => x.Username == txtKullaniciAdi.Text);
                if (kontrol != null)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten alınmış.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                tbl_Users yeniUser = new tbl_Users();
                yeniUser.FullName = txtAdSoyad.Text;
                yeniUser.Username = txtKullaniciAdi.Text;
                yeniUser.Password = txtSifre.Text;

                db.tbl_Users.Add(yeniUser);
                db.SaveChanges();

                MessageBox.Show("Hesap başarıyla oluşturuldu! Giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt Hatası: " + ex.Message);
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}