namespace ParadiseFallsHotel
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            gbOptions = new GroupBox();
            btnEnrollinParadiseRewards = new MaterialButton();
            btnShowAllOccupiedRooms = new MaterialButton();
            btnShowAllPastReservations = new MaterialButton();
            btnShowAllCurrentFutureReservations = new MaterialButton();
            btnCheckOut = new MaterialButton();
            btnCheckIn = new MaterialButton();
            btnShowAllAvailableRooms = new MaterialButton();
            btnUpdateParadiseRewards = new MaterialButton();
            btnManageParadiseRewards = new MaterialButton();
            btnFindExistingReservation = new MaterialButton();
            btnMakeNewReservation = new MaterialButton();
            txtSearchLoyaltyNumberEmail = new MaterialTextBox2();
            panel1 = new Panel();
            btnOtherUsers = new Button();
            btnCurrentUser = new Button();
            btnSignOut = new Button();
            btnSearch = new MaterialButton();
            ctrlGuestInfo1 = new ParadiseFalls.Guest.Controls.ctrlGuestInfo();
            errorProvider1 = new ErrorProvider(components);
            gbOptions.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // gbOptions
            // 
            gbOptions.Controls.Add(btnEnrollinParadiseRewards);
            gbOptions.Controls.Add(btnShowAllOccupiedRooms);
            gbOptions.Controls.Add(btnShowAllPastReservations);
            gbOptions.Controls.Add(btnShowAllCurrentFutureReservations);
            gbOptions.Controls.Add(btnCheckOut);
            gbOptions.Controls.Add(btnCheckIn);
            gbOptions.Controls.Add(btnShowAllAvailableRooms);
            gbOptions.Controls.Add(btnUpdateParadiseRewards);
            gbOptions.Controls.Add(btnManageParadiseRewards);
            gbOptions.Controls.Add(btnFindExistingReservation);
            gbOptions.Controls.Add(btnMakeNewReservation);
            gbOptions.Font = new Font("Roboto", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbOptions.ForeColor = Color.RoyalBlue;
            gbOptions.Location = new Point(52, 119);
            gbOptions.Name = "gbOptions";
            gbOptions.Size = new Size(792, 891);
            gbOptions.TabIndex = 1;
            gbOptions.TabStop = false;
            gbOptions.Text = "Welcome";
            // 
            // btnEnrollinParadiseRewards
            // 
            btnEnrollinParadiseRewards.AutoSize = false;
            btnEnrollinParadiseRewards.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEnrollinParadiseRewards.Density = MaterialButton.MaterialButtonDensity.Default;
            btnEnrollinParadiseRewards.Depth = 0;
            btnEnrollinParadiseRewards.HighEmphasis = true;
            btnEnrollinParadiseRewards.Icon = ParadiseFalls.Properties.Resources.star32;
            btnEnrollinParadiseRewards.Location = new Point(199, 798);
            btnEnrollinParadiseRewards.Margin = new Padding(4, 6, 4, 6);
            btnEnrollinParadiseRewards.MouseState = MouseState.HOVER;
            btnEnrollinParadiseRewards.Name = "btnEnrollinParadiseRewards";
            btnEnrollinParadiseRewards.NoAccentTextColor = Color.Empty;
            btnEnrollinParadiseRewards.Size = new Size(367, 36);
            btnEnrollinParadiseRewards.TabIndex = 10;
            btnEnrollinParadiseRewards.Text = "Enroll In Paradise Rewards";
            btnEnrollinParadiseRewards.Type = MaterialButton.MaterialButtonType.Contained;
            btnEnrollinParadiseRewards.UseAccentColor = false;
            btnEnrollinParadiseRewards.UseVisualStyleBackColor = true;
            btnEnrollinParadiseRewards.Click += btnEnrollinParadiseRewards_Click;
            // 
            // btnShowAllOccupiedRooms
            // 
            btnShowAllOccupiedRooms.AutoSize = false;
            btnShowAllOccupiedRooms.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnShowAllOccupiedRooms.Density = MaterialButton.MaterialButtonDensity.Default;
            btnShowAllOccupiedRooms.Depth = 0;
            btnShowAllOccupiedRooms.HighEmphasis = true;
            btnShowAllOccupiedRooms.Icon = ParadiseFalls.Properties.Resources.occupiedroom32;
            btnShowAllOccupiedRooms.Location = new Point(407, 407);
            btnShowAllOccupiedRooms.Margin = new Padding(4, 6, 4, 6);
            btnShowAllOccupiedRooms.MouseState = MouseState.HOVER;
            btnShowAllOccupiedRooms.Name = "btnShowAllOccupiedRooms";
            btnShowAllOccupiedRooms.NoAccentTextColor = Color.Empty;
            btnShowAllOccupiedRooms.Size = new Size(367, 36);
            btnShowAllOccupiedRooms.TabIndex = 7;
            btnShowAllOccupiedRooms.Text = "Show All Occupied Rooms";
            btnShowAllOccupiedRooms.Type = MaterialButton.MaterialButtonType.Contained;
            btnShowAllOccupiedRooms.UseAccentColor = false;
            btnShowAllOccupiedRooms.UseVisualStyleBackColor = true;
            // 
            // btnShowAllPastReservations
            // 
            btnShowAllPastReservations.AutoSize = false;
            btnShowAllPastReservations.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnShowAllPastReservations.Density = MaterialButton.MaterialButtonDensity.Default;
            btnShowAllPastReservations.Depth = 0;
            btnShowAllPastReservations.HighEmphasis = true;
            btnShowAllPastReservations.Icon = ParadiseFalls.Properties.Resources.pastcalendar32;
            btnShowAllPastReservations.Location = new Point(407, 191);
            btnShowAllPastReservations.Margin = new Padding(4, 6, 4, 6);
            btnShowAllPastReservations.MouseState = MouseState.HOVER;
            btnShowAllPastReservations.Name = "btnShowAllPastReservations";
            btnShowAllPastReservations.NoAccentTextColor = Color.Empty;
            btnShowAllPastReservations.Size = new Size(367, 36);
            btnShowAllPastReservations.TabIndex = 3;
            btnShowAllPastReservations.Text = "Show all past reservations";
            btnShowAllPastReservations.Type = MaterialButton.MaterialButtonType.Contained;
            btnShowAllPastReservations.UseAccentColor = false;
            btnShowAllPastReservations.UseVisualStyleBackColor = true;
            // 
            // btnShowAllCurrentFutureReservations
            // 
            btnShowAllCurrentFutureReservations.AutoSize = false;
            btnShowAllCurrentFutureReservations.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnShowAllCurrentFutureReservations.Density = MaterialButton.MaterialButtonDensity.Default;
            btnShowAllCurrentFutureReservations.Depth = 0;
            btnShowAllCurrentFutureReservations.HighEmphasis = true;
            btnShowAllCurrentFutureReservations.Icon = ParadiseFalls.Properties.Resources.futurecurrentcalendar32;
            btnShowAllCurrentFutureReservations.Location = new Point(11, 191);
            btnShowAllCurrentFutureReservations.Margin = new Padding(4, 6, 4, 6);
            btnShowAllCurrentFutureReservations.MouseState = MouseState.HOVER;
            btnShowAllCurrentFutureReservations.Name = "btnShowAllCurrentFutureReservations";
            btnShowAllCurrentFutureReservations.NoAccentTextColor = Color.Empty;
            btnShowAllCurrentFutureReservations.Size = new Size(367, 36);
            btnShowAllCurrentFutureReservations.TabIndex = 2;
            btnShowAllCurrentFutureReservations.Text = "Show all future/current reservations";
            btnShowAllCurrentFutureReservations.Type = MaterialButton.MaterialButtonType.Contained;
            btnShowAllCurrentFutureReservations.UseAccentColor = false;
            btnShowAllCurrentFutureReservations.UseVisualStyleBackColor = true;
            // 
            // btnCheckOut
            // 
            btnCheckOut.AutoSize = false;
            btnCheckOut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCheckOut.Density = MaterialButton.MaterialButtonDensity.Default;
            btnCheckOut.Depth = 0;
            btnCheckOut.HighEmphasis = true;
            btnCheckOut.Icon = ParadiseFalls.Properties.Resources.checkout32;
            btnCheckOut.Location = new Point(407, 299);
            btnCheckOut.Margin = new Padding(4, 6, 4, 6);
            btnCheckOut.MouseState = MouseState.HOVER;
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.NoAccentTextColor = Color.Empty;
            btnCheckOut.Size = new Size(367, 36);
            btnCheckOut.TabIndex = 5;
            btnCheckOut.Text = "Check Out";
            btnCheckOut.Type = MaterialButton.MaterialButtonType.Contained;
            btnCheckOut.UseAccentColor = false;
            btnCheckOut.UseVisualStyleBackColor = true;
            // 
            // btnCheckIn
            // 
            btnCheckIn.AutoSize = false;
            btnCheckIn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCheckIn.Density = MaterialButton.MaterialButtonDensity.Default;
            btnCheckIn.Depth = 0;
            btnCheckIn.HighEmphasis = true;
            btnCheckIn.Icon = ParadiseFalls.Properties.Resources.checkin32;
            btnCheckIn.Location = new Point(11, 299);
            btnCheckIn.Margin = new Padding(4, 6, 4, 6);
            btnCheckIn.MouseState = MouseState.HOVER;
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.NoAccentTextColor = Color.Empty;
            btnCheckIn.Size = new Size(367, 36);
            btnCheckIn.TabIndex = 4;
            btnCheckIn.Text = "Check In";
            btnCheckIn.Type = MaterialButton.MaterialButtonType.Contained;
            btnCheckIn.UseAccentColor = false;
            btnCheckIn.UseVisualStyleBackColor = true;
            // 
            // btnShowAllAvailableRooms
            // 
            btnShowAllAvailableRooms.AutoSize = false;
            btnShowAllAvailableRooms.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnShowAllAvailableRooms.Density = MaterialButton.MaterialButtonDensity.Default;
            btnShowAllAvailableRooms.Depth = 0;
            btnShowAllAvailableRooms.HighEmphasis = true;
            btnShowAllAvailableRooms.Icon = ParadiseFalls.Properties.Resources.Availableroom232;
            btnShowAllAvailableRooms.Location = new Point(11, 407);
            btnShowAllAvailableRooms.Margin = new Padding(4, 6, 4, 6);
            btnShowAllAvailableRooms.MouseState = MouseState.HOVER;
            btnShowAllAvailableRooms.Name = "btnShowAllAvailableRooms";
            btnShowAllAvailableRooms.NoAccentTextColor = Color.Empty;
            btnShowAllAvailableRooms.Size = new Size(367, 36);
            btnShowAllAvailableRooms.TabIndex = 6;
            btnShowAllAvailableRooms.Text = "Show all available rooms";
            btnShowAllAvailableRooms.Type = MaterialButton.MaterialButtonType.Contained;
            btnShowAllAvailableRooms.UseAccentColor = false;
            btnShowAllAvailableRooms.UseVisualStyleBackColor = true;
            // 
            // btnUpdateParadiseRewards
            // 
            btnUpdateParadiseRewards.AutoSize = false;
            btnUpdateParadiseRewards.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnUpdateParadiseRewards.Density = MaterialButton.MaterialButtonDensity.Default;
            btnUpdateParadiseRewards.Depth = 0;
            btnUpdateParadiseRewards.HighEmphasis = true;
            btnUpdateParadiseRewards.Icon = ParadiseFalls.Properties.Resources.update32;
            btnUpdateParadiseRewards.Location = new Point(407, 515);
            btnUpdateParadiseRewards.Margin = new Padding(4, 6, 4, 6);
            btnUpdateParadiseRewards.MouseState = MouseState.HOVER;
            btnUpdateParadiseRewards.Name = "btnUpdateParadiseRewards";
            btnUpdateParadiseRewards.NoAccentTextColor = Color.Empty;
            btnUpdateParadiseRewards.Size = new Size(367, 36);
            btnUpdateParadiseRewards.TabIndex = 9;
            btnUpdateParadiseRewards.Text = "Update Paradise Rewards Info";
            btnUpdateParadiseRewards.Type = MaterialButton.MaterialButtonType.Contained;
            btnUpdateParadiseRewards.UseAccentColor = false;
            btnUpdateParadiseRewards.UseVisualStyleBackColor = true;
            btnUpdateParadiseRewards.Visible = false;
            btnUpdateParadiseRewards.Click += btnUpdateParadiseRewards_Click;
            // 
            // btnManageParadiseRewards
            // 
            btnManageParadiseRewards.AutoSize = false;
            btnManageParadiseRewards.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnManageParadiseRewards.Density = MaterialButton.MaterialButtonDensity.Default;
            btnManageParadiseRewards.Depth = 0;
            btnManageParadiseRewards.HighEmphasis = true;
            btnManageParadiseRewards.Icon = ParadiseFalls.Properties.Resources.manage32;
            btnManageParadiseRewards.Location = new Point(11, 515);
            btnManageParadiseRewards.Margin = new Padding(4, 6, 4, 6);
            btnManageParadiseRewards.MouseState = MouseState.HOVER;
            btnManageParadiseRewards.Name = "btnManageParadiseRewards";
            btnManageParadiseRewards.NoAccentTextColor = Color.Empty;
            btnManageParadiseRewards.Size = new Size(367, 36);
            btnManageParadiseRewards.TabIndex = 8;
            btnManageParadiseRewards.Text = "Manage paradise rewards";
            btnManageParadiseRewards.Type = MaterialButton.MaterialButtonType.Contained;
            btnManageParadiseRewards.UseAccentColor = false;
            btnManageParadiseRewards.UseVisualStyleBackColor = true;
            btnManageParadiseRewards.Visible = false;
            // 
            // btnFindExistingReservation
            // 
            btnFindExistingReservation.AutoSize = false;
            btnFindExistingReservation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnFindExistingReservation.Density = MaterialButton.MaterialButtonDensity.Default;
            btnFindExistingReservation.Depth = 0;
            btnFindExistingReservation.HighEmphasis = true;
            btnFindExistingReservation.Icon = ParadiseFalls.Properties.Resources.calendar32;
            btnFindExistingReservation.Location = new Point(407, 83);
            btnFindExistingReservation.Margin = new Padding(4, 6, 4, 6);
            btnFindExistingReservation.MouseState = MouseState.HOVER;
            btnFindExistingReservation.Name = "btnFindExistingReservation";
            btnFindExistingReservation.NoAccentTextColor = Color.Empty;
            btnFindExistingReservation.Size = new Size(367, 36);
            btnFindExistingReservation.TabIndex = 1;
            btnFindExistingReservation.Text = "Find an existing reservation";
            btnFindExistingReservation.Type = MaterialButton.MaterialButtonType.Contained;
            btnFindExistingReservation.UseAccentColor = false;
            btnFindExistingReservation.UseVisualStyleBackColor = true;
            btnFindExistingReservation.Click += btnFindExistingReservation_Click;
            // 
            // btnMakeNewReservation
            // 
            btnMakeNewReservation.AutoSize = false;
            btnMakeNewReservation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnMakeNewReservation.Density = MaterialButton.MaterialButtonDensity.Default;
            btnMakeNewReservation.Depth = 0;
            btnMakeNewReservation.HighEmphasis = true;
            btnMakeNewReservation.Icon = ParadiseFalls.Properties.Resources.Makeabooking32;
            btnMakeNewReservation.Location = new Point(11, 83);
            btnMakeNewReservation.Margin = new Padding(4, 6, 4, 6);
            btnMakeNewReservation.MouseState = MouseState.HOVER;
            btnMakeNewReservation.Name = "btnMakeNewReservation";
            btnMakeNewReservation.NoAccentTextColor = Color.Empty;
            btnMakeNewReservation.Size = new Size(367, 36);
            btnMakeNewReservation.TabIndex = 0;
            btnMakeNewReservation.Text = "Make a new reservation";
            btnMakeNewReservation.Type = MaterialButton.MaterialButtonType.Contained;
            btnMakeNewReservation.UseAccentColor = false;
            btnMakeNewReservation.UseVisualStyleBackColor = true;
            btnMakeNewReservation.Click += btnMakeNewReservation_Click;
            // 
            // txtSearchLoyaltyNumberEmail
            // 
            txtSearchLoyaltyNumberEmail.AnimateReadOnly = false;
            txtSearchLoyaltyNumberEmail.BackgroundImageLayout = ImageLayout.None;
            txtSearchLoyaltyNumberEmail.CharacterCasing = CharacterCasing.Normal;
            txtSearchLoyaltyNumberEmail.Depth = 0;
            txtSearchLoyaltyNumberEmail.Font = new Font("Roboto", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtSearchLoyaltyNumberEmail.HideSelection = true;
            txtSearchLoyaltyNumberEmail.LeadingIcon = null;
            txtSearchLoyaltyNumberEmail.Location = new Point(1068, 418);
            txtSearchLoyaltyNumberEmail.MaxLength = 300;
            txtSearchLoyaltyNumberEmail.MouseState = MouseState.OUT;
            txtSearchLoyaltyNumberEmail.Name = "txtSearchLoyaltyNumberEmail";
            txtSearchLoyaltyNumberEmail.PasswordChar = '\0';
            txtSearchLoyaltyNumberEmail.PrefixSuffixText = null;
            txtSearchLoyaltyNumberEmail.ReadOnly = false;
            txtSearchLoyaltyNumberEmail.RightToLeft = RightToLeft.No;
            txtSearchLoyaltyNumberEmail.SelectedText = "";
            txtSearchLoyaltyNumberEmail.SelectionLength = 0;
            txtSearchLoyaltyNumberEmail.SelectionStart = 0;
            txtSearchLoyaltyNumberEmail.ShortcutsEnabled = true;
            txtSearchLoyaltyNumberEmail.Size = new Size(446, 48);
            txtSearchLoyaltyNumberEmail.TabIndex = 1;
            txtSearchLoyaltyNumberEmail.TabStop = false;
            txtSearchLoyaltyNumberEmail.TextAlign = HorizontalAlignment.Left;
            txtSearchLoyaltyNumberEmail.TrailingIcon = null;
            txtSearchLoyaltyNumberEmail.UseSystemPasswordChar = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(63, 81, 181);
            panel1.Controls.Add(btnOtherUsers);
            panel1.Controls.Add(btnCurrentUser);
            panel1.Controls.Add(btnSignOut);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1680, 80);
            panel1.TabIndex = 4;
            // 
            // btnOtherUsers
            // 
            btnOtherUsers.FlatAppearance.BorderSize = 0;
            btnOtherUsers.FlatStyle = FlatStyle.Flat;
            btnOtherUsers.Font = new Font("Roboto", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOtherUsers.ForeColor = Color.White;
            btnOtherUsers.Image = ParadiseFalls.Properties.Resources.otheruserssettings32;
            btnOtherUsers.ImageAlign = ContentAlignment.MiddleLeft;
            btnOtherUsers.Location = new Point(1126, 18);
            btnOtherUsers.Name = "btnOtherUsers";
            btnOtherUsers.Size = new Size(161, 44);
            btnOtherUsers.TabIndex = 5;
            btnOtherUsers.Text = "     Other Users";
            btnOtherUsers.UseVisualStyleBackColor = true;
            btnOtherUsers.Click += btnOtherUsers_Click;
            // 
            // btnCurrentUser
            // 
            btnCurrentUser.FlatAppearance.BorderSize = 0;
            btnCurrentUser.FlatStyle = FlatStyle.Flat;
            btnCurrentUser.Font = new Font("Roboto", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCurrentUser.ForeColor = Color.White;
            btnCurrentUser.Image = ParadiseFalls.Properties.Resources.currentusersettings32;
            btnCurrentUser.ImageAlign = ContentAlignment.MiddleLeft;
            btnCurrentUser.Location = new Point(1316, 18);
            btnCurrentUser.Name = "btnCurrentUser";
            btnCurrentUser.Size = new Size(161, 44);
            btnCurrentUser.TabIndex = 4;
            btnCurrentUser.Text = "     Current User";
            btnCurrentUser.UseVisualStyleBackColor = true;
            btnCurrentUser.Click += btnCurrentUser_Click;
            // 
            // btnSignOut
            // 
            btnSignOut.FlatAppearance.BorderSize = 0;
            btnSignOut.FlatStyle = FlatStyle.Flat;
            btnSignOut.Font = new Font("Roboto", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignOut.ForeColor = Color.White;
            btnSignOut.Image = ParadiseFalls.Properties.Resources.signout32;
            btnSignOut.ImageAlign = ContentAlignment.MiddleLeft;
            btnSignOut.Location = new Point(1506, 18);
            btnSignOut.Name = "btnSignOut";
            btnSignOut.Size = new Size(161, 44);
            btnSignOut.TabIndex = 3;
            btnSignOut.Text = "Sign Out";
            btnSignOut.UseVisualStyleBackColor = true;
            btnSignOut.Click += btnSignOut_Click;
            // 
            // btnSearch
            // 
            btnSearch.AutoSize = false;
            btnSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSearch.Density = MaterialButton.MaterialButtonDensity.Default;
            btnSearch.Depth = 0;
            btnSearch.HighEmphasis = true;
            btnSearch.Icon = ParadiseFalls.Properties.Resources.search32;
            btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearch.Location = new Point(1175, 475);
            btnSearch.Margin = new Padding(4, 6, 4, 6);
            btnSearch.MouseState = MouseState.HOVER;
            btnSearch.Name = "btnSearch";
            btnSearch.NoAccentTextColor = Color.Empty;
            btnSearch.Size = new Size(227, 36);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.Type = MaterialButton.MaterialButtonType.Contained;
            btnSearch.UseAccentColor = false;
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // ctrlGuestInfo1
            // 
            ctrlGuestInfo1.Location = new Point(1025, 127);
            ctrlGuestInfo1.Name = "ctrlGuestInfo1";
            ctrlGuestInfo1.Size = new Size(538, 911);
            ctrlGuestInfo1.TabIndex = 5;
            ctrlGuestInfo1.Visible = false;
            ctrlGuestInfo1.OnGuestFound += ctrlGuestInfo1_OnGuestFound;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmMain
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1680, 1050);
            Controls.Add(btnSearch);
            Controls.Add(panel1);
            Controls.Add(txtSearchLoyaltyNumberEmail);
            Controls.Add(gbOptions);
            Controls.Add(ctrlGuestInfo1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmMain";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            gbOptions.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox gbOptions;
        private MaterialButton btnManageParadiseRewards;
        private MaterialButton btnFindExistingReservation;
        private MaterialButton btnMakeNewReservation;
        private MaterialButton btnCheckOut;
        private MaterialButton btnCheckIn;
        private MaterialButton btnShowAllAvailableRooms;
        private MaterialButton btnUpdateParadiseRewards;
        private MaterialButton btnShowAllPastReservations;
        private MaterialButton btnShowAllCurrentFutureReservations;
        private MaterialButton btnShowAllOccupiedRooms;
        private MaterialTextBox2 txtSearchLoyaltyNumberEmail;
        private Panel panel1;
        private Button btnSignOut;
        private Button btnOtherUsers;
        private Button btnCurrentUser;
        private ParadiseFalls.Guest.Controls.ctrlGuestInfo ctrlGuestInfo1;
        private ErrorProvider errorProvider1;
        private MaterialButton btnEnrollinParadiseRewards;
        public MaterialButton btnSearch;
    }
}
