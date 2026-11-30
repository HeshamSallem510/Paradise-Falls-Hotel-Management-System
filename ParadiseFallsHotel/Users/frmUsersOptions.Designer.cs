namespace ParadiseFalls.Users
{
    partial class frmUsersOptions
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
            btnAddNewUser = new MaterialButton();
            btnFindUser = new MaterialButton();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close;
            btnClose.Location = new Point(573, 2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 4;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnAddNewUser
            // 
            btnAddNewUser.AutoSize = false;
            btnAddNewUser.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAddNewUser.Density = MaterialButton.MaterialButtonDensity.Default;
            btnAddNewUser.Depth = 0;
            btnAddNewUser.HighEmphasis = true;
            btnAddNewUser.Icon = Properties.Resources.adduser32;
            btnAddNewUser.Location = new Point(41, 55);
            btnAddNewUser.Margin = new Padding(4, 6, 4, 6);
            btnAddNewUser.MouseState = MouseState.HOVER;
            btnAddNewUser.Name = "btnAddNewUser";
            btnAddNewUser.NoAccentTextColor = Color.Empty;
            btnAddNewUser.Size = new Size(239, 36);
            btnAddNewUser.TabIndex = 1;
            btnAddNewUser.Text = "Add New User";
            btnAddNewUser.Type = MaterialButton.MaterialButtonType.Contained;
            btnAddNewUser.UseAccentColor = false;
            btnAddNewUser.UseVisualStyleBackColor = true;
            btnAddNewUser.Click += btnAddNewUser_Click;
            // 
            // btnFindUser
            // 
            btnFindUser.AutoSize = false;
            btnFindUser.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnFindUser.Density = MaterialButton.MaterialButtonDensity.Default;
            btnFindUser.Depth = 0;
            btnFindUser.HighEmphasis = true;
            btnFindUser.Icon = Properties.Resources.finduser32;
            btnFindUser.Location = new Point(320, 55);
            btnFindUser.Margin = new Padding(4, 6, 4, 6);
            btnFindUser.MouseState = MouseState.HOVER;
            btnFindUser.Name = "btnFindUser";
            btnFindUser.NoAccentTextColor = Color.Empty;
            btnFindUser.Size = new Size(239, 36);
            btnFindUser.TabIndex = 5;
            btnFindUser.Text = "Find a User";
            btnFindUser.Type = MaterialButton.MaterialButtonType.Contained;
            btnFindUser.UseAccentColor = false;
            btnFindUser.UseVisualStyleBackColor = true;
            btnFindUser.Click += btnFindUser_Click;
            // 
            // frmUsersOptions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(613, 133);
            Controls.Add(btnFindUser);
            Controls.Add(btnAddNewUser);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmUsersOptions";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Users Options";
            ResumeLayout(false);
        }

        #endregion

        private Button btnClose;
        private MaterialButton btnAddNewUser;
        private MaterialButton btnFindUser;
    }
}