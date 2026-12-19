namespace TravelAgency.Forms
{
    partial class PackagesForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.grpPackage = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.cboCity = new System.Windows.Forms.ComboBox();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblDays = new System.Windows.Forms.Label();
            this.numDays = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblSeats = new System.Windows.Forms.Label();
            this.numSeats = new System.Windows.Forms.NumericUpDown();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblViewOnly = new System.Windows.Forms.Label();
            this.gridPackages = new System.Windows.Forms.DataGridView();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpPackage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeats)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPackages)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblSubHeader);
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1100, 66);
            this.pnlHeader.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(18, 8);
            this.lblHeader.Text = "Tour packages";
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
            this.lblSubHeader.Text = "The trips offered by the agency";
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(80, 92, 104);
            this.lblSubHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.TabIndex = 1;
            // 
            // grpPackage
            // 
            this.grpPackage.Controls.Add(this.lblName);
            this.grpPackage.Controls.Add(this.txtName);
            this.grpPackage.Controls.Add(this.lblCity);
            this.grpPackage.Controls.Add(this.cboCity);
            this.grpPackage.Controls.Add(this.lblStart);
            this.grpPackage.Controls.Add(this.dtpStart);
            this.grpPackage.Controls.Add(this.lblDays);
            this.grpPackage.Controls.Add(this.numDays);
            this.grpPackage.Controls.Add(this.lblPrice);
            this.grpPackage.Controls.Add(this.numPrice);
            this.grpPackage.Controls.Add(this.lblSeats);
            this.grpPackage.Controls.Add(this.numSeats);
            this.grpPackage.Controls.Add(this.chkActive);
            this.grpPackage.Location = new System.Drawing.Point(12, 78);
            this.grpPackage.Size = new System.Drawing.Size(340, 320);
            this.grpPackage.Text = "Package details";
            this.grpPackage.Name = "grpPackage";
            this.grpPackage.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 28);
            this.lblName.Text = "Package name *";
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 0;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(15, 50);
            this.txtName.Size = new System.Drawing.Size(310, 25);
            this.txtName.MaxLength = 60;
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 1;
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Location = new System.Drawing.Point(15, 85);
            this.lblCity.Text = "City *";
            this.lblCity.Name = "lblCity";
            this.lblCity.TabIndex = 2;
            // 
            // cboCity
            // 
            this.cboCity.Location = new System.Drawing.Point(15, 107);
            this.cboCity.Size = new System.Drawing.Size(310, 25);
            this.cboCity.Items.AddRange(new object[] { "Istanbul", "Cappadocia", "Antalya", "Marrakech", "Paris", "Dubai", "Rome", "London" });
            this.cboCity.Name = "cboCity";
            this.cboCity.TabIndex = 3;
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Location = new System.Drawing.Point(15, 142);
            this.lblStart.Text = "Start date *";
            this.lblStart.Name = "lblStart";
            this.lblStart.TabIndex = 4;
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new System.Drawing.Point(15, 164);
            this.dtpStart.Size = new System.Drawing.Size(310, 25);
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.CustomFormat = "dd/MM/yyyy";
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.TabIndex = 5;
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Location = new System.Drawing.Point(15, 199);
            this.lblDays.Text = "Days *";
            this.lblDays.Name = "lblDays";
            this.lblDays.TabIndex = 6;
            // 
            // numDays
            // 
            this.numDays.Location = new System.Drawing.Point(15, 221);
            this.numDays.Size = new System.Drawing.Size(140, 25);
            this.numDays.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDays.Value = new decimal(new int[] { 7, 0, 0, 0 });
            this.numDays.Name = "numDays";
            this.numDays.TabIndex = 7;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(185, 199);
            this.lblPrice.Text = "Price / person (TL) *";
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.TabIndex = 8;
            // 
            // numPrice
            // 
            this.numPrice.Location = new System.Drawing.Point(185, 221);
            this.numPrice.Size = new System.Drawing.Size(140, 25);
            this.numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numPrice.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.ThousandsSeparator = true;
            this.numPrice.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            this.numPrice.Name = "numPrice";
            this.numPrice.TabIndex = 9;
            // 
            // lblSeats
            // 
            this.lblSeats.AutoSize = true;
            this.lblSeats.Location = new System.Drawing.Point(15, 256);
            this.lblSeats.Text = "Seats *";
            this.lblSeats.Name = "lblSeats";
            this.lblSeats.TabIndex = 10;
            // 
            // numSeats
            // 
            this.numSeats.Location = new System.Drawing.Point(15, 278);
            this.numSeats.Size = new System.Drawing.Size(140, 25);
            this.numSeats.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numSeats.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSeats.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.numSeats.Name = "numSeats";
            this.numSeats.TabIndex = 11;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Location = new System.Drawing.Point(185, 280);
            this.chkActive.Text = "Active";
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Name = "chkActive";
            this.chkActive.TabIndex = 12;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 408);
            this.btnAdd.Size = new System.Drawing.Size(160, 38);
            this.btnAdd.Text = "Add";
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(192, 408);
            this.btnUpdate.Size = new System.Drawing.Size(160, 38);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(96, 112, 128);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(12, 454);
            this.btnDelete.Size = new System.Drawing.Size(160, 38);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(169, 68, 66);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(192, 454);
            this.btnClear.Size = new System.Drawing.Size(160, 38);
            this.btnClear.Text = "Clear";
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(233, 236, 239);
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Name = "btnClear";
            this.btnClear.TabIndex = 5;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblViewOnly
            // 
            this.lblViewOnly.AutoSize = true;
            this.lblViewOnly.Location = new System.Drawing.Point(12, 506);
            this.lblViewOnly.Text = "View only: only the admin can change packages.";
            this.lblViewOnly.ForeColor = System.Drawing.Color.FromArgb(169, 68, 66);
            this.lblViewOnly.Visible = false;
            this.lblViewOnly.Name = "lblViewOnly";
            this.lblViewOnly.TabIndex = 6;
            // 
            // gridPackages
            // 
            this.gridPackages.Location = new System.Drawing.Point(370, 78);
            this.gridPackages.Size = new System.Drawing.Size(710, 530);
            this.gridPackages.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.gridPackages.ReadOnly = true;
            this.gridPackages.AllowUserToAddRows = false;
            this.gridPackages.AllowUserToDeleteRows = false;
            this.gridPackages.MultiSelect = false;
            this.gridPackages.RowHeadersVisible = false;
            this.gridPackages.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPackages.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPackages.BackgroundColor = System.Drawing.Color.White;
            this.gridPackages.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridPackages.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridPackages.GridColor = System.Drawing.Color.FromArgb(226, 232, 236);
            this.gridPackages.EnableHeadersVisualStyles = false;
            this.gridPackages.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridPackages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridPackages.ColumnHeadersHeight = 38;
            this.gridPackages.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(236, 239, 242);
            this.gridPackages.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.gridPackages.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.gridPackages.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(236, 239, 242);
            this.gridPackages.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 236);
            this.gridPackages.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.gridPackages.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.gridPackages.RowTemplate.Height = 32;
            this.gridPackages.Name = "gridPackages";
            this.gridPackages.TabIndex = 7;
            this.gridPackages.SelectionChanged += new System.EventHandler(this.gridPackages_SelectionChanged);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // PackagesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1100, 626);
            this.Controls.Add(this.gridPackages);
            this.Controls.Add(this.lblViewOnly);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpPackage);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "PackagesForm";
            this.Text = "Tour packages";
            this.Load += new System.EventHandler(this.PackagesForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpPackage.ResumeLayout(false);
            this.grpPackage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeats)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPackages)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubHeader;
        private System.Windows.Forms.GroupBox grpPackage;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.ComboBox cboCity;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblSeats;
        private System.Windows.Forms.NumericUpDown numSeats;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblViewOnly;
        private System.Windows.Forms.DataGridView gridPackages;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
