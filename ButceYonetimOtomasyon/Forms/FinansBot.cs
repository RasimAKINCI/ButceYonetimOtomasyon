using ButceYonetimOtomasyon.Entitiy;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class FinansBot : Form
    {
        // --- AYARLAR ---
        private const string geminiApiKey = "AIzaSyAMuF9dumlohyv_UjlmuFnvXhX4DSo7jpM";

        // Sabit ID
        int k_id = 1;

        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        public FinansBot()
        {
            InitializeComponent();
            // Ekranı zorla büyütme kodunu kaldırdım.
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // Tasarım ekranında hata almamak için bu metot dursun
        private void flowChat_Paint(object sender, PaintEventArgs e) { }

        private void FinansBot_Load(object sender, EventArgs e)
        {
            // --- SADECE GEREKLİ AYARLAR ---
            flowChat.FlowDirection = FlowDirection.TopDown;
            flowChat.WrapContents = false;
            flowChat.AutoScroll = true;
            flowChat.BackColor = Color.FromArgb(32, 32, 36); // Arka plan

            // Titremeyi önle
            try
            {
                typeof(Panel).InvokeMember("DoubleBuffered",
                    System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                    null, flowChat, new object[] { true });
            }
            catch { }

            // Geçmişi Yükle
            GeçmişSohbetleriYukle();
        }

        void GeçmişSohbetleriYukle()
        {
            try
            {
                flowChat.Controls.Clear();

                var gecmis = db.tbl_ChatHistory
                               .OrderBy(x => x.Date)
                               .ToList();

                if (gecmis.Count == 0)
                {
                    // Veritabanı boşsa bile ekranda bir şey göründüğünden emin olmak için:
                    BaloncukEkle("Sistem hazır. Eski mesaj yok.", false, false);
                }
                else
                {
                    foreach (var item in gecmis)
                    {
                        bool isUser = item.Sender == "User";
                        BaloncukEkle(item.Message, isUser, false);
                    }
                }

                EnAltaKaydir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnGonder_Click(object sender, EventArgs e) => MesajGonder();

        private void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { MesajGonder(); e.SuppressKeyPress = true; }
        }

        async void MesajGonder()
        {
            string mesaj = txtMesaj.Text.Trim();
            if (string.IsNullOrEmpty(mesaj)) return;

            // 1. Kullanıcı Mesajı
            BaloncukEkle(mesaj, true, true);
            txtMesaj.Text = "";
            txtMesaj.Enabled = false;
            EnAltaKaydir();

            // 2. Bot Cevabı
            string cevap = await GeminiSor(mesaj);

            BaloncukEkle(cevap, false, true);
            txtMesaj.Enabled = true;
            txtMesaj.Focus();
            EnAltaKaydir();
        }

        void BaloncukEkle(string mesaj, bool isUser, bool kaydet)
        {
            if (kaydet) VeritabaninaKaydet(mesaj, isUser);

            // 1. Satır Paneli
            Panel pnlSatir = new Panel();
            // Genişliği sabitliyoruz, ekran büyüse de küçülse de bozulmasın diye.
            // FlowChat genişliği o an 0 gelse bile en az 600px varsayıyoruz.
            int panelGenislik = flowChat.ClientSize.Width > 100 ? flowChat.ClientSize.Width : 600;

            pnlSatir.Width = panelGenislik - 25;
            pnlSatir.BackColor = Color.Transparent;
            pnlSatir.Padding = new Padding(5);

            // 2. Metin
            Label lblYazi = new Label();
            lblYazi.Text = mesaj;
            lblYazi.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblYazi.ForeColor = isUser ? Color.White : Color.Black;
            lblYazi.BackColor = Color.Transparent;
            lblYazi.AutoSize = true;

            // Baloncuk Maksimum Genişliği (Sabit bir değer verdim garanti olsun)
            int maxBalon = 450;
            lblYazi.MaximumSize = new Size(maxBalon, 0);

            // 3. Baloncuk Kutusu
            Panel pnlBaloncuk = new Panel();
            pnlBaloncuk.Padding = new Padding(12);

            Size metinBoyutu = lblYazi.GetPreferredSize(new Size(maxBalon, 0));
            pnlBaloncuk.Size = new Size(metinBoyutu.Width + 24, metinBoyutu.Height + 24);

            pnlBaloncuk.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, pnlBaloncuk.Width - 1, pnlBaloncuk.Height - 1);
                int radius = 15;
                Color dolguRengi = isUser ? Color.FromArgb(0, 122, 204) : Color.FromArgb(220, 220, 220);
                using (GraphicsPath path = YuvarlakKoseYap(r, radius))
                using (SolidBrush brush = new SolidBrush(dolguRengi)) { g.FillPath(brush, path); }
            };

            // 4. Konumlandırma
            if (isUser)
            {
                pnlBaloncuk.Location = new Point(pnlSatir.Width - pnlBaloncuk.Width - 5, 0);
                pnlBaloncuk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
            else
            {
                pnlBaloncuk.Location = new Point(5, 0);
                pnlBaloncuk.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            lblYazi.Location = new Point(12, 12);
            pnlBaloncuk.Controls.Add(lblYazi);
            pnlSatir.Controls.Add(pnlBaloncuk);
            pnlSatir.Height = pnlBaloncuk.Height + 10;

            flowChat.Controls.Add(pnlSatir);
        }

        GraphicsPath YuvarlakKoseYap(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }

        void EnAltaKaydir()
        {
            try
            {
                if (flowChat.Controls.Count > 0)
                    flowChat.ScrollControlIntoView(flowChat.Controls[flowChat.Controls.Count - 1]);
            }
            catch { }
        }

        void VeritabaninaKaydet(string mesaj, bool isUser)
        {
            try
            {
                tbl_ChatHistory h = new tbl_ChatHistory();
                h.UserID = k_id; h.Sender = isUser ? "User" : "Bot"; h.Message = mesaj; h.Date = DateTime.Now;
                db.tbl_ChatHistory.Add(h); db.SaveChanges();
            }
            catch { }
        }

        async Task<string> GeminiSor(string soru)
        {
            try
            {
                // Verileri çek
                var hesaplar = db.tbl_Accounts.AsNoTracking().ToList();
                var hedefler = db.tbl_Goals.AsNoTracking().ToList();

                // Transferleri ID'ye bakmaksızın son 10 işlemi çek
                var transferler = db.tbl_Transactions.AsNoTracking()
                                    .OrderByDescending(x => x.TransactionDate)
                                    .Select(x => new {
                                        Tarih = x.TransactionDate,
                                        Tutar = x.TransactionAmount,
                                        Aciklama = x.Description
                                    }).Take(10).ToList();
                var limitler = db.tbl_Limits.AsNoTracking().ToList();
                var otomatikOdemeler = db.tbl_Recurring.AsNoTracking().ToList();
                var bildirimler = db.tbl_Bildirimler.AsNoTracking().ToList();
                var kategoriler = db.tbl_Categories.AsNoTracking().ToList();


                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"TARİH: {DateTime.Now:dd.MM.yyyy}");
                sb.AppendLine("Sen finans asistanısın. Veriler:");
                foreach (var h in hesaplar) sb.AppendLine($"- {h.AccountName}: {h.AccountBalance:C2}");
                foreach (var t in transferler) sb.AppendLine($"- {t.Tarih}: {t.Tutar:C2} ({t.Aciklama})");

                var payload = new { contents = new[] { new { parts = new[] { new { text = $"VERİLER:\n{sb.ToString()}\n\nSORU: {soru}\n\nCevapla." } } } } };

                using (HttpClient client = new HttpClient())
                {
                    var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                    // [İSTEK] Gemini 3 Flash Preview
                    string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key={geminiApiKey}";

                    var response = await client.PostAsync(url, content);
                    var resString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        dynamic data = JsonConvert.DeserializeObject(resString);
                        if (data.candidates != null && data.candidates.Count > 0) return data.candidates[0].content.parts[0].text;
                    }
                    return $"⚠️ API HATASI:\n{resString}";
                }
            }
            catch (Exception ex) { return "⚠️ HATA: " + ex.Message; }
        }
    }
}