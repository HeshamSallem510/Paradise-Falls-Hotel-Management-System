namespace ParadiseFalls.Reservations
{
    partial class frmFindExistingReservation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFindExistingReservation));
            lblAddUpdateUser = new Label();
            txtReservationNumber = new MaterialTextBox2();
            materialLabel20 = new MaterialLabel();
            btnSearch = new MaterialButton();
            btnClose = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblAddUpdateUser
            // 
            lblAddUpdateUser.AutoSize = true;
            lblAddUpdateUser.Font = new Font("Roboto Light", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddUpdateUser.Location = new Point(131, 9);
            lblAddUpdateUser.Name = "lblAddUpdateUser";
            lblAddUpdateUser.Size = new Size(336, 35);
            lblAddUpdateUser.TabIndex = 16;
            lblAddUpdateUser.Text = "Find Existing Reservation";
            // 
            // txtReservationNumber
            // 
            txtReservationNumber.AnimateReadOnly = false;
            txtReservationNumber.BackgroundImageLayout = ImageLayout.None;
            txtReservationNumber.CharacterCasing = CharacterCasing.Normal;
            txtReservationNumber.Depth = 0;
            txtReservationNumber.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtReservationNumber.HideSelection = true;
            txtReservationNumber.LeadingIcon = (Image)resources.GetObject("txtReservationNumber.LeadingIcon");
            txtReservationNumber.Location = new Point(230, 84);
            txtReservationNumber.MaxLength = 32767;
            txtReservationNumber.MouseState = MouseState.OUT;
            txtReservationNumber.Name = "txtReservationNumber";
            txtReservationNumber.PasswordChar = '\0';
            txtReservationNumber.PrefixSuffixText = null;
            txtReservationNumber.ReadOnly = false;
            txtReservationNumber.RightToLeft = RightToLeft.No;
            txtReservationNumber.SelectedText = "";
            txtReservationNumber.SelectionLength = 0;
            txtReservationNumber.SelectionStart = 0;
            txtReservationNumber.ShortcutsEnabled = true;
            txtReservationNumber.Size = new Size(278, 48);
            txtReservationNumber.TabIndex = 55;
            txtReservationNumber.TabStop = false;
            txtReservationNumber.TextAlign = HorizontalAlignment.Left;
            txtReservationNumber.TrailingIcon = null;
            txtReservationNumber.UseSystemPasswordChar = false;
            txtReservationNumber.KeyPress += txtReservationNumber_KeyPress;
            // 
            // materialLabel20
            // 
            materialLabel20.AutoSize = true;
            materialLabel20.Depth = 0;
            materialLabel20.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel20.Location = new Point(76, 97);
            materialLabel20.MouseState = MouseState.HOVER;
            materialLabel20.Name = "materialLabel20";
            materialLabel20.Size = new Size(148, 19);
            materialLabel20.TabIndex = 56;
            materialLabel20.Text = "Reservation Number:";
            // 
            // btnSearch
            // 
            btnSearch.AutoSize = false;
            btnSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSearch.Density = MaterialButton.MaterialButtonDensity.Default;
            btnSearch.Depth = 0;
            btnSearch.HighEmphasis = true;
            btnSearch.Icon = Properties.Resources.search321;
            btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearch.Location = new Point(175, 170);
            btnSearch.Margin = new Padding(4, 6, 4, 6);
            btnSearch.MouseState = MouseState.HOVER;
            btnSearch.Name = "btnSearch";
            btnSearch.NoAccentTextColor = Color.Empty;
            btnSearch.Size = new Size(239, 36);
            btnSearch.TabIndex = 57;
            btnSearch.Text = "Search";
            btnSearch.Type = MaterialButton.MaterialButtonType.Contained;
            btnSearch.UseAccentColor = false;
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close;
            btnClose.Location = new Point(555, 2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 58;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmFindExistingReservation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(596, 221);
            Controls.Add(btnClose);
            Controls.Add(btnSearch);
            Controls.Add(materialLabel20);
            Controls.Add(txtReservationNumber);
            Controls.Add(lblAddUpdateUser);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmFindExistingReservation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Find Existing Reservation";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAddUpdateUser;
        private MaterialTextBox2 txtReservationNumber;
        private MaterialLabel materialLabel20;
        private MaterialButton btnSearch;
        private Button btnClose;
        private ErrorProvider errorProvider1;
    }
}