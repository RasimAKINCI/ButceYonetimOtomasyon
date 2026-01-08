using ButceYonetimOtomasyon.Entitiy;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace ButceYonetimOtomasyon.Forms
{
    public partial class HesapGecmisi : DevExpress.XtraEditors.XtraForm
    {
        DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7();

        public HesapGecmisi()
        {
            InitializeComponent();
        }

        private void HesapGecmisi_Load(object sender, EventArgs e)
        {
            GridViewAyarlariniYap();
            LookUpDoldur();
            gridControl1.DataSource = null;
        }

        private void HesapGecmisi_Activated(object sender, EventArgs e)
        {
            if (lueHesapSecim.EditValue != null)
            {
                HesapGecmisiListele();
            }
            LookUpDoldur(false);
        }

        void LookUpDoldur(bool secimiSifirla = true)
        {
            using (DbButceOtomasyonEntities7 db = new DbButceOtomasyonEntities7())
            {
                var hesapListesi = (from x in db.tbl_Accounts
                                    select new
                                    {
                                        HesapAdi = x.AccountName
                                    }).ToList();

                var mevcutSecim = lueHesapSecim.EditValue;

                lueHesapSecim.Properties.DataSource = hesapListesi;
                lueHesapSecim.Properties.DisplayMember = "HesapAdi";
                lueHesapSecim.Properties.ValueMember = "HesapAdi";

                if (secimiSifirla)
                {
                    lueHesapSecim.EditValue = null;
                }
                else
                {
                    lueHesapSecim.EditValue = mevcutSecim;
                }
            }
        }

        private void lueHesapSecim_EditValueChanged(object sender, EventArgs e)
        {
            HesapGecmisiListele();
        }

        void HesapGecmisiListele()
        {
            if (lueHesapSecim.EditValue == null)
            {
                gridControl1.DataSource = null;
                return;
            }

            using (DbButceOtomasyonEntities7 context = new DbButceOtomasyonEntities7())
            {
                string secilenHesap = lueHesapSecim.Text;

                var veriler = (from x in context.tbl_HesapGecmisi
                               where x.HesapAdi == secilenHesap
                               orderby x.HesapGecmisiTarih descending
                               select new
                               {
                                   ID = x.HesapGecmisID,
                                   IslemTuru = x.HesapGecmisiTutar >= 0 ? "GELİR" : "GİDER",
                                   Aciklama = x.HesapGecmisiAciklama,
                                   Tutar = x.HesapGecmisiTutar,
                                   Tarih = x.HesapGecmisiTarih
                               }).ToList();

                gridControl1.DataSource = veriler;

                if (gridView1.Columns["ID"] != null) gridView1.Columns["ID"].Visible = false;
                if (gridView1.Columns["IslemTuru"] != null) gridView1.Columns["IslemTuru"].Visible = false;

                if (gridView1.Columns["Tarih"] != null)
                {
                    gridView1.Columns["Tarih"].DisplayFormat.FormatType = FormatType.DateTime;
                    gridView1.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                }

                if (gridView1.Columns["Tutar"] != null)
                {
                    // Toplam hesaplama kısmı kaldırıldı.
                    gridView1.Columns["Tutar"].DisplayFormat.FormatType = FormatType.Numeric;
                    gridView1.Columns["Tutar"].DisplayFormat.FormatString = "c2";
                }

                gridView1.BestFitColumns();
            }
        }

        void GridViewAyarlariniYap()
        {
            // FOOTER KAPATILDI
            gridView1.OptionsView.ShowFooter = false;

            gridView1.FocusRectStyle = DrawFocusRectStyle.None;
            this.Activated += HesapGecmisi_Activated;
        }

        private void gridView1_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName == "Tutar")
            {
                var tutarObj = gridView1.GetRowCellValue(e.RowHandle, "Tutar");

                if (tutarObj != null)
                {
                    decimal tutar = Convert.ToDecimal(tutarObj);

                    if (tutar >= 0) // GELİR
                    {
                        e.Appearance.ForeColor = Color.SpringGreen;
                        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                    }
                    else // GİDER
                    {
                        e.Appearance.ForeColor = Color.OrangeRed;
                        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                    }
                }
            }
        }
    }
}