namespace ButceYonetimOtomasyon.Forms
{
    partial class FrmTakvim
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
            this.components = new System.ComponentModel.Container();
            this.panelUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.schedulerControl1 = new DevExpress.XtraScheduler.SchedulerControl();
            this.schedulerStorage1 = new DevExpress.XtraScheduler.SchedulerStorage(this.components); // DEPO TANIMLANDI
            this.panelSag = new DevExpress.XtraEditors.GroupControl();
            this.pnlYaklasan = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.dateNavigator1 = new DevExpress.XtraScheduler.DateNavigator();

            this.panelUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerStorage1)).BeginInit(); // DEPO BAŞLATILDI
            ((System.ComponentModel.ISupportInitialize)(this.panelSag)).BeginInit();
            this.panelSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dateNavigator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateNavigator1.CalendarTimeProperties)).BeginInit();
            this.SuspendLayout();

            // 
            // panelUst
            // 
            this.panelUst.BackColor = System.Drawing.Color.Transparent;
            this.panelUst.Controls.Add(this.lblBaslik);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(900, 57);
            this.panelUst.TabIndex = 0;

            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(15, 8);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(289, 41);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "FİNANSAL TAKVİM";

            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 57);
            this.splitContainer1.Name = "splitContainer1";

            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.schedulerControl1);

            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(40)))));
            this.splitContainer1.Panel2.Controls.Add(this.panelSag);
            this.splitContainer1.Panel2.Controls.Add(this.dateNavigator1);
            this.splitContainer1.Size = new System.Drawing.Size(900, 431);
            this.splitContainer1.SplitterDistance = 601;
            this.splitContainer1.TabIndex = 1;

            // 
            // schedulerControl1
            // 
            this.schedulerControl1.ActiveViewType = DevExpress.XtraScheduler.SchedulerViewType.Month;

            // --- KRİTİK BAĞLANTI: Takvimi Depoya Bağlıyoruz ---
            this.schedulerControl1.DataStorage = this.schedulerStorage1;
            // -------------------------------------------------

            this.schedulerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.schedulerControl1.Location = new System.Drawing.Point(0, 0);
            this.schedulerControl1.Name = "schedulerControl1";
            this.schedulerControl1.Size = new System.Drawing.Size(601, 431);
            this.schedulerControl1.Start = System.DateTime.Now;
            this.schedulerControl1.TabIndex = 0;
            this.schedulerControl1.Text = "schedulerControl1";
            this.schedulerControl1.AppointmentViewInfoCustomizing += new DevExpress.XtraScheduler.AppointmentViewInfoCustomizingEventHandler(this.schedulerControl1_AppointmentViewInfoCustomizing);

            // 
            // panelSag
            // 
            this.panelSag.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.panelSag.Appearance.Options.UseBackColor = true;
            this.panelSag.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSag.Controls.Add(this.pnlYaklasan);
            this.panelSag.Controls.Add(this.label1);
            this.panelSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSag.Location = new System.Drawing.Point(0, 248);
            this.panelSag.Name = "panelSag";
            this.panelSag.ShowCaption = false;
            this.panelSag.Size = new System.Drawing.Size(296, 183);
            this.panelSag.TabIndex = 1;

            // 
            // pnlYaklasan
            // 
            this.pnlYaklasan.AutoScroll = true;
            this.pnlYaklasan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlYaklasan.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlYaklasan.Location = new System.Drawing.Point(0, 42);
            this.pnlYaklasan.Name = "pnlYaklasan";
            this.pnlYaklasan.Padding = new System.Windows.Forms.Padding(8);
            this.pnlYaklasan.Size = new System.Drawing.Size(296, 141);
            this.pnlYaklasan.TabIndex = 1;
            this.pnlYaklasan.WrapContents = false;

            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(8);
            this.label1.Size = new System.Drawing.Size(296, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "YAKLAŞAN ÖDEMELER";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dateNavigator1
            // 
            this.dateNavigator1.Dock = System.Windows.Forms.DockStyle.Top;
            this.dateNavigator1.FirstDayOfWeek = System.DayOfWeek.Monday;
            this.dateNavigator1.Location = new System.Drawing.Point(0, 0);
            this.dateNavigator1.Name = "dateNavigator1";

            // --- KRİTİK BAĞLANTI: Takvim Gezginini Takvime Bağlıyoruz ---
            this.dateNavigator1.SchedulerControl = this.schedulerControl1;
            // -----------------------------------------------------------

            this.dateNavigator1.Size = new System.Drawing.Size(296, 248);
            this.dateNavigator1.TabIndex = 0;

            // 
            // FrmTakvim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(900, 488);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.panelUst);
            this.Name = "FrmTakvim";
            this.Text = "Finansal Takvim";
            this.Load += new System.EventHandler(this.FrmTakvim_Load);
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.schedulerControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerStorage1)).EndInit(); // BAŞLATILDI
            ((System.ComponentModel.ISupportInitialize)(this.panelSag)).EndInit();
            this.panelSag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dateNavigator1.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateNavigator1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private DevExpress.XtraScheduler.SchedulerControl schedulerControl1;

        // --- BURASI EKLENDİ ---
        private DevExpress.XtraScheduler.SchedulerStorage schedulerStorage1;
        // ---------------------

        private DevExpress.XtraScheduler.DateNavigator dateNavigator1;
        private DevExpress.XtraEditors.GroupControl panelSag;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel pnlYaklasan;
    }
}