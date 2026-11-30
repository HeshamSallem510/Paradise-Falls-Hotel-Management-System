namespace ParadiseFalls.Person
{
    partial class frmAddUpdatePhoneNumber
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
            txtPhoneNumber = new MaterialTextBox2();
            cbCountryCode = new MaterialComboBox();
            btnSave = new MaterialButton();
            chkIsPreferred = new MaterialCheckbox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close;
            btnClose.Location = new Point(550, -2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 6;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.AnimateReadOnly = false;
            txtPhoneNumber.BackgroundImageLayout = ImageLayout.None;
            txtPhoneNumber.CharacterCasing = CharacterCasing.Normal;
            txtPhoneNumber.Depth = 0;
            txtPhoneNumber.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPhoneNumber.HideSelection = true;
            txtPhoneNumber.LeadingIcon = Properties.Resources.phone32;
            txtPhoneNumber.Location = new Point(139, 49);
            txtPhoneNumber.MaxLength = 30;
            txtPhoneNumber.MouseState = MouseState.OUT;
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.PasswordChar = '\0';
            txtPhoneNumber.PrefixSuffixText = null;
            txtPhoneNumber.ReadOnly = false;
            txtPhoneNumber.RightToLeft = RightToLeft.No;
            txtPhoneNumber.SelectedText = "";
            txtPhoneNumber.SelectionLength = 0;
            txtPhoneNumber.SelectionStart = 0;
            txtPhoneNumber.ShortcutsEnabled = true;
            txtPhoneNumber.Size = new Size(309, 48);
            txtPhoneNumber.TabIndex = 8;
            txtPhoneNumber.TabStop = false;
            txtPhoneNumber.TextAlign = HorizontalAlignment.Left;
            txtPhoneNumber.TrailingIcon = null;
            txtPhoneNumber.UseSystemPasswordChar = false;
            txtPhoneNumber.KeyPress += txtPhoneNumber_KeyPress;
            // 
            // cbCountryCode
            // 
            cbCountryCode.AutoResize = false;
            cbCountryCode.BackColor = Color.FromArgb(255, 255, 255);
            cbCountryCode.Depth = 0;
            cbCountryCode.DrawMode = DrawMode.OwnerDrawVariable;
            cbCountryCode.DropDownHeight = 174;
            cbCountryCode.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCountryCode.DropDownWidth = 121;
            cbCountryCode.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbCountryCode.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbCountryCode.FormattingEnabled = true;
            cbCountryCode.IntegralHeight = false;
            cbCountryCode.ItemHeight = 43;
            cbCountryCode.Location = new Point(12, 49);
            cbCountryCode.MaxDropDownItems = 4;
            cbCountryCode.MouseState = MouseState.OUT;
            cbCountryCode.Name = "cbCountryCode";
            cbCountryCode.Size = new Size(121, 49);
            cbCountryCode.StartIndex = 0;
            cbCountryCode.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.AutoSize = false;
            btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSave.Density = MaterialButton.MaterialButtonDensity.Default;
            btnSave.Depth = 0;
            btnSave.HighEmphasis = true;
            btnSave.Icon = Properties.Resources.save32;
            btnSave.Location = new Point(205, 118);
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
            // chkIsPreferred
            // 
            chkIsPreferred.AutoSize = true;
            chkIsPreferred.Depth = 0;
            chkIsPreferred.Location = new Point(479, 56);
            chkIsPreferred.Margin = new Padding(0);
            chkIsPreferred.MouseLocation = new Point(-1, -1);
            chkIsPreferred.MouseState = MouseState.HOVER;
            chkIsPreferred.Name = "chkIsPreferred";
            chkIsPreferred.ReadOnly = false;
            chkIsPreferred.Ripple = true;
            chkIsPreferred.Size = new Size(99, 37);
            chkIsPreferred.TabIndex = 31;
            chkIsPreferred.Text = "Preferred";
            chkIsPreferred.UseVisualStyleBackColor = true;
            chkIsPreferred.CheckedChanged += chkIsPreferred_CheckedChanged;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmAddUpdatePhoneNumber
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(588, 169);
            Controls.Add(chkIsPreferred);
            Controls.Add(btnSave);
            Controls.Add(cbCountryCode);
            Controls.Add(txtPhoneNumber);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmAddUpdatePhoneNumber";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmAddUpdatePhoneNumber";
            Load += frmAddUpdatePhoneNumber_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private MaterialTextBox2 txtPhoneNumber;
        private MaterialComboBox cbCountryCode;
        private MaterialButton btnSave;
        private MaterialCheckbox chkIsPreferred;
        private ErrorProvider errorProvider1;
    }
}