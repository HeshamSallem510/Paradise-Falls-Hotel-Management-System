namespace ParadiseFalls.Guest
{
    partial class frmAddUpdateGuest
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
            ctrlAddUpdatePerson1 = new ParadiseFalls.Person.ctrlAddUpdatePerson();
            lblAddUpdateGuest = new Label();
            btnClose = new Button();
            btnSave = new MaterialButton();
            materialLabel3 = new MaterialLabel();
            lblLoyaltyNumber = new MaterialLabel();
            SuspendLayout();
            // 
            // ctrlAddUpdatePerson1
            // 
            ctrlAddUpdatePerson1.Location = new Point(10, 65);
            ctrlAddUpdatePerson1.Name = "ctrlAddUpdatePerson1";
            ctrlAddUpdatePerson1.Size = new Size(1085, 599);
            ctrlAddUpdatePerson1.TabIndex = 0;
            // 
            // lblAddUpdateGuest
            // 
            lblAddUpdateGuest.AutoSize = true;
            lblAddUpdateGuest.Font = new Font("Roboto Light", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddUpdateGuest.Location = new Point(431, 9);
            lblAddUpdateGuest.Name = "lblAddUpdateGuest";
            lblAddUpdateGuest.Size = new Size(212, 35);
            lblAddUpdateGuest.TabIndex = 15;
            lblAddUpdateGuest.Text = "Add New Guest";
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close;
            btnClose.Location = new Point(1067, 1);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 16;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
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
            materialLabel3.Location = new Point(483, 529);
            materialLabel3.MouseState = MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(117, 19);
            materialLabel3.TabIndex = 32;
            materialLabel3.Text = "Loyalty Number:";
            // 
            // lblLoyaltyNumber
            // 
            lblLoyaltyNumber.AutoSize = true;
            lblLoyaltyNumber.Depth = 0;
            lblLoyaltyNumber.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblLoyaltyNumber.Location = new Point(635, 529);
            lblLoyaltyNumber.MouseState = MouseState.HOVER;
            lblLoyaltyNumber.Name = "lblLoyaltyNumber";
            lblLoyaltyNumber.Size = new Size(8, 19);
            lblLoyaltyNumber.TabIndex = 33;
            lblLoyaltyNumber.Text = "_";
            // 
            // frmAddUpdateGuest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(1107, 738);
            Controls.Add(lblLoyaltyNumber);
            Controls.Add(materialLabel3);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(lblAddUpdateGuest);
            Controls.Add(ctrlAddUpdatePerson1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmAddUpdateGuest";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add/UpdateGuest";
            Load += frmAddUpdateGuest_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Person.ctrlAddUpdatePerson ctrlAddUpdatePerson1;
        private Label lblAddUpdateGuest;
        private Button btnClose;
        private MaterialButton btnSave;
        private MaterialLabel materialLabel3;
        private MaterialLabel lblLoyaltyNumber;
    }
}