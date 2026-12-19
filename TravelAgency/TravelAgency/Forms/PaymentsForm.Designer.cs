namespace TravelAgency.Forms
{
    partial class PaymentsForm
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblPaid = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.btnFullBalance = new System.Windows.Forms.Button();
            this.btnAddPayment = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblSubHeader);
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(420, 66);
            this.pnlHeader.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(18, 8);
            this.lblHeader.Text = "Payments";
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
            this.lblSubHeader.Text = "Record a payment for this booking";
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(80, 92, 104);
            this.lblSubHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.TabIndex = 1;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(15, 81);
            this.lblInfo.Text = "Booking";
            this.lblInfo.AutoSize = false;
            this.lblInfo.Size = new System.Drawing.Size(380, 50);
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.TabIndex = 1;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(15, 138);
            this.lblTotal.Text = "Total: 0";
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 2;
            // 
            // lblPaid
            // 
            this.lblPaid.AutoSize = true;
            this.lblPaid.Location = new System.Drawing.Point(15, 166);
            this.lblPaid.Text = "Paid: 0";
            this.lblPaid.Name = "lblPaid";
            this.lblPaid.TabIndex = 3;
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Location = new System.Drawing.Point(15, 194);
            this.lblBalance.Text = "Balance: 0";
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(169, 68, 66);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.TabIndex = 4;
            // 
            // grpAdd
            // 
            this.grpAdd.Controls.Add(this.lblAmount);
            this.grpAdd.Controls.Add(this.numAmount);
            this.grpAdd.Controls.Add(this.btnFullBalance);
            this.grpAdd.Location = new System.Drawing.Point(15, 231);
            this.grpAdd.Size = new System.Drawing.Size(380, 110);
            this.grpAdd.Text = "Add a payment";
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.TabIndex = 5;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(15, 28);
            this.lblAmount.Text = "Amount (TL) *";
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.TabIndex = 0;
            // 
            // numAmount
            // 
            this.numAmount.Location = new System.Drawing.Point(15, 52);
            this.numAmount.Size = new System.Drawing.Size(220, 25);
            this.numAmount.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.numAmount.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numAmount.DecimalPlaces = 2;
            this.numAmount.ThousandsSeparator = true;
            this.numAmount.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            this.numAmount.Name = "numAmount";
            this.numAmount.TabIndex = 1;
            // 
            // btnFullBalance
            // 
            this.btnFullBalance.Location = new System.Drawing.Point(250, 50);
            this.btnFullBalance.Size = new System.Drawing.Size(110, 30);
            this.btnFullBalance.Text = "Full balance";
            this.btnFullBalance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFullBalance.BackColor = System.Drawing.Color.FromArgb(233, 236, 239);
            this.btnFullBalance.ForeColor = System.Drawing.Color.Black;
            this.btnFullBalance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFullBalance.FlatAppearance.BorderSize = 0;
            this.btnFullBalance.Name = "btnFullBalance";
            this.btnFullBalance.TabIndex = 2;
            this.btnFullBalance.Click += new System.EventHandler(this.btnFullBalance_Click);
            // 
            // btnAddPayment
            // 
            this.btnAddPayment.Location = new System.Drawing.Point(15, 356);
            this.btnAddPayment.Size = new System.Drawing.Size(380, 42);
            this.btnAddPayment.Text = "Add payment";
            this.btnAddPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddPayment.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnAddPayment.ForeColor = System.Drawing.Color.White;
            this.btnAddPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPayment.FlatAppearance.BorderSize = 0;
            this.btnAddPayment.Name = "btnAddPayment";
            this.btnAddPayment.TabIndex = 6;
            this.btnAddPayment.Click += new System.EventHandler(this.btnAddPayment_Click);
            // 
            // PaymentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(420, 446);
            this.Controls.Add(this.btnAddPayment);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.lblPaid);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "PaymentsForm";
            this.Text = "Payments";
            this.Load += new System.EventHandler(this.PaymentsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubHeader;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPaid;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Button btnFullBalance;
        private System.Windows.Forms.Button btnAddPayment;
    }
}
