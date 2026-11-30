namespace ParadiseFalls.Reservations
{
    partial class frmModifyExistingReservation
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
            ReservationPanel = new Panel();
            lblConfirmationNumber = new Label();
            label1 = new Label();
            lblAddUpdateUser = new Label();
            btnCancelReservation = new MaterialButton();
            flpRooms = new FlowLayoutPanel();
            btnModifyReservation = new MaterialButton();
            btnChangeMembership = new MaterialButton();
            btnChangeGuestInfo = new MaterialButton();
            gbReservationDetails = new GroupBox();
            lblTotalNights = new MaterialLabel();
            materialLabel5 = new MaterialLabel();
            lblSpecialRequests = new MaterialLabel();
            materialLabel4 = new MaterialLabel();
            lblCheckOut = new MaterialLabel();
            lblCheckIn = new MaterialLabel();
            lblChildren = new MaterialLabel();
            lblAdults = new MaterialLabel();
            lblRooms = new MaterialLabel();
            materialLabel20 = new MaterialLabel();
            materialLabel19 = new MaterialLabel();
            materialLabel18 = new MaterialLabel();
            materialLabel15 = new MaterialLabel();
            materialLabel14 = new MaterialLabel();
            lblPoints = new MaterialLabel();
            lblTotalForStay = new MaterialLabel();
            materialLabel27 = new MaterialLabel();
            materialLabel25 = new MaterialLabel();
            gbGuestDetails = new GroupBox();
            lblAddress = new MaterialLabel();
            lblCountry = new MaterialLabel();
            lblEmail = new MaterialLabel();
            lblLastName = new MaterialLabel();
            lblFirstName = new MaterialLabel();
            materialLabel3 = new MaterialLabel();
            materialLabel2 = new MaterialLabel();
            materialLabel1 = new MaterialLabel();
            materialLabel17 = new MaterialLabel();
            materialLabel16 = new MaterialLabel();
            ctrlCreatedUpdatedAt1 = new ParadiseFalls.Global.Controls.ctrlCreatedUpdatedAt();
            ReservationPanel.SuspendLayout();
            gbReservationDetails.SuspendLayout();
            gbGuestDetails.SuspendLayout();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close;
            btnClose.Location = new Point(1174, 2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 59;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ReservationPanel
            // 
            ReservationPanel.BackColor = Color.ForestGreen;
            ReservationPanel.Controls.Add(lblConfirmationNumber);
            ReservationPanel.Controls.Add(label1);
            ReservationPanel.Location = new Point(12, 68);
            ReservationPanel.Name = "ReservationPanel";
            ReservationPanel.Size = new Size(1190, 100);
            ReservationPanel.TabIndex = 60;
            // 
            // lblConfirmationNumber
            // 
            lblConfirmationNumber.AutoSize = true;
            lblConfirmationNumber.Font = new Font("Roboto Light", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblConfirmationNumber.ForeColor = SystemColors.ButtonFace;
            lblConfirmationNumber.Location = new Point(648, 31);
            lblConfirmationNumber.Name = "lblConfirmationNumber";
            lblConfirmationNumber.Size = new Size(41, 35);
            lblConfirmationNumber.TabIndex = 63;
            lblConfirmationNumber.Text = "??";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Roboto Light", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(339, 31);
            label1.Name = "label1";
            label1.Size = new Size(299, 35);
            label1.TabIndex = 62;
            label1.Text = "Confirmation Number:";
            // 
            // lblAddUpdateUser
            // 
            lblAddUpdateUser.AutoSize = true;
            lblAddUpdateUser.Font = new Font("Roboto Light", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddUpdateUser.Location = new Point(407, 18);
            lblAddUpdateUser.Name = "lblAddUpdateUser";
            lblAddUpdateUser.Size = new Size(369, 35);
            lblAddUpdateUser.TabIndex = 61;
            lblAddUpdateUser.Text = "Modify Existing Reservation";
            // 
            // btnCancelReservation
            // 
            btnCancelReservation.AutoSize = false;
            btnCancelReservation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancelReservation.Density = MaterialButton.MaterialButtonDensity.Default;
            btnCancelReservation.Depth = 0;
            btnCancelReservation.HighEmphasis = true;
            btnCancelReservation.Icon = null;
            btnCancelReservation.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelReservation.Location = new Point(13, 188);
            btnCancelReservation.Margin = new Padding(4, 6, 4, 6);
            btnCancelReservation.MouseState = MouseState.HOVER;
            btnCancelReservation.Name = "btnCancelReservation";
            btnCancelReservation.NoAccentTextColor = Color.Empty;
            btnCancelReservation.Size = new Size(196, 36);
            btnCancelReservation.TabIndex = 62;
            btnCancelReservation.Text = "Cancel Reservation";
            btnCancelReservation.Type = MaterialButton.MaterialButtonType.Contained;
            btnCancelReservation.UseAccentColor = false;
            btnCancelReservation.UseVisualStyleBackColor = true;
            btnCancelReservation.Click += btnCancelReservation_Click;
            // 
            // flpRooms
            // 
            flpRooms.Location = new Point(13, 478);
            flpRooms.Name = "flpRooms";
            flpRooms.Size = new Size(1189, 210);
            flpRooms.TabIndex = 65;
            // 
            // btnModifyReservation
            // 
            btnModifyReservation.AutoSize = false;
            btnModifyReservation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnModifyReservation.Density = MaterialButton.MaterialButtonDensity.Default;
            btnModifyReservation.Depth = 0;
            btnModifyReservation.HighEmphasis = true;
            btnModifyReservation.Icon = null;
            btnModifyReservation.ImageAlign = ContentAlignment.MiddleLeft;
            btnModifyReservation.Location = new Point(343, 188);
            btnModifyReservation.Margin = new Padding(4, 6, 4, 6);
            btnModifyReservation.MouseState = MouseState.HOVER;
            btnModifyReservation.Name = "btnModifyReservation";
            btnModifyReservation.NoAccentTextColor = Color.Empty;
            btnModifyReservation.Size = new Size(196, 36);
            btnModifyReservation.TabIndex = 66;
            btnModifyReservation.Text = "Modify Reservation";
            btnModifyReservation.Type = MaterialButton.MaterialButtonType.Contained;
            btnModifyReservation.UseAccentColor = false;
            btnModifyReservation.UseVisualStyleBackColor = true;
            // 
            // btnChangeMembership
            // 
            btnChangeMembership.AutoSize = false;
            btnChangeMembership.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnChangeMembership.Density = MaterialButton.MaterialButtonDensity.Default;
            btnChangeMembership.Depth = 0;
            btnChangeMembership.HighEmphasis = true;
            btnChangeMembership.Icon = null;
            btnChangeMembership.ImageAlign = ContentAlignment.MiddleLeft;
            btnChangeMembership.Location = new Point(673, 188);
            btnChangeMembership.Margin = new Padding(4, 6, 4, 6);
            btnChangeMembership.MouseState = MouseState.HOVER;
            btnChangeMembership.Name = "btnChangeMembership";
            btnChangeMembership.NoAccentTextColor = Color.Empty;
            btnChangeMembership.Size = new Size(196, 36);
            btnChangeMembership.TabIndex = 67;
            btnChangeMembership.Text = "Change Membership";
            btnChangeMembership.Type = MaterialButton.MaterialButtonType.Contained;
            btnChangeMembership.UseAccentColor = false;
            btnChangeMembership.UseVisualStyleBackColor = true;
            // 
            // btnChangeGuestInfo
            // 
            btnChangeGuestInfo.AutoSize = false;
            btnChangeGuestInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnChangeGuestInfo.Density = MaterialButton.MaterialButtonDensity.Default;
            btnChangeGuestInfo.Depth = 0;
            btnChangeGuestInfo.HighEmphasis = true;
            btnChangeGuestInfo.Icon = null;
            btnChangeGuestInfo.ImageAlign = ContentAlignment.MiddleLeft;
            btnChangeGuestInfo.Location = new Point(1003, 188);
            btnChangeGuestInfo.Margin = new Padding(4, 6, 4, 6);
            btnChangeGuestInfo.MouseState = MouseState.HOVER;
            btnChangeGuestInfo.Name = "btnChangeGuestInfo";
            btnChangeGuestInfo.NoAccentTextColor = Color.Empty;
            btnChangeGuestInfo.Size = new Size(196, 36);
            btnChangeGuestInfo.TabIndex = 68;
            btnChangeGuestInfo.Text = "Change Guest Info";
            btnChangeGuestInfo.Type = MaterialButton.MaterialButtonType.Contained;
            btnChangeGuestInfo.UseAccentColor = false;
            btnChangeGuestInfo.UseVisualStyleBackColor = true;
            // 
            // gbReservationDetails
            // 
            gbReservationDetails.Controls.Add(lblTotalNights);
            gbReservationDetails.Controls.Add(materialLabel5);
            gbReservationDetails.Controls.Add(lblSpecialRequests);
            gbReservationDetails.Controls.Add(materialLabel4);
            gbReservationDetails.Controls.Add(lblCheckOut);
            gbReservationDetails.Controls.Add(lblCheckIn);
            gbReservationDetails.Controls.Add(lblChildren);
            gbReservationDetails.Controls.Add(lblAdults);
            gbReservationDetails.Controls.Add(lblRooms);
            gbReservationDetails.Controls.Add(materialLabel20);
            gbReservationDetails.Controls.Add(materialLabel19);
            gbReservationDetails.Controls.Add(materialLabel18);
            gbReservationDetails.Controls.Add(materialLabel15);
            gbReservationDetails.Controls.Add(materialLabel14);
            gbReservationDetails.Controls.Add(lblPoints);
            gbReservationDetails.Controls.Add(lblTotalForStay);
            gbReservationDetails.Controls.Add(materialLabel27);
            gbReservationDetails.Controls.Add(materialLabel25);
            gbReservationDetails.Font = new Font("Roboto", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbReservationDetails.Location = new Point(12, 335);
            gbReservationDetails.Name = "gbReservationDetails";
            gbReservationDetails.Size = new Size(1190, 136);
            gbReservationDetails.TabIndex = 69;
            gbReservationDetails.TabStop = false;
            gbReservationDetails.Text = "Reservation Details";
            // 
            // lblTotalNights
            // 
            lblTotalNights.AutoSize = true;
            lblTotalNights.Depth = 0;
            lblTotalNights.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTotalNights.Location = new Point(1122, 66);
            lblTotalNights.MouseState = MouseState.HOVER;
            lblTotalNights.Name = "lblTotalNights";
            lblTotalNights.Size = new Size(10, 19);
            lblTotalNights.TabIndex = 63;
            lblTotalNights.Text = "0";
            // 
            // materialLabel5
            // 
            materialLabel5.AutoSize = true;
            materialLabel5.Depth = 0;
            materialLabel5.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel5.Location = new Point(1018, 66);
            materialLabel5.MouseState = MouseState.HOVER;
            materialLabel5.Name = "materialLabel5";
            materialLabel5.Size = new Size(92, 19);
            materialLabel5.TabIndex = 62;
            materialLabel5.Text = "Total Nights:";
            // 
            // lblSpecialRequests
            // 
            lblSpecialRequests.AutoSize = true;
            lblSpecialRequests.Depth = 0;
            lblSpecialRequests.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblSpecialRequests.Location = new Point(143, 100);
            lblSpecialRequests.MouseState = MouseState.HOVER;
            lblSpecialRequests.Name = "lblSpecialRequests";
            lblSpecialRequests.Size = new Size(17, 19);
            lblSpecialRequests.TabIndex = 61;
            lblSpecialRequests.Text = "??";
            // 
            // materialLabel4
            // 
            materialLabel4.AutoSize = true;
            materialLabel4.Depth = 0;
            materialLabel4.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel4.Location = new Point(11, 100);
            materialLabel4.MouseState = MouseState.HOVER;
            materialLabel4.Name = "materialLabel4";
            materialLabel4.Size = new Size(126, 19);
            materialLabel4.TabIndex = 60;
            materialLabel4.Text = "Special Requests:";
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Depth = 0;
            lblCheckOut.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblCheckOut.Location = new Point(972, 30);
            lblCheckOut.MouseState = MouseState.HOVER;
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(17, 19);
            lblCheckOut.TabIndex = 59;
            lblCheckOut.Text = "??";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Depth = 0;
            lblCheckIn.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblCheckIn.Location = new Point(750, 30);
            lblCheckIn.MouseState = MouseState.HOVER;
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(17, 19);
            lblCheckIn.TabIndex = 58;
            lblCheckIn.Text = "??";
            // 
            // lblChildren
            // 
            lblChildren.AutoSize = true;
            lblChildren.Depth = 0;
            lblChildren.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblChildren.Location = new Point(538, 30);
            lblChildren.MouseState = MouseState.HOVER;
            lblChildren.Name = "lblChildren";
            lblChildren.Size = new Size(17, 19);
            lblChildren.TabIndex = 57;
            lblChildren.Text = "??";
            // 
            // lblAdults
            // 
            lblAdults.AutoSize = true;
            lblAdults.Depth = 0;
            lblAdults.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAdults.Location = new Point(328, 30);
            lblAdults.MouseState = MouseState.HOVER;
            lblAdults.Name = "lblAdults";
            lblAdults.Size = new Size(17, 19);
            lblAdults.TabIndex = 56;
            lblAdults.Text = "??";
            // 
            // lblRooms
            // 
            lblRooms.AutoSize = true;
            lblRooms.Depth = 0;
            lblRooms.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblRooms.Location = new Point(131, 30);
            lblRooms.MouseState = MouseState.HOVER;
            lblRooms.Name = "lblRooms";
            lblRooms.Size = new Size(17, 19);
            lblRooms.TabIndex = 55;
            lblRooms.Text = "??";
            // 
            // materialLabel20
            // 
            materialLabel20.AutoSize = true;
            materialLabel20.Depth = 0;
            materialLabel20.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel20.Location = new Point(11, 30);
            materialLabel20.MouseState = MouseState.HOVER;
            materialLabel20.Name = "materialLabel20";
            materialLabel20.Size = new Size(55, 19);
            materialLabel20.TabIndex = 54;
            materialLabel20.Text = "Rooms:";
            // 
            // materialLabel19
            // 
            materialLabel19.AutoSize = true;
            materialLabel19.Depth = 0;
            materialLabel19.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel19.Location = new Point(410, 30);
            materialLabel19.MouseState = MouseState.HOVER;
            materialLabel19.Name = "materialLabel19";
            materialLabel19.Size = new Size(63, 19);
            materialLabel19.TabIndex = 53;
            materialLabel19.Text = "Children:";
            // 
            // materialLabel18
            // 
            materialLabel18.AutoSize = true;
            materialLabel18.Depth = 0;
            materialLabel18.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel18.Location = new Point(213, 30);
            materialLabel18.MouseState = MouseState.HOVER;
            materialLabel18.Name = "materialLabel18";
            materialLabel18.Size = new Size(50, 19);
            materialLabel18.TabIndex = 52;
            materialLabel18.Text = "Adults:";
            // 
            // materialLabel15
            // 
            materialLabel15.AutoSize = true;
            materialLabel15.Depth = 0;
            materialLabel15.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel15.Location = new Point(832, 30);
            materialLabel15.MouseState = MouseState.HOVER;
            materialLabel15.Name = "materialLabel15";
            materialLabel15.Size = new Size(75, 19);
            materialLabel15.TabIndex = 51;
            materialLabel15.Text = "Check out:";
            // 
            // materialLabel14
            // 
            materialLabel14.AutoSize = true;
            materialLabel14.Depth = 0;
            materialLabel14.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel14.Location = new Point(620, 30);
            materialLabel14.MouseState = MouseState.HOVER;
            materialLabel14.Name = "materialLabel14";
            materialLabel14.Size = new Size(65, 19);
            materialLabel14.TabIndex = 50;
            materialLabel14.Text = "Check in:";
            // 
            // lblPoints
            // 
            lblPoints.AutoSize = true;
            lblPoints.Depth = 0;
            lblPoints.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPoints.Location = new Point(570, 66);
            lblPoints.MouseState = MouseState.HOVER;
            lblPoints.Name = "lblPoints";
            lblPoints.Size = new Size(10, 19);
            lblPoints.TabIndex = 44;
            lblPoints.Text = "0";
            // 
            // lblTotalForStay
            // 
            lblTotalForStay.AutoSize = true;
            lblTotalForStay.Depth = 0;
            lblTotalForStay.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTotalForStay.Location = new Point(131, 66);
            lblTotalForStay.MouseState = MouseState.HOVER;
            lblTotalForStay.Name = "lblTotalForStay";
            lblTotalForStay.Size = new Size(10, 19);
            lblTotalForStay.TabIndex = 43;
            lblTotalForStay.Text = "0";
            // 
            // materialLabel27
            // 
            materialLabel27.AutoSize = true;
            materialLabel27.Depth = 0;
            materialLabel27.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel27.Location = new Point(466, 66);
            materialLabel27.MouseState = MouseState.HOVER;
            materialLabel27.Name = "materialLabel27";
            materialLabel27.Size = new Size(89, 19);
            materialLabel27.TabIndex = 42;
            materialLabel27.Text = "Points Used:";
            // 
            // materialLabel25
            // 
            materialLabel25.AutoSize = true;
            materialLabel25.Depth = 0;
            materialLabel25.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel25.Location = new Point(11, 66);
            materialLabel25.MouseState = MouseState.HOVER;
            materialLabel25.Name = "materialLabel25";
            materialLabel25.Size = new Size(105, 19);
            materialLabel25.TabIndex = 41;
            materialLabel25.Text = "Total For Stay:";
            // 
            // gbGuestDetails
            // 
            gbGuestDetails.Controls.Add(lblAddress);
            gbGuestDetails.Controls.Add(lblCountry);
            gbGuestDetails.Controls.Add(lblEmail);
            gbGuestDetails.Controls.Add(lblLastName);
            gbGuestDetails.Controls.Add(lblFirstName);
            gbGuestDetails.Controls.Add(materialLabel3);
            gbGuestDetails.Controls.Add(materialLabel2);
            gbGuestDetails.Controls.Add(materialLabel1);
            gbGuestDetails.Controls.Add(materialLabel17);
            gbGuestDetails.Controls.Add(materialLabel16);
            gbGuestDetails.Font = new Font("Roboto", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbGuestDetails.Location = new Point(12, 235);
            gbGuestDetails.Name = "gbGuestDetails";
            gbGuestDetails.Size = new Size(1190, 95);
            gbGuestDetails.TabIndex = 70;
            gbGuestDetails.TabStop = false;
            gbGuestDetails.Text = "Guest Details";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Depth = 0;
            lblAddress.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAddress.Location = new Point(664, 56);
            lblAddress.MouseState = MouseState.HOVER;
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(17, 19);
            lblAddress.TabIndex = 16;
            lblAddress.Text = "??";
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Depth = 0;
            lblCountry.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblCountry.Location = new Point(384, 56);
            lblCountry.MouseState = MouseState.HOVER;
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(17, 19);
            lblCountry.TabIndex = 15;
            lblCountry.Text = "??";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Depth = 0;
            lblEmail.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblEmail.Location = new Point(369, 23);
            lblEmail.MouseState = MouseState.HOVER;
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(17, 19);
            lblEmail.TabIndex = 14;
            lblEmail.Text = "??";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Depth = 0;
            lblLastName.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblLastName.Location = new Point(99, 56);
            lblLastName.MouseState = MouseState.HOVER;
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(17, 19);
            lblLastName.TabIndex = 13;
            lblLastName.Text = "??";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Depth = 0;
            lblFirstName.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblFirstName.Location = new Point(99, 23);
            lblFirstName.MouseState = MouseState.HOVER;
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(17, 19);
            lblFirstName.TabIndex = 12;
            lblFirstName.Text = "??";
            // 
            // materialLabel3
            // 
            materialLabel3.AutoSize = true;
            materialLabel3.Depth = 0;
            materialLabel3.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel3.Location = new Point(596, 56);
            materialLabel3.MouseState = MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(62, 19);
            materialLabel3.TabIndex = 11;
            materialLabel3.Text = "Address:";
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(318, 56);
            materialLabel2.MouseState = MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(60, 19);
            materialLabel2.TabIndex = 10;
            materialLabel2.Text = "Country:";
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(318, 23);
            materialLabel1.MouseState = MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(45, 19);
            materialLabel1.TabIndex = 9;
            materialLabel1.Text = "Email:";
            // 
            // materialLabel17
            // 
            materialLabel17.AutoSize = true;
            materialLabel17.Depth = 0;
            materialLabel17.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel17.Location = new Point(11, 56);
            materialLabel17.MouseState = MouseState.HOVER;
            materialLabel17.Name = "materialLabel17";
            materialLabel17.Size = new Size(82, 19);
            materialLabel17.TabIndex = 8;
            materialLabel17.Text = "Last Name:";
            // 
            // materialLabel16
            // 
            materialLabel16.AutoSize = true;
            materialLabel16.Depth = 0;
            materialLabel16.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel16.Location = new Point(11, 23);
            materialLabel16.MouseState = MouseState.HOVER;
            materialLabel16.Name = "materialLabel16";
            materialLabel16.Size = new Size(82, 19);
            materialLabel16.TabIndex = 7;
            materialLabel16.Text = "First Name:";
            // 
            // ctrlCreatedUpdatedAt1
            // 
            ctrlCreatedUpdatedAt1.BorderStyle = BorderStyle.FixedSingle;
            ctrlCreatedUpdatedAt1.Location = new Point(371, 698);
            ctrlCreatedUpdatedAt1.Name = "ctrlCreatedUpdatedAt1";
            ctrlCreatedUpdatedAt1.Size = new Size(444, 95);
            ctrlCreatedUpdatedAt1.TabIndex = 71;
            // 
            // frmModifyExistingReservation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(1214, 805);
            Controls.Add(ctrlCreatedUpdatedAt1);
            Controls.Add(gbGuestDetails);
            Controls.Add(gbReservationDetails);
            Controls.Add(btnChangeGuestInfo);
            Controls.Add(btnChangeMembership);
            Controls.Add(btnModifyReservation);
            Controls.Add(flpRooms);
            Controls.Add(btnCancelReservation);
            Controls.Add(lblAddUpdateUser);
            Controls.Add(ReservationPanel);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmModifyExistingReservation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modify Existing Reservation";
            Load += frmModifyExistingReservation_Load;
            ReservationPanel.ResumeLayout(false);
            ReservationPanel.PerformLayout();
            gbReservationDetails.ResumeLayout(false);
            gbReservationDetails.PerformLayout();
            gbGuestDetails.ResumeLayout(false);
            gbGuestDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private Panel ReservationPanel;
        private Label lblAddUpdateUser;
        private MaterialButton btnCancelReservation;
        private FlowLayoutPanel flpRooms;
        private MaterialButton btnModifyReservation;
        private MaterialButton btnChangeMembership;
        private MaterialButton btnChangeGuestInfo;
        private GroupBox gbReservationDetails;
        private Label lblConfirmationNumber;
        private Label label1;
        private GroupBox gbGuestDetails;
        private MaterialLabel materialLabel16;
        private MaterialLabel materialLabel17;
        private MaterialLabel lblAddress;
        private MaterialLabel lblCountry;
        private MaterialLabel lblEmail;
        private MaterialLabel lblLastName;
        private MaterialLabel lblFirstName;
        private MaterialLabel materialLabel3;
        private MaterialLabel materialLabel2;
        private MaterialLabel materialLabel1;
        private MaterialLabel lblPoints;
        private MaterialLabel lblTotalForStay;
        private MaterialLabel materialLabel27;
        private MaterialLabel materialLabel25;
        private MaterialLabel lblCheckOut;
        private MaterialLabel lblCheckIn;
        private MaterialLabel lblChildren;
        private MaterialLabel lblAdults;
        private MaterialLabel lblRooms;
        private MaterialLabel materialLabel20;
        private MaterialLabel materialLabel19;
        private MaterialLabel materialLabel18;
        private MaterialLabel materialLabel15;
        private MaterialLabel materialLabel14;
        private MaterialLabel lblSpecialRequests;
        private MaterialLabel materialLabel4;
        private Global.Controls.ctrlCreatedUpdatedAt ctrlCreatedUpdatedAt1;
        private MaterialLabel lblTotalNights;
        private MaterialLabel materialLabel5;
    }
}