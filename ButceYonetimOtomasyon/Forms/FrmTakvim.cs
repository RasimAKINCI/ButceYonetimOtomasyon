using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraScheduler;
using DevExpress.XtraEditors;
using ButceYonetimOtomasyon.Entitiy;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class FrmTakvim : Form
    {
        Timer guncellemeZamanlayici = new Timer();

        public FrmTakvim()
        {
            InitializeComponent();

            // 3 saniyede bir güncelle
            guncellemeZamanlayici.Interval = 3000;
            guncellemeZamanlayici.Tick += GuncellemeZamanlayici_Tick;
            guncellemeZamanlayici.Start();
        }

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        // Renkler
        Color cArkaPlan = Color.FromArgb(30, 30, 35);
        Color cRandevuGelir = Color.FromArgb(0, 255, 127);   // Yeşil
        Color cRandevuGider = Color.FromArgb(255, 0, 60);    // Kırmızı

        // YAPILMIŞ ÖDEME RENKLERİ (İstediğin Siyah-Gri Ton)
        Color cYapilmisArkaPlan = Color.FromArgb(160, 160, 160); // Açık Gri (Okunabilsin diye)
        Color cYapilmisYazi = Color.Black;

        private void FrmTakvim_Load(object sender, EventArgs e)
        {
            this.BackColor = cArkaPlan;
            TakvimGorselAyarla();
            VerileriTazele();
        }

        private void GuncellemeZamanlayici_Tick(object sender, EventArgs e)
        {
            if (this.Visible && this.WindowState != FormWindowState.Minimized)
            {
                VerileriTazele();
            }
        }

        private void FrmTakvim_Activated(object sender, EventArgs e)
        {
            VerileriTazele();
        }

        void VerileriTazele()
        {
            if (schedulerStorage1 == null) return;

            schedulerStorage1.BeginUpdate();
            try
            {
                TakvimiDoldur();
                YaklasanOdemeleriListele();
            }
            catch { }
            finally
            {
                schedulerStorage1.EndUpdate();
            }
        }

        void TakvimGorselAyarla()
        {
            try
            {
                schedulerControl1.ActiveViewType = SchedulerViewType.Month;
                schedulerControl1.OptionsView.FirstDayOfWeek = FirstDayOfWeek.Monday;

                schedulerControl1.OptionsCustomization.AllowAppointmentCreate = UsedAppointmentType.None;
                schedulerControl1.OptionsCustomization.AllowAppointmentEdit = UsedAppointmentType.None;
                schedulerControl1.OptionsCustomization.AllowAppointmentDelete = UsedAppointmentType.None;
                schedulerControl1.OptionsCustomization.AllowAppointmentDrag = UsedAppointmentType.None;
            }
            catch { }
        }

        void TakvimiDoldur()
        {
            if (schedulerStorage1.Appointments != null)
                schedulerStorage1.Appointments.Clear();

            // -------------------------------------------------------------
            // 1. KISIM: YAPILMIŞ (GEÇMİŞ) ÖDEMELER
            // Kaynak: tbl_HesapGecmisi
            // -------------------------------------------------------------
            var yapilmisIslemler = db.tbl_HesapGecmisi
                .Where(x => x.HesapGecmisiAciklama.Contains("Otomatik")) // Sadece otomatikleri çekiyoruz
                .ToList();

            foreach (var islem in yapilmisIslemler)
            {
                Appointment apt = schedulerStorage1.CreateAppointment(AppointmentType.Normal);
                apt.Start = islem.HesapGecmisiTarih;
                apt.End = islem.HesapGecmisiTarih;
                apt.AllDay = true;

                decimal tutar = Convert.ToDecimal(islem.HesapGecmisiTutar);
                // Başında Tik işareti olsun
                apt.Subject = $"✔ {islem.HesapGecmisiAciklama.Replace("Otomatik Ödeme:", "").Trim()} ({tutar:C0})";
                apt.Description = "Bu ödeme başarıyla gerçekleşti.";

                // ÖZEL ID: 3 numara "Yapılmış İşlem" demek
                apt.LabelId = 3;

                schedulerStorage1.Appointments.Add(apt);
            }

            // -------------------------------------------------------------
            // 2. KISIM: GELECEK (PLANLANAN) ÖDEMELER
            // Kaynak: tbl_Recurring
            // -------------------------------------------------------------
            var talimatlar = db.tbl_Recurring.Where(x => x.IsActive == true).ToList();

            foreach (var item in talimatlar)
            {
                DateTime donguTarihi = item.BaslangicTarihi;

                // Bitiş tarihi yoksa 1 yıl sonrasına kadar göster
                DateTime bitisSiniri = (item.BitisTarihi.Year > 1900) ? item.BitisTarihi : DateTime.Now.AddYears(1);

                while (donguTarihi <= bitisSiniri)
                {
                    // ÇOK ÖNEMLİ KONTROL:
                    // Eğer hesaplanan tarih BUGÜN veya GEÇMİŞ ise EKRANA BASMA.
                    // Çünkü o tarih zaten yukarıdaki "Yapılmış İşlemler" kısmında veritabanından gelecek.
                    // Böylece çift kayıt (biri yapılmış, biri planlanan) oluşmaz.
                    if (donguTarihi.Date > DateTime.Now.Date)
                    {
                        Appointment apt = schedulerStorage1.CreateAppointment(AppointmentType.Normal);
                        apt.Start = donguTarihi;
                        apt.End = donguTarihi;
                        apt.AllDay = true;

                        decimal tutar = Convert.ToDecimal(item.RecurringAmont);
                        apt.Subject = $"{item.CategoryName} ({tutar:C0})";
                        apt.Description = item.Aciklama;
                        apt.LabelId = tutar < 0 ? 1 : 2; // Kırmızı veya Yeşil

                        schedulerStorage1.Appointments.Add(apt);
                    }

                    // Tarihi İlerlet
                    DateTime eskiTarih = donguTarihi;
                    donguTarihi = HesaplaSonrakiTarih(donguTarihi, item.Periot);
                    if (donguTarihi <= eskiTarih) break; // Sonsuz döngü koruması
                }
            }
        }

        // --- İSTEK: YAPILMIŞ İŞLEMLER ÜSTÜ ÇİZİLİ VE SİYAH-GRİ OLSUN ---
        private void schedulerControl1_AppointmentViewInfoCustomizing(object sender, AppointmentViewInfoCustomizingEventArgs e)
        {
            // LabelId = 3 (YAPILMIŞ İŞLEMLER)
            if (e.ViewInfo.Appointment.LabelId == 3)
            {
                // Arka plan Gri
                e.ViewInfo.Appearance.BackColor = cYapilmisArkaPlan;
                // Yazı Siyah
                e.ViewInfo.Appearance.ForeColor = cYapilmisYazi;
                // Yazı Tipi: Üstü Çizili ve İtalik
                e.ViewInfo.Appearance.Font = new Font(e.ViewInfo.Appearance.Font, FontStyle.Strikeout | FontStyle.Italic);
            }
            // GELECEK GİDER
            else if (e.ViewInfo.Appointment.LabelId == 1)
            {
                e.ViewInfo.Appearance.BackColor = cRandevuGider;
                e.ViewInfo.Appearance.ForeColor = Color.White;
            }
            // GELECEK GELİR
            else if (e.ViewInfo.Appointment.LabelId == 2)
            {
                e.ViewInfo.Appearance.BackColor = cRandevuGelir;
                e.ViewInfo.Appearance.ForeColor = Color.Black;
            }
        }

        DateTime HesaplaSonrakiTarih(DateTime referans, string periyot)
        {
            if (periyot == "Günlük") return referans.AddDays(1);
            if (periyot == "Haftalık") return referans.AddDays(7);
            if (periyot == "Aylık") return referans.AddMonths(1);
            if (periyot == "Yıllık") return referans.AddYears(1);

            if (periyot.Contains("Günlük") && char.IsDigit(periyot[0]))
            {
                int gun = Convert.ToInt32(periyot.Split(' ')[0]);
                return referans.AddDays(gun);
            }

            if (periyot.Contains("Hafta"))
            {
                DateTime sonraki = referans.AddDays(1);
                while (true)
                {
                    bool haftaSonu = (sonraki.DayOfWeek == DayOfWeek.Saturday || sonraki.DayOfWeek == DayOfWeek.Sunday);
                    if (periyot.Contains("Hafta İçi") && !haftaSonu) return sonraki;
                    if (periyot.Contains("Hafta Sonu") && haftaSonu) return sonraki;
                    sonraki = sonraki.AddDays(1);
                }
            }
            return referans.AddDays(1);
        }

        void YaklasanOdemeleriListele()
        {
            pnlYaklasan.Controls.Clear();

            try
            {
                var talimatlar = db.tbl_Recurring.Where(x => x.IsActive == true && x.RecurringAmont < 0).ToList();
                var listeGosterim = new System.Collections.Generic.List<dynamic>();

                foreach (var item in talimatlar)
                {
                    DateTime dongu = item.BaslangicTarihi;
                    DateTime limit = DateTime.Now.AddYears(1);

                    // Bugünden sonraki ilk tarihi bul
                    while (dongu <= DateTime.Today)
                    {
                        dongu = HesaplaSonrakiTarih(dongu, item.Periot);
                    }

                    if (item.BitisTarihi.Year <= 1900 || dongu <= item.BitisTarihi)
                    {
                        listeGosterim.Add(new
                        {
                            Baslik = item.CategoryName,
                            Tutar = Math.Abs(Convert.ToDecimal(item.RecurringAmont)),
                            Tarih = dongu
                        });
                    }
                }

                var siraliListe = listeGosterim.OrderBy(x => x.Tarih).Take(5).ToList();

                foreach (var item in siraliListe)
                {
                    Label lbl = new Label();
                    lbl.AutoSize = false;
                    lbl.Size = new Size(pnlYaklasan.Width - 25, 60);
                    lbl.Margin = new Padding(0, 0, 0, 10);
                    lbl.ForeColor = Color.White;
                    lbl.Font = new Font("Segoe UI", 10);
                    lbl.Padding = new Padding(10);
                    lbl.BackColor = Color.FromArgb(50, 50, 55);

                    int kalanGun = (item.Tarih - DateTime.Today).Days;
                    string zamanText = $"{kalanGun} Gün Sonra";

                    lbl.Text = $"{item.Baslik}\n{item.Tutar:C2}  •  {zamanText}";

                    lbl.Paint += (s, args) =>
                    {
                        ControlPaint.DrawBorder(args.Graphics, lbl.ClientRectangle,
                            Color.OrangeRed, 4, ButtonBorderStyle.Solid,
                            Color.Transparent, 0, ButtonBorderStyle.None,
                            Color.Transparent, 0, ButtonBorderStyle.None,
                            Color.Transparent, 0, ButtonBorderStyle.None);
                    };

                    pnlYaklasan.Controls.Add(lbl);
                }
            }
            catch { }
        }

        private void dateNavigator1_Click(object sender, EventArgs e)
        {

        }
    }
}