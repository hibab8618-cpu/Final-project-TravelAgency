namespace TravelAgency.Forms
{
    partial class UsersForm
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
            this.grpUser = new System.Windows.Forms.GroupBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPasswordHint = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.gridUsers = new System.Windows.Forms.DataGridView();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblSubHeader);
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(900, 66);
            this.pnlHeader.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(18, 8);
            this.lblHeader.Text = "Users";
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
            this.lblSubHeader.Text = "Employees who can use the program";
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(80, 92, 104);
            this.lblSubHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.TabIndex = 1;
            // 
            // grpUser
            // 
            this.grpUser.Controls.Add(this.lblUsername);
            this.grpUser.Controls.Add(this.txtUsername);
            this.grpUser.Controls.Add(this.lblFullName);
            this.grpUser.Controls.Add(this.txtFullName);
            this.grpUser.Controls.Add(this.lblRole);
            this.grpUser.Controls.Add(this.cboRole);
            this.grpUser.Controls.Add(this.chkActive);
            this.grpUser.Controls.Add(this.lblPassword);
            this.grpUser.Controls.Add(this.txtPassword);
            this.grpUser.Controls.Add(this.lblPasswordHint);
            this.grpUser.Location = new System.Drawing.Point(12, 78);
            this.grpUser.Size = new System.Drawing.Size(320, 300);
            this.grpUser.Text = "User details";
            this.grpUser.Name = "grpUser";
            this.grpUser.TabIndex = 1;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(15, 28);
            this.lblUsername.Text = "Username *";
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 0;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(15, 50);
            this.txtUsername.Size = new System.Drawing.Size(290, 25);
            this.txtUsername.MaxLength = 20;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.TabIndex = 1;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(15, 85);
            this.lblFullName.Text = "Full name *";
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.TabIndex = 2;
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(15, 107);
            this.txtFullName.Size = new System.Drawing.Size(290, 25);
            this.txtFullName.MaxLength = 60;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.TabIndex = 3;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(15, 142);
            this.lblRole.Text = "Role *";
            this.lblRole.Name = "lblRole";
            this.lblRole.TabIndex = 4;
            // 
            // cboRole
            // 
            this.cboRole.Location = new System.Drawing.Point(15, 164);
            this.cboRole.Size = new System.Drawing.Size(140, 25);
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Items.AddRange(new object[] { "Admin", "Agent" });
            this.cboRole.Name = "cboRole";
            this.cboRole.TabIndex = 5;
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Location = new System.Drawing.Point(170, 166);
            this.chkActive.Text = "Active";
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Name = "chkActive";
            this.chkActive.TabIndex = 6;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(15, 199);
            this.lblPassword.Text = "Password";
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 7;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(15, 221);
            this.txtPassword.Size = new System.Drawing.Size(290, 25);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.MaxLength = 30;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.TabIndex = 8;
            // 
            // lblPasswordHint
            // 
            this.lblPasswordHint.AutoSize = true;
            this.lblPasswordHint.Location = new System.Drawing.Point(15, 255);
            this.lblPasswordHint.Text = "New user: at least 6 characters.\r\nUpdate: leave empty to keep the old password.";
            this.lblPasswordHint.AutoSize = false;
            this.lblPasswordHint.Size = new System.Drawing.Size(290, 40);
            this.lblPasswordHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPasswordHint.ForeColor = System.Drawing.Color.FromArgb(110, 115, 120);
            this.lblPasswordHint.Name = "lblPasswordHint";
            this.lblPasswordHint.TabIndex = 9;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 388);
            this.btnAdd.Size = new System.Drawing.Size(150, 38);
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
            this.btnUpdate.Location = new System.Drawing.Point(172, 388);
            this.btnUpdate.Size = new System.Drawing.Size(150, 38);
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
            this.btnDelete.Location = new System.Drawing.Point(12, 434);
            this.btnDelete.Size = new System.Drawing.Size(150, 38);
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
            this.btnClear.Location = new System.Drawing.Point(172, 434);
            this.btnClear.Size = new System.Drawing.Size(150, 38);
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
            // gridUsers
            // 
            this.gridUsers.Location = new System.Drawing.Point(350, 78);
            this.gridUsers.Size = new System.Drawing.Size(530, 440);
            this.gridUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.gridUsers.ReadOnly = true;
            this.gridUsers.AllowUserToAddRows = false;
            this.gridUsers.AllowUserToDeleteRows = false;
            this.gridUsers.MultiSelect = false;
            this.gridUsers.RowHeadersVisible = false;
            this.gridUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridUsers.BackgroundColor = System.Drawing.Color.White;
            this.gridUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridUsers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridUsers.GridColor = System.Drawing.Color.FromArgb(226, 232, 236);
            this.gridUsers.EnableHeadersVisualStyles = false;
            this.gridUsers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridUsers.ColumnHeadersHeight = 38;
            this.gridUsers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(236, 239, 242);
            this.gridUsers.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.gridUsers.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.gridUsers.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(236, 239, 242);
            this.gridUsers.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 228, 236);
            this.gridUsers.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.gridUsers.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.gridUsers.RowTemplate.Height = 32;
            this.gridUsers.Name = "gridUsers";
            this.gridUsers.TabIndex = 6;
            this.gridUsers.SelectionChanged += new System.EventHandler(this.gridUsers_SelectionChanged);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // UsersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(900, 536);
            this.Controls.Add(this.gridUsers);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpUser);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.MinimumSize = new System.Drawing.Size(850, 550);
            this.Name = "UsersForm";
            this.Text = "Users";
            this.Load += new System.EventHandler(this.UsersForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpUser.ResumeLayout(false);
            this.grpUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubHeader;
        private System.Windows.Forms.GroupBox grpUser;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPasswordHint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView gridUsers;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
