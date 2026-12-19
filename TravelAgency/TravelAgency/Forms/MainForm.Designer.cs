namespace TravelAgency.Forms
{
    partial class MainForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManage = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCustomers = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPackages = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBookings = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatusUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusClock = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblBannerText = new System.Windows.Forms.Label();
            this.pnlCustomers = new System.Windows.Forms.Panel();
            this.lblCustomersTitle = new System.Windows.Forms.Label();
            this.lblCustomers = new System.Windows.Forms.Label();
            this.pnlPackages = new System.Windows.Forms.Panel();
            this.lblPackagesTitle = new System.Windows.Forms.Label();
            this.lblPackages = new System.Windows.Forms.Label();
            this.pnlBookings = new System.Windows.Forms.Panel();
            this.lblBookingsTitle = new System.Windows.Forms.Label();
            this.lblBookings = new System.Windows.Forms.Label();
            this.pnlRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.pnlUpcoming = new System.Windows.Forms.Panel();
            this.lblUpcoming = new System.Windows.Forms.Label();
            this.gridUpcoming = new System.Windows.Forms.DataGridView();
            this.panelChart = new System.Windows.Forms.Panel();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlCustomers.SuspendLayout();
            this.pnlPackages.SuspendLayout();
            this.pnlBookings.SuspendLayout();
            this.pnlRevenue.SuspendLayout();
            this.pnlUpcoming.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUpcoming)).BeginInit();
            this.panelChart.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuFile, this.mnuManage, this.mnuReports, this.mnuAdmin });
            this.menuStrip.BackColor = System.Drawing.Color.White;
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.TabIndex = 0;
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuLogout, this.mnuExit });
            this.mnuFile.Text = "&File";
            this.mnuFile.Name = "mnuFile";
            // 
            // mnuLogout
            // 
            this.mnuLogout.Text = "Log out";
            this.mnuLogout.Name = "mnuLogout";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);
            // 
            // mnuExit
            // 
            this.mnuExit.Text = "Exit";
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            // 
            // mnuManage
            // 
            this.mnuManage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuCustomers, this.mnuPackages, this.mnuBookings });
            this.mnuManage.Text = "&Manage";
            this.mnuManage.Name = "mnuManage";
            // 
            // mnuCustomers
            // 
            this.mnuCustomers.Text = "Customers";
            this.mnuCustomers.Name = "mnuCustomers";
            this.mnuCustomers.Click += new System.EventHandler(this.mnuCustomers_Click);
            // 
            // mnuPackages
            // 
            this.mnuPackages.Text = "Tour packages";
            this.mnuPackages.Name = "mnuPackages";
            this.mnuPackages.Click += new System.EventHandler(this.mnuPackages_Click);
            // 
            // mnuBookings
            // 
            this.mnuBookings.Text = "Bookings";
            this.mnuBookings.Name = "mnuBookings";
            this.mnuBookings.Click += new System.EventHandler(this.mnuBookings_Click);
            // 
            // mnuReports
            // 
            this.mnuReports.Text = "&Reports";
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Click += new System.EventHandler(this.mnuReports_Click);
            // 
            // mnuAdmin
            // 
            this.mnuAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuUsers });
            this.mnuAdmin.Text = "&Admin";
            this.mnuAdmin.Name = "mnuAdmin";
            // 
            // mnuUsers
            // 
            this.mnuUsers.Text = "Users";
            this.mnuUsers.Name = "mnuUsers";
            this.mnuUsers.Click += new System.EventHandler(this.mnuUsers_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatusUser, this.lblStatusClock });
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.TabIndex = 1;
            // 
            // lblStatusUser
            // 
            this.lblStatusUser.Spring = true;
            this.lblStatusUser.Text = "User";
            this.lblStatusUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatusUser.Name = "lblStatusUser";
            // 
            // lblStatusClock
            // 
            this.lblStatusClock.Text = "00:00";
            this.lblStatusClock.Name = "lblStatusClock";
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblWelcome);
            this.pnlTop.Controls.Add(this.lblBannerText);
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(190, 25, 40, 55);
            this.pnlTop.Location = new System.Drawing.Point(0, 24);
            this.pnlTop.Size = new System.Drawing.Size(1100, 78);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.TabIndex = 2;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(18, 10);
            this.lblWelcome.Text = "Welcome";
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.TabIndex = 0;
            // 
            // lblBannerText
            // 
            this.lblBannerText.AutoSize = true;
            this.lblBannerText.Location = new System.Drawing.Point(21, 50);
            this.lblBannerText.Text = "Here is what is happening at the agency today.";
            this.lblBannerText.ForeColor = System.Drawing.Color.FromArgb(215, 225, 235);
            this.lblBannerText.BackColor = System.Drawing.Color.Transparent;
            this.lblBannerText.Name = "lblBannerText";
            this.lblBannerText.TabIndex = 1;
            // 
            // pnlCustomers
            // 
            this.pnlCustomers.Controls.Add(this.lblCustomersTitle);
            this.pnlCustomers.Controls.Add(this.lblCustomers);
            this.pnlCustomers.BackColor = System.Drawing.Color.FromArgb(225, 255, 255, 255);
            this.pnlCustomers.Location = new System.Drawing.Point(20, 262);
            this.pnlCustomers.Size = new System.Drawing.Size(250, 84);
            this.pnlCustomers.Name = "pnlCustomers";
            this.pnlCustomers.TabIndex = 3;
            // 
            // lblCustomersTitle
            // 
            this.lblCustomersTitle.AutoSize = true;
            this.lblCustomersTitle.Location = new System.Drawing.Point(14, 12);
            this.lblCustomersTitle.Text = "Customers";
            this.lblCustomersTitle.ForeColor = System.Drawing.Color.FromArgb(80, 92, 104);
            this.lblCustomersTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCustomersTitle.Name = "lblCustomersTitle";
            this.lblCustomersTitle.TabIndex = 0;
            // 
            // lblCustomers
            // 
            this.lblCustomers.AutoSize = true;
            this.lblCustomers.Location = new System.Drawing.Point(12, 36);
            this.lblCustomers.Text = "0";
            this.lblCustomers.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblCustomers.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblCustomers.BackColor = System.Drawing.Color.Transparent;
            this.lblCustomers.Name = "lblCustomers";
            this.lblCustomers.TabIndex = 1;
            // 
            // pnlPackages
            // 
            this.pnlPackages.Controls.Add(this.lblPackagesTitle);
            this.pnlPackages.Controls.Add(this.lblPackages);
            this.pnlPackages.BackColor = System.Drawing.Color.FromArgb(225, 255, 255, 255);
            this.pnlPackages.Location = new System.Drawing.Point(290, 262);
            this.pnlPackages.Size = new System.Drawing.Size(250, 84);
            this.pnlPackages.Name = "pnlPackages";
            this.pnlPackages.TabIndex = 4;
            // 
            // lblPackagesTitle
            // 
            this.lblPackagesTitle.AutoSize = true;
            this.lblPackagesTitle.Location = new System.Drawing.Point(14, 12);
            this.lblPackagesTitle.Text = "Upcoming packages";
            this.lblPackagesTitle.ForeColor = System.Drawing.Color.FromArgb(80, 92, 104);
            this.lblPackagesTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPackagesTitle.Name = "lblPackagesTitle";
            this.lblPackagesTitle.TabIndex = 0;
            // 
            // lblPackages
            // 
            this.lblPackages.AutoSize = true;
            this.lblPackages.Location = new System.Drawing.Point(12, 36);
            this.lblPackages.Text = "0";
            this.lblPackages.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblPackages.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblPackages.BackColor = System.Drawing.Color.Transparent;
            this.lblPackages.Name = "lblPackages";
            this.lblPackages.TabIndex = 1;
            // 
            // pnlBookings
            // 
            this.pnlBookings.Controls.Add(this.lblBookingsTitle);
            this.pnlBookings.Controls.Add(this.lblBookings);
            this.pnlBookings.BackColor = System.Drawing.Color.FromArgb(225, 255, 255, 255);
            this.pnlBookings.Location = new System.Drawing.Point(560, 262);
            this.pnlBookings.Size = new System.Drawing.Size(250, 84);
            this.pnlBookings.Name = "pnlBookings";
            this.pnlBookings.TabIndex = 5;
            // 
            // lblBookingsTitle
            // 
            this.lblBookingsTitle.AutoSize = true;
            this.lblBookingsTitle.Location = new System.Drawing.Point(14, 12);
            this.lblBookingsTitle.Text = "Bookings this month";
            this.lblBookingsTitle.ForeColor = System.Drawing.Color.FromArgb(80, 92, 104);
            this.lblBookingsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBookingsTitle.Name = "lblBookingsTitle";
            this.lblBookingsTitle.TabIndex = 0;
            // 
            // lblBookings
            // 
            this.lblBookings.AutoSize = true;
            this.lblBookings.Location = new System.Drawing.Point(12, 36);
            this.lblBookings.Text = "0";
            this.lblBookings.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblBookings.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBookings.BackColor = System.Drawing.Color.Transparent;
            this.lblBookings.Name = "lblBookings";
            this.lblBookings.TabIndex = 1;
            // 
            // pnlRevenue
            // 
            this.pnlRevenue.Controls.Add(this.lblRevenueTitle);
            this.pnlRevenue.Controls.Add(this.lblRevenue);
            this.pnlRevenue.BackColor = System.Drawing.Color.FromArgb(225, 255, 255, 255);
            this.pnlRevenue.Location = new System.Drawing.Point(830, 262);
            this.pnlRevenue.Size = new System.Drawing.Size(250, 84);
            this.pnlRevenue.Name = "pnlRevenue";
            this.pnlRevenue.TabIndex = 6;
            // 
            // lblRevenueTitle
            // 
            this.lblRevenueTitle.AutoSize = true;
            this.lblRevenueTitle.Location = new System.Drawing.Point(14, 12);
            this.lblRevenueTitle.Text = "Revenue this month (TL)";
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(80, 92, 104);
            this.lblRevenueTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.TabIndex = 0;
            // 
            // lblRevenue
            // 
            this.lblRevenue.AutoSize = true;
            this.lblRevenue.Location = new System.Drawing.Point(12, 36);
            this.lblRevenue.Text = "0";
            this.lblRevenue.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblRevenue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblRevenue.BackColor = System.Drawing.Color.Transparent;
            this.lblRevenue.Name = "lblRevenue";
            this.lblRevenue.TabIndex = 1;
            // 
            // pnlUpcoming
            // 
            this.pnlUpcoming.Controls.Add(this.lblUpcoming);
            this.pnlUpcoming.Controls.Add(this.gridUpcoming);
            this.pnlUpcoming.BackColor = System.Drawing.Color.FromArgb(235, 255, 255, 255);
            this.pnlUpcoming.Location = new System.Drawing.Point(20, 366);
            this.pnlUpcoming.Size = new System.Drawing.Size(520, 360);
            this.pnlUpcoming.Name = "pnlUpcoming";
            this.pnlUpcoming.TabIndex = 7;
            // 
            // lblUpcoming
            // 
            this.lblUpcoming.AutoSize = true;
            this.lblUpcoming.Location = new System.Drawing.Point(14, 14);
            this.lblUpcoming.Text = "Packages that start in the next 30 days";
            this.lblUpcoming.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUpcoming.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblUpcoming.BackColor = System.Drawing.Color.Transparent;
            this.lblUpcoming.Name = "lblUpcoming";
            this.lblUpcoming.TabIndex = 0;
            // 
            // gridUpcoming
            // 
            this.gridUpcoming.Location = new System.Drawing.Point(14, 48);
            this.gridUpcoming.Size = new System.Drawing.Size(492, 298);
            this.gridUpcoming.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.gridUpcoming.ReadOnly = true;
            this.gridUpcoming.AllowUserToAddRows = false;
            this.gridUpcoming.AllowUserToDeleteRows = false;
            this.gridUpcoming.MultiSelect = false;
            this.gridUpcoming.RowHeadersVisible = false;
            this.gridUpcoming.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUpcoming.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridUpcoming.BackgroundColor = System.Drawing.Color.White;
            this.gridUpcoming.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridUpcoming.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridUpcoming.GridColor = System.Drawing.Color.FromArgb(226, 232, 236);
            this.gridUpcoming.EnableHeadersVisualStyles = false;
            this.gridUpcoming.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridUpcoming.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridUpcoming.ColumnHeadersHeight = 38;
            this.gridUpcoming.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(236, 239, 242);
            this.gridUpcoming.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.gridUpcoming.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.gridUpcoming.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(236, 239, 242);
            this.gridUpcoming.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 236);
            this.gridUpcoming.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.gridUpcoming.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.gridUpcoming.RowTemplate.Height = 32;
            this.gridUpcoming.Name = "gridUpcoming";
            this.gridUpcoming.TabIndex = 1;
            // 
            // panelChart
            // 
            this.panelChart.BackColor = System.Drawing.Color.FromArgb(235, 255, 255, 255);
            this.panelChart.Location = new System.Drawing.Point(560, 366);
            this.panelChart.Size = new System.Drawing.Size(520, 360);
            this.panelChart.Name = "panelChart";
            this.panelChart.TabIndex = 8;
            this.panelChart.Paint += new System.Windows.Forms.PaintEventHandler(this.panelChart_Paint);
            this.panelChart.Resize += new System.EventHandler(this.panelChart_Resize);
            // 
            // timerClock
            // 
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1100, 750);
            this.Controls.Add(this.panelChart);
            this.Controls.Add(this.pnlUpcoming);
            this.Controls.Add(this.pnlRevenue);
            this.Controls.Add(this.pnlBookings);
            this.Controls.Add(this.pnlPackages);
            this.Controls.Add(this.pnlCustomers);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.MainMenuStrip = this.menuStrip;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "MainForm";
            this.Text = "Travel Agency Manager";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlCustomers.ResumeLayout(false);
            this.pnlCustomers.PerformLayout();
            this.pnlPackages.ResumeLayout(false);
            this.pnlPackages.PerformLayout();
            this.pnlBookings.ResumeLayout(false);
            this.pnlBookings.PerformLayout();
            this.pnlRevenue.ResumeLayout(false);
            this.pnlRevenue.PerformLayout();
            this.pnlUpcoming.ResumeLayout(false);
            this.pnlUpcoming.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUpcoming)).EndInit();
            this.panelChart.ResumeLayout(false);
            this.panelChart.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuManage;
        private System.Windows.Forms.ToolStripMenuItem mnuCustomers;
        private System.Windows.Forms.ToolStripMenuItem mnuPackages;
        private System.Windows.Forms.ToolStripMenuItem mnuBookings;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuAdmin;
        private System.Windows.Forms.ToolStripMenuItem mnuUsers;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusUser;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusClock;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblBannerText;
        private System.Windows.Forms.Panel pnlCustomers;
        private System.Windows.Forms.Label lblCustomersTitle;
        private System.Windows.Forms.Label lblCustomers;
        private System.Windows.Forms.Panel pnlPackages;
        private System.Windows.Forms.Label lblPackagesTitle;
        private System.Windows.Forms.Label lblPackages;
        private System.Windows.Forms.Panel pnlBookings;
        private System.Windows.Forms.Label lblBookingsTitle;
        private System.Windows.Forms.Label lblBookings;
        private System.Windows.Forms.Panel pnlRevenue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Panel pnlUpcoming;
        private System.Windows.Forms.Label lblUpcoming;
        private System.Windows.Forms.DataGridView gridUpcoming;
        private System.Windows.Forms.Panel panelChart;
        private System.Windows.Forms.Timer timerClock;
    }
}
