namespace ParadiseFalls.Users.Controls
{
    partial class ctrlUserInfo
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            materialLabel1 = new MaterialLabel();
            gbUserInfo = new GroupBox();
            lnklblChangePassword = new LinkLabel();
            lnklblDeactivateUser = new LinkLabel();
            lnklblDeleteUser = new LinkLabel();
            lblStatus = new MaterialLabel();
            lblAddress = new MaterialLabel();
            lblUserName = new MaterialLabel();
            lblCountry = new MaterialLabel();
            lblName = new MaterialLabel();
            lblEmail = new MaterialLabel();
            lblUserID = new MaterialLabel();
            lnklblUpdateUser = new LinkLabel();
            materialLabel7 = new MaterialLabel();
            materialLabel6 = new MaterialLabel();
            materialLabel5 = new MaterialLabel();
            materialLabel4 = new MaterialLabel();
            materialLabel3 = new MaterialLabel();
            materialLabel2 = new MaterialLabel();
            gbUserInfo.SuspendLayout();
            SuspendLayout();
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(12, 104);
            materialLabel1.MouseState = MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(47, 19);
            materialLabel1.TabIndex = 4;
            materialLabel1.Text = "Name:";
            // 
            // gbUserInfo
            // 
            gbUserInfo.Controls.Add(lnklblChangePassword);
            gbUserInfo.Controls.Add(lnklblDeactivateUser);
            gbUserInfo.Controls.Add(lnklblDeleteUser);
            gbUserInfo.Controls.Add(lblStatus);
            gbUserInfo.Controls.Add(lblAddress);
            gbUserInfo.Controls.Add(lblUserName);
            gbUserInfo.Controls.Add(lblCountry);
            gbUserInfo.Controls.Add(lblName);
            gbUserInfo.Controls.Add(lblEmail);
            gbUserInfo.Controls.Add(lblUserID);
            gbUserInfo.Controls.Add(lnklblUpdateUser);
            gbUserInfo.Controls.Add(materialLabel7);
            gbUserInfo.Controls.Add(materialLabel6);
            gbUserInfo.Controls.Add(materialLabel5);
            gbUserInfo.Controls.Add(materialLabel4);
            gbUserInfo.Controls.Add(materialLabel3);
            gbUserInfo.Controls.Add(materialLabel2);
            gbUserInfo.Controls.Add(materialLabel1);
            gbUserInfo.Dock = DockStyle.Fill;
            gbUserInfo.Font = new Font("Roboto", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbUserInfo.ForeColor = Color.RoyalBlue;
            gbUserInfo.Location = new Point(0, 0);
            gbUserInfo.Name = "gbUserInfo";
            gbUserInfo.Size = new Size(649, 297);
            gbUserInfo.TabIndex = 5;
            gbUserInfo.TabStop = false;
            gbUserInfo.Text = "User Information";
            // 
            // lnklblChangePassword
            // 
            lnklblChangePassword.AutoSize = true;
            lnklblChangePassword.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnklblChangePassword.Location = new Point(508, 119);
            lnklblChangePassword.Name = "lnklblChangePassword";
            lnklblChangePassword.Size = new Size(137, 19);
            lnklblChangePassword.TabIndex = 42;
            lnklblChangePassword.TabStop = true;
            lnklblChangePassword.Text = "Change Password";
            lnklblChangePassword.LinkClicked += lnklblChangePassword_LinkClicked;
            // 
            // lnklblDeactivateUser
            // 
            lnklblDeactivateUser.AutoSize = true;
            lnklblDeactivateUser.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnklblDeactivateUser.Location = new Point(508, 88);
            lnklblDeactivateUser.Name = "lnklblDeactivateUser";
            lnklblDeactivateUser.Size = new Size(119, 19);
            lnklblDeactivateUser.TabIndex = 41;
            lnklblDeactivateUser.TabStop = true;
            lnklblDeactivateUser.Text = "Deactivate User";
            lnklblDeactivateUser.LinkClicked += lnklblDeactivateUser_LinkClicked;
            // 
            // lnklblDeleteUser
            // 
            lnklblDeleteUser.AutoSize = true;
            lnklblDeleteUser.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnklblDeleteUser.Location = new Point(508, 57);
            lnklblDeleteUser.Name = "lnklblDeleteUser";
            lnklblDeleteUser.Size = new Size(88, 19);
            lnklblDeleteUser.TabIndex = 40;
            lnklblDeleteUser.TabStop = true;
            lnklblDeleteUser.Text = "Delete User";
            lnklblDeleteUser.LinkClicked += lnklblDeleteUser_LinkClicked;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Depth = 0;
            lblStatus.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblStatus.Location = new Point(345, 104);
            lblStatus.MouseState = MouseState.HOVER;
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(5, 19);
            lblStatus.TabIndex = 39;
            lblStatus.Text = "-";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Depth = 0;
            lblAddress.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAddress.Location = new Point(80, 245);
            lblAddress.MouseState = MouseState.HOVER;
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(5, 19);
            lblAddress.TabIndex = 38;
            lblAddress.Text = "-";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Depth = 0;
            lblUserName.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblUserName.Location = new Point(370, 57);
            lblUserName.MouseState = MouseState.HOVER;
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(5, 19);
            lblUserName.TabIndex = 37;
            lblUserName.Text = "-";
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Depth = 0;
            lblCountry.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblCountry.Location = new Point(78, 198);
            lblCountry.MouseState = MouseState.HOVER;
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(5, 19);
            lblCountry.TabIndex = 36;
            lblCountry.Text = "-";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Depth = 0;
            lblName.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblName.Location = new Point(69, 104);
            lblName.MouseState = MouseState.HOVER;
            lblName.Name = "lblName";
            lblName.Size = new Size(5, 19);
            lblName.TabIndex = 35;
            lblName.Text = "-";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Depth = 0;
            lblEmail.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblEmail.Location = new Point(69, 151);
            lblEmail.MouseState = MouseState.HOVER;
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(5, 19);
            lblEmail.TabIndex = 34;
            lblEmail.Text = "-";
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Depth = 0;
            lblUserID.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblUserID.Location = new Point(69, 57);
            lblUserID.MouseState = MouseState.HOVER;
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(5, 19);
            lblUserID.TabIndex = 33;
            lblUserID.Text = "-";
            // 
            // lnklblUpdateUser
            // 
            lnklblUpdateUser.AutoSize = true;
            lnklblUpdateUser.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnklblUpdateUser.Location = new Point(508, 26);
            lnklblUpdateUser.Name = "lnklblUpdateUser";
            lnklblUpdateUser.Size = new Size(94, 19);
            lnklblUpdateUser.TabIndex = 11;
            lnklblUpdateUser.TabStop = true;
            lnklblUpdateUser.Text = "Update User";
            lnklblUpdateUser.LinkClicked += lnklblUpdateUser_LinkClicked;
            // 
            // materialLabel7
            // 
            materialLabel7.AutoSize = true;
            materialLabel7.Depth = 0;
            materialLabel7.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel7.Location = new Point(288, 57);
            materialLabel7.MouseState = MouseState.HOVER;
            materialLabel7.Name = "materialLabel7";
            materialLabel7.Size = new Size(76, 19);
            materialLabel7.TabIndex = 10;
            materialLabel7.Text = "Username:";
            // 
            // materialLabel6
            // 
            materialLabel6.AutoSize = true;
            materialLabel6.Depth = 0;
            materialLabel6.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel6.Location = new Point(288, 104);
            materialLabel6.MouseState = MouseState.HOVER;
            materialLabel6.Name = "materialLabel6";
            materialLabel6.Size = new Size(51, 19);
            materialLabel6.TabIndex = 9;
            materialLabel6.Text = "Status:";
            // 
            // materialLabel5
            // 
            materialLabel5.AutoSize = true;
            materialLabel5.Depth = 0;
            materialLabel5.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel5.Location = new Point(12, 198);
            materialLabel5.MouseState = MouseState.HOVER;
            materialLabel5.Name = "materialLabel5";
            materialLabel5.Size = new Size(60, 19);
            materialLabel5.TabIndex = 8;
            materialLabel5.Text = "Country:";
            // 
            // materialLabel4
            // 
            materialLabel4.AutoSize = true;
            materialLabel4.Depth = 0;
            materialLabel4.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel4.Location = new Point(12, 245);
            materialLabel4.MouseState = MouseState.HOVER;
            materialLabel4.Name = "materialLabel4";
            materialLabel4.Size = new Size(62, 19);
            materialLabel4.TabIndex = 7;
            materialLabel4.Text = "Address:";
            // 
            // materialLabel3
            // 
            materialLabel3.AutoSize = true;
            materialLabel3.Depth = 0;
            materialLabel3.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel3.Location = new Point(12, 151);
            materialLabel3.MouseState = MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(45, 19);
            materialLabel3.TabIndex = 6;
            materialLabel3.Text = "Email:";
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(12, 57);
            materialLabel2.MouseState = MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(51, 19);
            materialLabel2.TabIndex = 5;
            materialLabel2.Text = "UserID:";
            // 
            // ctrlUserInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gbUserInfo);
            Name = "ctrlUserInfo";
            Size = new Size(649, 297);
            gbUserInfo.ResumeLayout(false);
            gbUserInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private MaterialLabel materialLabel1;
        private GroupBox gbUserInfo;
        private MaterialLabel materialLabel7;
        private MaterialLabel materialLabel6;
        private MaterialLabel materialLabel5;
        private MaterialLabel materialLabel4;
        private MaterialLabel materialLabel3;
        private MaterialLabel materialLabel2;
        private LinkLabel lnklblUpdateUser;
        private MaterialLabel lblUserID;
        private MaterialLabel lblStatus;
        private MaterialLabel lblAddress;
        private MaterialLabel lblUserName;
        private MaterialLabel lblCountry;
        private MaterialLabel lblName;
        private MaterialLabel lblEmail;
        private LinkLabel lnklblDeleteUser;
        private LinkLabel lnklblDeactivateUser;
        private LinkLabel lnklblChangePassword;
    }
}
