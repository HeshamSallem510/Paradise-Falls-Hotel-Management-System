namespace ParadiseFalls.Users
{
    partial class frmAddUpdateUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            components = new System.ComponentModel.Container();
            btnClose = new Button();
            ctrlAddUpdatePerson1 = new ParadiseFalls.Person.ctrlAddUpdatePerson();
            lblAddUpdateUser = new Label();
            txtUserName = new MaterialTextBox2();
            materialLabel6 = new MaterialLabel();
            txtPassword = new MaterialTextBox2();
            materialLabel2 = new MaterialLabel();
            btnSave = new MaterialButton();
            materialLabel1 = new MaterialLabel();
            cbPermissions = new MaterialComboBox();
            chkIsActive = new MaterialCheckbox();
            materialLabel3 = new MaterialLabel();
            lblUserID = new MaterialLabel();
            errorProvider1 = new ErrorProvider(components);
            pnlTextBoxes = new Panel();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            pnlTextBoxes.SuspendLayout();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close;
            btnClose.Location = new Point(1068, 1);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 5;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ctrlAddUpdatePerson1
            // 
            ctrlAddUpdatePerson1.Location = new Point(1, 60);
            ctrlAddUpdatePerson1.Name = "ctrlAddUpdatePerson1";
            ctrlAddUpdatePerson1.Size = new Size(1106, 599);
            ctrlAddUpdatePerson1.TabIndex = 6;
            // 
            // lblAddUpdateUser
            // 
            lblAddUpdateUser.AutoSize = true;
            lblAddUpdateUser.Font = new Font("Roboto Light", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddUpdateUser.Location = new Point(431, 9);
            lblAddUpdateUser.Name = "lblAddUpdateUser";
            lblAddUpdateUser.Size = new Size(196, 35);
            lblAddUpdateUser.TabIndex = 14;
            lblAddUpdateUser.Text = "Add New User";
            // 
            // txtUserName
            // 
            txtUserName.AnimateReadOnly = false;
            txtUserName.BackgroundImageLayout = ImageLayout.None;
            txtUserName.CharacterCasing = CharacterCasing.Normal;
            txtUserName.Depth = 0;
            txtUserName.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtUserName.HideSelection = true;
            txtUserName.LeadingIcon = Properties.Resources.User_32;
            txtUserName.Location = new Point(3, 24);
            txtUserName.MaxLength = 32767;
            txtUserName.MouseState = MouseState.OUT;
            txtUserName.Name = "txtUserName";
            txtUserName.PasswordChar = '\0';
            txtUserName.PrefixSuffixText = null;
            txtUserName.ReadOnly = false;
            txtUserName.RightToLeft = RightToLeft.No;
            txtUserName.SelectedText = "";
            txtUserName.SelectionLength = 0;
            txtUserName.SelectionStart = 0;
            txtUserName.ShortcutsEnabled = true;
            txtUserName.Size = new Size(278, 48);
            txtUserName.TabIndex = 23;
            txtUserName.TabStop = false;
            txtUserName.TextAlign = HorizontalAlignment.Left;
            txtUserName.TrailingIcon = null;
            txtUserName.UseSystemPasswordChar = false;
            txtUserName.Validated += txtUserName_Validated;
            txtUserName.Validating += _ValidateEmptyTextBox;
            // 
            // materialLabel6
            // 
            materialLabel6.AutoSize = true;
            materialLabel6.Depth = 0;
            materialLabel6.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel6.Location = new Point(474, 526);
            materialLabel6.MouseState = MouseState.HOVER;
            materialLabel6.Name = "materialLabel6";
            materialLabel6.Size = new Size(76, 19);
            materialLabel6.TabIndex = 22;
            materialLabel6.Text = "Username:";
            // 
            // txtPassword
            // 
            txtPassword.AnimateReadOnly = false;
            txtPassword.BackgroundImageLayout = ImageLayout.None;
            txtPassword.CharacterCasing = CharacterCasing.Normal;
            txtPassword.Depth = 0;
            txtPassword.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPassword.HideSelection = true;
            txtPassword.LeadingIcon = Properties.Resources.password2;
            txtPassword.Location = new Point(3, 89);
            txtPassword.MaxLength = 32767;
            txtPassword.MouseState = MouseState.OUT;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PrefixSuffixText = null;
            txtPassword.ReadOnly = false;
            txtPassword.RightToLeft = RightToLeft.No;
            txtPassword.SelectedText = "";
            txtPassword.SelectionLength = 0;
            txtPassword.SelectionStart = 0;
            txtPassword.ShortcutsEnabled = true;
            txtPassword.Size = new Size(278, 48);
            txtPassword.TabIndex = 25;
            txtPassword.TabStop = false;
            txtPassword.TextAlign = HorizontalAlignment.Left;
            txtPassword.TrailingIcon = null;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Validating += _ValidateEmptyTextBox;
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(473, 599);
            materialLabel2.MouseState = MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(75, 19);
            materialLabel2.TabIndex = 24;
            materialLabel2.Text = "Password:";
            // 
            // btnSave
            // 
            btnSave.AutoSize = false;
            btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSave.Density = MaterialButton.MaterialButtonDensity.Default;
            btnSave.Depth = 0;
            btnSave.HighEmphasis = true;
            btnSave.Icon = Properties.Resources.save32;
            btnSave.Location = new Point(940, 687);
            btnSave.Margin = new Padding(4, 6, 4, 6);
            btnSave.MouseState = MouseState.HOVER;
            btnSave.Name = "btnSave";
            btnSave.NoAccentTextColor = Color.Empty;
            btnSave.Size = new Size(153, 36);
            btnSave.TabIndex = 26;
            btnSave.Text = "Save";
            btnSave.Type = MaterialButton.MaterialButtonType.Contained;
            btnSave.UseAccentColor = false;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(845, 433);
            materialLabel1.MouseState = MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(92, 19);
            materialLabel1.TabIndex = 27;
            materialLabel1.Text = "Permissions:";
            // 
            // cbPermissions
            // 
            cbPermissions.AutoResize = false;
            cbPermissions.BackColor = Color.FromArgb(255, 255, 255);
            cbPermissions.Depth = 0;
            cbPermissions.DrawMode = DrawMode.OwnerDrawVariable;
            cbPermissions.DropDownHeight = 174;
            cbPermissions.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPermissions.DropDownWidth = 121;
            cbPermissions.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbPermissions.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbPermissions.FormattingEnabled = true;
            cbPermissions.IntegralHeight = false;
            cbPermissions.ItemHeight = 43;
            cbPermissions.Location = new Point(943, 417);
            cbPermissions.MaxDropDownItems = 4;
            cbPermissions.MouseState = MouseState.OUT;
            cbPermissions.Name = "cbPermissions";
            cbPermissions.Size = new Size(150, 49);
            cbPermissions.StartIndex = 0;
            cbPermissions.TabIndex = 28;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Depth = 0;
            chkIsActive.Location = new Point(918, 590);
            chkIsActive.Margin = new Padding(0);
            chkIsActive.MouseLocation = new Point(-1, -1);
            chkIsActive.MouseState = MouseState.HOVER;
            chkIsActive.Name = "chkIsActive";
            chkIsActive.ReadOnly = false;
            chkIsActive.Ripple = true;
            chkIsActive.Size = new Size(78, 37);
            chkIsActive.TabIndex = 30;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // materialLabel3
            // 
            materialLabel3.AutoSize = true;
            materialLabel3.Depth = 0;
            materialLabel3.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel3.Location = new Point(923, 526);
            materialLabel3.MouseState = MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(51, 19);
            materialLabel3.TabIndex = 31;
            materialLabel3.Text = "UserID:";
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Depth = 0;
            lblUserID.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblUserID.Location = new Point(980, 526);
            lblUserID.MouseState = MouseState.HOVER;
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(8, 19);
            lblUserID.TabIndex = 32;
            lblUserID.Text = "_";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // pnlTextBoxes
            // 
            pnlTextBoxes.BackColor = SystemColors.Control;
            pnlTextBoxes.Controls.Add(txtUserName);
            pnlTextBoxes.Controls.Add(txtPassword);
            pnlTextBoxes.Location = new Point(554, 490);
            pnlTextBoxes.Name = "pnlTextBoxes";
            pnlTextBoxes.Size = new Size(324, 169);
            pnlTextBoxes.TabIndex = 33;
            // 
            // frmAddUpdateUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(1107, 738);
            Controls.Add(pnlTextBoxes);
            Controls.Add(lblUserID);
            Controls.Add(materialLabel3);
            Controls.Add(chkIsActive);
            Controls.Add(cbPermissions);
            Controls.Add(materialLabel1);
            Controls.Add(btnSave);
            Controls.Add(materialLabel2);
            Controls.Add(materialLabel6);
            Controls.Add(lblAddUpdateUser);
            Controls.Add(ctrlAddUpdatePerson1);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmAddUpdateUser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add/Update/Delete User";
            Load += frmAddUpdateUser_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            pnlTextBoxes.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private Person.ctrlAddUpdatePerson ctrlAddUpdatePerson1;
        private Label lblAddUpdateUser;
        private MaterialTextBox2 txtUserName;
        private MaterialLabel materialLabel6;
        private MaterialTextBox2 txtPassword;
        private MaterialLabel materialLabel2;
        private MaterialButton btnSave;
        private MaterialLabel materialLabel1;
        private MaterialComboBox cbPermissions;
        private MaterialCheckbox chkIsActive;
        private MaterialLabel materialLabel3;
        private MaterialLabel lblUserID;
        private ErrorProvider errorProvider1;
        private Panel pnlTextBoxes;
    }
}