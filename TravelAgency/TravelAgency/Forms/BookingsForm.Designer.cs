namespace TravelAgency.Forms
{
    partial class BookingsForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.grpNew = new System.Windows.Forms.GroupBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblPackage = new System.Windows.Forms.Label();
            this.cboPackage = new System.Windows.Forms.ComboBox();
            this.lblPackageInfo = new System.Windows.Forms.Label();
            this.lblPersons = new System.Windows.Forms.Label();
            this.numPersons = new System.Windows.Forms.NumericUpDown();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblFirstPayment = new System.Windows.Forms.Label();
            this.numFirstPayment = new System.Windows.Forms.NumericUpDown();
            this.lblMethod = new System.Windows.Forms.Label();
            this.rbCash = new System.Windows.Forms.RadioButton();
            this.rbCard = new System.Windows.Forms.RadioButton();
            this.rbTransfer = new System.Windows.Forms.RadioButton();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpSelected = new System.Windows.Forms.GroupBox();
            this.lblSelected = new System.Windows.Forms.Label();
            this.lblNewStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnChangeStatus = new System.Windows.Forms.Button();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cboFilter = new System.Windows.Forms.ComboBox();
            this.gridBookings = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.grpNew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPersons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFirstPayment)).BeginInit();
            this.grpSelected.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBookings)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblSubHeader);
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1200, 66);
            this.pnlHeader.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(18, 8);
            this.lblHeader.Text = "Bookings";
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 0;
            // 
            // lblSubHeader
            // 
            this.lblSubHeader.AutoSize = true;
            this.lblSubHeader.Location = new System.Drawing.Point(20, 39);
            this.lblSubHeader.Text = "Create bookings and follow their status";
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(80, 92, 104);
            this.lblSubHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.TabIndex = 1;
            // 
            // grpNew
            // 
            this.grpNew.Controls.Add(this.lblCustomer);
            this.grpNew.Controls.Add(this.cboCustomer);
            this.grpNew.Controls.Add(this.lblPackage);
            this.grpNew.Controls.Add(this.cboPackage);
            this.grpNew.Controls.Add(this.lblPackageInfo);
            this.grpNew.Controls.Add(this.lblPersons);
            this.grpNew.Controls.Add(this.numPersons);
            this.grpNew.Controls.Add(this.lblTotal);
            this.grpNew.Controls.Add(this.lblFirstPayment);
            this.grpNew.Controls.Add(this.numFirstPayment);
            this.grpNew.Controls.Add(this.lblMethod);
            this.grpNew.Controls.Add(this.rbCash);
            this.grpNew.Controls.Add(this.rbCard);
            this.grpNew.Controls.Add(this.rbTransfer);
            this.grpNew.Location = new System.Drawing.Point(12, 78);
            this.grpNew.Size = new System.Drawing.Size(360, 340);
            this.grpNew.Text = "New booking";
            this.grpNew.Name = "grpNew";
            this.grpNew.TabIndex = 1;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(15, 28);
            this.lblCustomer.Text = "Customer *";
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.TabIndex = 0;
            // 
            // cboCustomer
            // 
            this.cboCustomer.Location = new System.Drawing.Point(15, 50);
            this.cboCustomer.Size = new System.Drawing.Size(330, 25);
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.TabIndex = 1;
            // 
            // lblPackage
            // 
            this.lblPackage.AutoSize = true;
            this.lblPackage.Location = new System.Drawing.Point(15, 85);
            this.lblPackage.Text = "Tour package *";
            this.lblPackage.Name = "lblPackage";
            this.lblPackage.TabIndex = 2;
            // 
            // cboPackage
            // 
            this.cboPackage.Location = new System.Drawing.Point(15, 107);
            this.cboPackage.Size = new System.Drawing.Size(330, 25);
            this.cboPackage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPackage.Name = "cboPackage";
            this.cboPackage.TabIndex = 3;
            this.cboPackage.SelectedIndexChanged += new System.EventHandler(this.ShowTotal);
            // 
            // lblPackageInfo
            // 
            this.lblPackageInfo.AutoSize = true;
            this.lblPackageInfo.Location = new System.Drawing.Point(15, 140);
            this.lblPackageInfo.Text = "Price: -    Seats left: -";
            this.lblPackageInfo.AutoSize = false;
            this.lblPackageInfo.Size = new System.Drawing.Size(330, 20);
            this.lblPackageInfo.ForeColor = System.Drawing.Color.FromArgb(110, 115, 120);
            this.lblPackageInfo.Name = "lblPackageInfo";
            this.lblPackageInfo.TabIndex = 4;
            // 
            // lblPersons
            // 
            this.lblPersons.AutoSize = true;
            this.lblPersons.Location = new System.Drawing.Point(15, 168);
            this.lblPersons.Text = "Persons *";
            this.lblPersons.Name = "lblPersons";
            this.lblPersons.TabIndex = 5;
            // 
            // numPersons
            // 
            this.numPersons.Location = new System.Drawing.Point(15, 190);
            this.numPersons.Size = new System.Drawing.Size(120, 25);
            this.numPersons.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numPersons.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPersons.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPersons.Name = "numPersons";
            this.numPersons.TabIndex = 6;
            this.numPersons.ValueChanged += new System.EventHandler(this.ShowTotal);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(150, 190);
            this.lblTotal.Text = "Total: 0 TL";
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 7;
            // 
            // lblFirstPayment
            // 
            this.lblFirstPayment.AutoSize = true;
            this.lblFirstPayment.Location = new System.Drawing.Point(15, 225);
            this.lblFirstPayment.Text = "First payment (TL)";
            this.lblFirstPayment.Name = "lblFirstPayment";
            this.lblFirstPayment.TabIndex = 8;
            // 
            // numFirstPayment
            // 
            this.numFirstPayment.Location = new System.Drawing.Point(15, 247);
            this.numFirstPayment.Size = new System.Drawing.Size(150, 25);
            this.numFirstPayment.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.numFirstPayment.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numFirstPayment.DecimalPlaces = 2;
            this.numFirstPayment.ThousandsSeparator = true;
            this.numFirstPayment.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            this.numFirstPayment.Name = "numFirstPayment";
            this.numFirstPayment.TabIndex = 9;
            // 
            // lblMethod
            // 
            this.lblMethod.AutoSize = true;
            this.lblMethod.Location = new System.Drawing.Point(15, 282);
            this.lblMethod.Text = "Payment method";
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.TabIndex = 10;
            // 
            // rbCash
            // 
            this.rbCash.Location = new System.Drawing.Point(15, 304);
            this.rbCash.Size = new System.Drawing.Size(85, 24);
            this.rbCash.Text = "Cash";
            this.rbCash.Checked = true;
            this.rbCash.TabStop = true;
            this.rbCash.Name = "rbCash";
            this.rbCash.TabIndex = 11;
            // 
            // rbCard
            // 
            this.rbCard.Location = new System.Drawing.Point(105, 304);
            this.rbCard.Size = new System.Drawing.Size(85, 24);
            this.rbCard.Text = "Card";
            this.rbCard.Name = "rbCard";
            this.rbCard.TabIndex = 12;
            // 
            // rbTransfer
            // 
            this.rbTransfer.Location = new System.Drawing.Point(195, 304);
            this.rbTransfer.Size = new System.Drawing.Size(85, 24);
            this.rbTransfer.Text = "Transfer";
            this.rbTransfer.Name = "rbTransfer";
            this.rbTransfer.TabIndex = 13;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 428);
            this.btnAdd.Size = new System.Drawing.Size(360, 40);
            this.btnAdd.Text = "Create booking";
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grpSelected
            // 
            this.grpSelected.Controls.Add(this.lblSelected);
            this.grpSelected.Controls.Add(this.lblNewStatus);
            this.grpSelected.Controls.Add(this.cboStatus);
            this.grpSelected.Controls.Add(this.btnChangeStatus);
            this.grpSelected.Controls.Add(this.btnPayments);
            this.grpSelected.Controls.Add(this.btnDelete);
            this.grpSelected.Location = new System.Drawing.Point(12, 481);
            this.grpSelected.Size = new System.Drawing.Size(360, 170);
            this.grpSelected.Text = "Selected booking";
            this.grpSelected.Name = "grpSelected";
            this.grpSelected.TabIndex = 3;
            // 
            // lblSelected
            // 
            this.lblSelected.AutoSize = true;
            this.lblSelected.Location = new System.Drawing.Point(15, 28);
            this.lblSelected.Text = "No booking selected.";
            this.lblSelected.AutoSize = false;
            this.lblSelected.Size = new System.Drawing.Size(330, 40);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.TabIndex = 0;
            // 
            // lblNewStatus
            // 
            this.lblNewStatus.AutoSize = true;
            this.lblNewStatus.Location = new System.Drawing.Point(15, 75);
            this.lblNewStatus.Text = "Status:";
            this.lblNewStatus.Name = "lblNewStatus";
            this.lblNewStatus.TabIndex = 1;
            // 
            // cboStatus
            // 
            this.cboStatus.Location = new System.Drawing.Point(75, 72);
            this.cboStatus.Size = new System.Drawing.Size(150, 25);
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Items.AddRange(new object[] { "Pending", "Confirmed", "Completed", "Cancelled" });
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.TabIndex = 2;
            // 
            // btnChangeStatus
            // 
            this.btnChangeStatus.Location = new System.Drawing.Point(235, 70);
            this.btnChangeStatus.Size = new System.Drawing.Size(110, 30);
            this.btnChangeStatus.Text = "Save status";
            this.btnChangeStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangeStatus.BackColor = System.Drawing.Color.FromArgb(96, 112, 128);
            this.btnChangeStatus.ForeColor = System.Drawing.Color.White;
            this.btnChangeStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeStatus.FlatAppearance.BorderSize = 0;
            this.btnChangeStatus.Name = "btnChangeStatus";
            this.btnChangeStatus.TabIndex = 3;
            this.btnChangeStatus.Click += new System.EventHandler(this.btnChangeStatus_Click);
            // 
            // btnPayments
            // 
            this.btnPayments.Location = new System.Drawing.Point(15, 115);
            this.btnPayments.Size = new System.Drawing.Size(160, 36);
            this.btnPayments.Text = "Payments...";
            this.btnPayments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPayments.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnPayments.ForeColor = System.Drawing.Color.White;
            this.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayments.FlatAppearance.BorderSize = 0;
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.TabIndex = 4;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(185, 115);
            this.btnDelete.Size = new System.Drawing.Size(160, 36);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(169, 68, 66);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(390, 83);
            this.lblSearch.Text = "Search:";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 4;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(455, 80);
            this.txtSearch.Size = new System.Drawing.Size(230, 25);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(700, 83);
            this.lblFilter.Text = "Status:";
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.TabIndex = 6;
            // 
            // cboFilter
            // 
            this.cboFilter.Location = new System.Drawing.Point(760, 80);
            this.cboFilter.Size = new System.Drawing.Size(150, 25);
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter.Items.AddRange(new object[] { "All", "Pending", "Confirmed", "Completed", "Cancelled" });
            this.cboFilter.Name = "cboFilter";
            this.cboFilter.TabIndex = 7;
            this.cboFilter.SelectedIndexChanged += new System.EventHandler(this.cboFilter_SelectedIndexChanged);
            // 
            // gridBookings
            // 
            this.gridBookings.Location = new System.Drawing.Point(390, 118);
            this.gridBookings.Size = new System.Drawing.Size(790, 540);
            this.gridBookings.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.gridBookings.ReadOnly = true;
            this.gridBookings.AllowUserToAddRows = false;
            this.gridBookings.AllowUserToDeleteRows = false;
            this.gridBookings.MultiSelect = false;
            this.gridBookings.RowHeadersVisible = false;
            this.gridBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridBookings.BackgroundColor = System.Drawing.Color.White;
            this.gridBookings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridBookings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridBookings.GridColor = System.Drawing.Color.FromArgb(226, 232, 236);
            this.gridBookings.EnableHeadersVisualStyles = false;
            this.gridBookings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridBookings.ColumnHeadersHeight = 38;
            this.gridBookings.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(236, 239, 242);
            this.gridBookings.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.gridBookings.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.gridBookings.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(236, 239, 242);
            this.gridBookings.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 236);
            this.gridBookings.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.gridBookings.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.gridBookings.RowTemplate.Height = 32;
            this.gridBookings.Name = "gridBookings";
            this.gridBookings.TabIndex = 8;
            this.gridBookings.SelectionChanged += new System.EventHandler(this.gridBookings_SelectionChanged);
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(390, 671);
            this.lblSummary.Text = "0 bookings";
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(110, 115, 120);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.TabIndex = 9;
            // 
            // BookingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 706);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.gridBookings);
            this.Controls.Add(this.cboFilter);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.grpSelected);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpNew);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.MinimumSize = new System.Drawing.Size(1100, 720);
            this.Name = "BookingsForm";
            this.Text = "Bookings";
            this.Load += new System.EventHandler(this.BookingsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpNew.ResumeLayout(false);
            this.grpNew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPersons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFirstPayment)).EndInit();
            this.grpSelected.ResumeLayout(false);
            this.grpSelected.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBookings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubHeader;
        private System.Windows.Forms.GroupBox grpNew;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Label lblPackage;
        private System.Windows.Forms.ComboBox cboPackage;
        private System.Windows.Forms.Label lblPackageInfo;
        private System.Windows.Forms.Label lblPersons;
        private System.Windows.Forms.NumericUpDown numPersons;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblFirstPayment;
        private System.Windows.Forms.NumericUpDown numFirstPayment;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.RadioButton rbCash;
        private System.Windows.Forms.RadioButton rbCard;
        private System.Windows.Forms.RadioButton rbTransfer;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.GroupBox grpSelected;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.Label lblNewStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnChangeStatus;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.DataGridView gridBookings;
        private System.Windows.Forms.Label lblSummary;
    }
}
