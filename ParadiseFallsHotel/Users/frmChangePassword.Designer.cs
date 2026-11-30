namespace ParadiseFalls.Users
{
    partial class frmChangePassword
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
            btnClose = new Button();
            txtNewPassword = new MaterialTextBox2();
            materialLabel2 = new MaterialLabel();
            materialLabel1 = new MaterialLabel();
            txtConfirmNewPassword = new MaterialTextBox2();
            btnSave = new MaterialButton();
            materialLabel3 = new MaterialLabel();
            txtCurrentPassword = new MaterialTextBox2();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close;
            btnClose.Location = new Point(480, 1);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 6;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // txtNewPassword
            // 
            txtNewPassword.AnimateReadOnly = false;
            txtNewPassword.BackgroundImageLayout = ImageLayout.None;
            txtNewPassword.CharacterCasing = CharacterCasing.Normal;
            txtNewPassword.Depth = 0;
            txtNewPassword.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNewPassword.HideSelection = true;
            txtNewPassword.LeadingIcon = Properties.Resources.password2;
            txtNewPassword.Location = new Point(197, 104);
            txtNewPassword.MaxLength = 32767;
            txtNewPassword.MouseState = MouseState.OUT;
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '●';
            txtNewPassword.PrefixSuffixText = null;
            txtNewPassword.ReadOnly = false;
            txtNewPassword.RightToLeft = RightToLeft.No;
            txtNewPassword.SelectedText = "";
            txtNewPassword.SelectionLength = 0;
            txtNewPassword.SelectionStart = 0;
            txtNewPassword.ShortcutsEnabled = true;
            txtNewPassword.Size = new Size(268, 48);
            txtNewPassword.TabIndex = 8;
            txtNewPassword.TabStop = false;
            txtNewPassword.TextAlign = HorizontalAlignment.Left;
            txtNewPassword.TrailingIcon = null;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(12, 118);
            materialLabel2.MouseState = MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(110, 19);
            materialLabel2.TabIndex = 9;
            materialLabel2.Text = "New Password:";
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(12, 183);
            materialLabel1.MouseState = MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(171, 19);
            materialLabel1.TabIndex = 10;
            materialLabel1.Text = "Confirm New Password:";
            // 
            // txtConfirmNewPassword
            // 
            txtConfirmNewPassword.AnimateReadOnly = false;
            txtConfirmNewPassword.BackgroundImageLayout = ImageLayout.None;
            txtConfirmNewPassword.CharacterCasing = CharacterCasing.Normal;
            txtConfirmNewPassword.Depth = 0;
            txtConfirmNewPassword.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtConfirmNewPassword.HideSelection = true;
            txtConfirmNewPassword.LeadingIcon = Properties.Resources.password2;
            txtConfirmNewPassword.Location = new Point(197, 169);
            txtConfirmNewPassword.MaxLength = 32767;
            txtConfirmNewPassword.MouseState = MouseState.OUT;
            txtConfirmNewPassword.Name = "txtConfirmNewPassword";
            txtConfirmNewPassword.PasswordChar = '●';
            txtConfirmNewPassword.PrefixSuffixText = null;
            txtConfirmNewPassword.ReadOnly = false;
            txtConfirmNewPassword.RightToLeft = RightToLeft.No;
            txtConfirmNewPassword.SelectedText = "";
            txtConfirmNewPassword.SelectionLength = 0;
            txtConfirmNewPassword.SelectionStart = 0;
            txtConfirmNewPassword.ShortcutsEnabled = true;
            txtConfirmNewPassword.Size = new Size(268, 48);
            txtConfirmNewPassword.TabIndex = 11;
            txtConfirmNewPassword.TabStop = false;
            txtConfirmNewPassword.TextAlign = HorizontalAlignment.Left;
            txtConfirmNewPassword.TrailingIcon = null;
            txtConfirmNewPassword.UseSystemPasswordChar = true;
            // 
            // btnSave
            // 
            btnSave.AutoSize = false;
            btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSave.Density = MaterialButton.MaterialButtonDensity.Default;
            btnSave.Depth = 0;
            btnSave.HighEmphasis = true;
            btnSave.Icon = Properties.Resources.save32;
            btnSave.Location = new Point(175, 231);
            btnSave.Margin = new Padding(4, 6, 4, 6);
            btnSave.MouseState = MouseState.HOVER;
            btnSave.Name = "btnSave";
            btnSave.NoAccentTextColor = Color.Empty;
            btnSave.Size = new Size(153, 36);
            btnSave.TabIndex = 27;
            btnSave.Text = "Save";
            btnSave.Type = MaterialButton.MaterialButtonType.Contained;
            btnSave.UseAccentColor = false;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // materialLabel3
            // 
            materialLabel3.AutoSize = true;
            materialLabel3.Depth = 0;
            materialLabel3.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel3.Location = new Point(12, 50);
            materialLabel3.MouseState = MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(130, 19);
            materialLabel3.TabIndex = 28;
            materialLabel3.Text = "Current Password:";
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.AnimateReadOnly = false;
            txtCurrentPassword.BackgroundImageLayout = ImageLayout.None;
            txtCurrentPassword.CharacterCasing = CharacterCasing.Normal;
            txtCurrentPassword.Depth = 0;
            txtCurrentPassword.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCurrentPassword.HideSelection = true;
            txtCurrentPassword.LeadingIcon = Properties.Resources.password2;
            txtCurrentPassword.Location = new Point(197, 35);
            txtCurrentPassword.MaxLength = 32767;
            txtCurrentPassword.MouseState = MouseState.OUT;
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.PasswordChar = '●';
            txtCurrentPassword.PrefixSuffixText = null;
            txtCurrentPassword.ReadOnly = false;
            txtCurrentPassword.RightToLeft = RightToLeft.No;
            txtCurrentPassword.SelectedText = "";
            txtCurrentPassword.SelectionLength = 0;
            txtCurrentPassword.SelectionStart = 0;
            txtCurrentPassword.ShortcutsEnabled = true;
            txtCurrentPassword.Size = new Size(268, 48);
            txtCurrentPassword.TabIndex = 29;
            txtCurrentPassword.TabStop = false;
            txtCurrentPassword.TextAlign = HorizontalAlignment.Left;
            txtCurrentPassword.TrailingIcon = null;
            txtCurrentPassword.UseSystemPasswordChar = true;
            // 
            // frmChangePassword
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(521, 277);
            Controls.Add(txtCurrentPassword);
            Controls.Add(materialLabel3);
            Controls.Add(btnSave);
            Controls.Add(txtConfirmNewPassword);
            Controls.Add(materialLabel1);
            Controls.Add(materialLabel2);
            Controls.Add(txtNewPassword);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmChangePassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmChangePassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private MaterialTextBox2 txtNewPassword;
        private MaterialLabel materialLabel2;
        private MaterialLabel materialLabel1;
        private MaterialTextBox2 txtConfirmNewPassword;
        private MaterialButton btnSave;
        private MaterialLabel materialLabel3;
        private MaterialTextBox2 txtCurrentPassword;
    }
}