namespace ParadiseFalls.Login
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            btnClose = new Button();
            pictureBox1 = new PictureBox();
            materialLabel1 = new MaterialLabel();
            materialLabel2 = new MaterialLabel();
            txtPassword = new MaterialTextBox2();
            txtUsername = new MaterialTextBox2();
            chkRememberMe = new MaterialCheckbox();
            btnLogin = new MaterialButton();
            materialLabel3 = new MaterialLabel();
            materialLabel4 = new MaterialLabel();
            label1 = new Label();
            errorProvider1 = new ErrorProvider(components);
            pnlTextBoxes = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            btnClose.Location = new Point(851, 12);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 0;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Left;
            pictureBox1.Image = Properties.Resources.Paradise_Falls_Hotel2;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(428, 520);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(460, 192);
            materialLabel1.MouseState = MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(76, 19);
            materialLabel1.TabIndex = 2;
            materialLabel1.Text = "Username:";
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(461, 267);
            materialLabel2.MouseState = MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(75, 19);
            materialLabel2.TabIndex = 3;
            materialLabel2.Text = "Password:";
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
            txtPassword.Location = new Point(12, 108);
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
            txtPassword.TabIndex = 7;
            txtPassword.TabStop = false;
            txtPassword.TextAlign = HorizontalAlignment.Left;
            txtPassword.TrailingIcon = null;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyPress += txtPassword_KeyPress;
            txtPassword.Validating += _ValidateEmptyTextBox;
            // 
            // txtUsername
            // 
            txtUsername.AnimateReadOnly = false;
            txtUsername.BackgroundImageLayout = ImageLayout.None;
            txtUsername.CharacterCasing = CharacterCasing.Normal;
            txtUsername.Depth = 0;
            txtUsername.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtUsername.HideSelection = true;
            txtUsername.LeadingIcon = Properties.Resources.User_32;
            txtUsername.Location = new Point(12, 34);
            txtUsername.MaxLength = 32767;
            txtUsername.MouseState = MouseState.OUT;
            txtUsername.Name = "txtUsername";
            txtUsername.PasswordChar = '\0';
            txtUsername.PrefixSuffixText = null;
            txtUsername.ReadOnly = false;
            txtUsername.RightToLeft = RightToLeft.No;
            txtUsername.SelectedText = "";
            txtUsername.SelectionLength = 0;
            txtUsername.SelectionStart = 0;
            txtUsername.ShortcutsEnabled = true;
            txtUsername.Size = new Size(278, 48);
            txtUsername.TabIndex = 6;
            txtUsername.TabStop = false;
            txtUsername.TextAlign = HorizontalAlignment.Left;
            txtUsername.TrailingIcon = null;
            txtUsername.UseSystemPasswordChar = false;
            txtUsername.Validating += _ValidateEmptyTextBox;
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Depth = 0;
            chkRememberMe.Location = new Point(546, 316);
            chkRememberMe.Margin = new Padding(0);
            chkRememberMe.MouseLocation = new Point(-1, -1);
            chkRememberMe.MouseState = MouseState.HOVER;
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.ReadOnly = false;
            chkRememberMe.Ripple = true;
            chkRememberMe.Size = new Size(137, 37);
            chkRememberMe.TabIndex = 8;
            chkRememberMe.Text = "Remember Me";
            chkRememberMe.UseVisualStyleBackColor = true;
            chkRememberMe.CheckedChanged += chkRememberMe_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.AutoSize = false;
            btnLogin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLogin.Density = MaterialButton.MaterialButtonDensity.Default;
            btnLogin.Depth = 0;
            btnLogin.HighEmphasis = true;
            btnLogin.Icon = null;
            btnLogin.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogin.Location = new Point(574, 368);
            btnLogin.Margin = new Padding(4, 6, 4, 6);
            btnLogin.MouseState = MouseState.HOVER;
            btnLogin.Name = "btnLogin";
            btnLogin.NoAccentTextColor = Color.Empty;
            btnLogin.Size = new Size(239, 36);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "Login";
            btnLogin.Type = MaterialButton.MaterialButtonType.Contained;
            btnLogin.UseAccentColor = false;
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // materialLabel3
            // 
            materialLabel3.AutoSize = true;
            materialLabel3.Depth = 0;
            materialLabel3.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel3.Location = new Point(434, 492);
            materialLabel3.MouseState = MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(217, 19);
            materialLabel3.TabIndex = 10;
            materialLabel3.Text = "Developed By: Hesham Sallem";
            // 
            // materialLabel4
            // 
            materialLabel4.AutoSize = true;
            materialLabel4.Depth = 0;
            materialLabel4.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel4.Location = new Point(806, 492);
            materialLabel4.MouseState = MouseState.HOVER;
            materialLabel4.Name = "materialLabel4";
            materialLabel4.Size = new Size(84, 19);
            materialLabel4.TabIndex = 11;
            materialLabel4.Text = "Version: 1.0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Roboto Light", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(649, 109);
            label1.Name = "label1";
            label1.Size = new Size(70, 29);
            label1.TabIndex = 12;
            label1.Text = "Login";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // pnlTextBoxes
            // 
            pnlTextBoxes.Controls.Add(txtUsername);
            pnlTextBoxes.Controls.Add(txtPassword);
            pnlTextBoxes.Location = new Point(543, 144);
            pnlTextBoxes.Name = "pnlTextBoxes";
            pnlTextBoxes.Size = new Size(313, 178);
            pnlTextBoxes.TabIndex = 13;
            // 
            // frmLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            CancelButton = btnClose;
            ClientSize = new Size(902, 520);
            Controls.Add(pnlTextBoxes);
            Controls.Add(label1);
            Controls.Add(materialLabel4);
            Controls.Add(materialLabel3);
            Controls.Add(btnLogin);
            Controls.Add(chkRememberMe);
            Controls.Add(materialLabel2);
            Controls.Add(materialLabel1);
            Controls.Add(pictureBox1);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += frmLogin_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            pnlTextBoxes.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private PictureBox pictureBox1;
        private MaterialLabel materialLabel1;
        private MaterialLabel materialLabel2;
        private MaterialTextBox2 txtPassword;
        private MaterialTextBox2 txtUsername;
        private MaterialCheckbox chkRememberMe;
        private MaterialButton btnLogin;
        private MaterialLabel materialLabel3;
        private MaterialLabel materialLabel4;
        private Label label1;
        private ErrorProvider errorProvider1;
        private Panel pnlTextBoxes;
    }
}