namespace ParadiseFalls.Reservations
{
    partial class frmMakeaNewReservation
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
            tabControl1 = new TabControl();
            tabDetails = new TabPage();
            pnlDetails = new Panel();
            pnlRoom1 = new Panel();
            txtRoom1Children = new TextBox();
            txtRoom1Adults = new TextBox();
            materialLabel9 = new MaterialLabel();
            materialLabel4 = new MaterialLabel();
            pnlRoom5 = new Panel();
            txtRoom5Children = new TextBox();
            txtRoom5Adults = new TextBox();
            materialLabel13 = new MaterialLabel();
            materialLabel8 = new MaterialLabel();
            pnlRoom4 = new Panel();
            txtRoom4Children = new TextBox();
            txtRoom4Adults = new TextBox();
            materialLabel10 = new MaterialLabel();
            materialLabel5 = new MaterialLabel();
            pnlRoom3 = new Panel();
            txtRoom3Adults = new TextBox();
            txtRoom3Children = new TextBox();
            materialLabel11 = new MaterialLabel();
            materialLabel6 = new MaterialLabel();
            pnlRoom2 = new Panel();
            txtRoom2Adults = new TextBox();
            txtRoom2Children = new TextBox();
            materialLabel12 = new MaterialLabel();
            materialLabel7 = new MaterialLabel();
            btnProceedDetails = new MaterialButton();
            materialLabel3 = new MaterialLabel();
            cbNumberOfRooms = new MaterialComboBox();
            materialLabel2 = new MaterialLabel();
            materialLabel1 = new MaterialLabel();
            dtpCheckOut = new DateTimePicker();
            dtpCheckIn = new DateTimePicker();
            tabRooms = new TabPage();
            flpRooms = new FlowLayoutPanel();
            gbSelectedRooms = new GroupBox();
            pnlRequestedRooms = new Panel();
            lblTotalPoints = new Label();
            label3 = new Label();
            lblTotalPrice = new Label();
            lblRoomsRequired = new Label();
            label2 = new Label();
            label1 = new Label();
            lblSelectedRooms = new Label();
            btnProceedRooms = new MaterialButton();
            tabConfirm = new TabPage();
            pnlGuestCC = new Panel();
            materialLabel32 = new MaterialLabel();
            txtExpiryMonth = new MaterialTextBox2();
            materialLabel31 = new MaterialLabel();
            materialLabel29 = new MaterialLabel();
            txtCVV = new MaterialTextBox2();
            txtExpiryYear = new MaterialTextBox2();
            txtCreditCard = new MaterialTextBox2();
            pnlGuestInfo = new Panel();
            txtAddress = new MaterialTextBox2();
            txtEmail = new MaterialTextBox2();
            txtPhoneNumber = new MaterialTextBox2();
            txtLastName = new MaterialTextBox2();
            txtFirstName = new MaterialTextBox2();
            materialLabel24 = new MaterialLabel();
            cbCountry = new MaterialComboBox();
            materialLabel23 = new MaterialLabel();
            materialLabel22 = new MaterialLabel();
            materialLabel21 = new MaterialLabel();
            materialLabel17 = new MaterialLabel();
            materialLabel16 = new MaterialLabel();
            lblCheckOut = new MaterialLabel();
            lblCheckIn = new MaterialLabel();
            lblChildren = new MaterialLabel();
            lblAdults = new MaterialLabel();
            lblRooms = new MaterialLabel();
            materialLabel30 = new MaterialLabel();
            txtNotes = new MaterialMultiLineTextBox2();
            materialLabel28 = new MaterialLabel();
            materialLabel26 = new MaterialLabel();
            gbSummary = new GroupBox();
            lblPoints = new MaterialLabel();
            lblTotal = new MaterialLabel();
            materialLabel27 = new MaterialLabel();
            materialLabel25 = new MaterialLabel();
            btnConfirm = new MaterialButton();
            materialLabel20 = new MaterialLabel();
            materialLabel19 = new MaterialLabel();
            materialLabel18 = new MaterialLabel();
            materialLabel15 = new MaterialLabel();
            materialLabel14 = new MaterialLabel();
            lblAddUpdateUser = new Label();
            errorProvider1 = new ErrorProvider(components);
            tabControl1.SuspendLayout();
            tabDetails.SuspendLayout();
            pnlDetails.SuspendLayout();
            pnlRoom1.SuspendLayout();
            pnlRoom5.SuspendLayout();
            pnlRoom4.SuspendLayout();
            pnlRoom3.SuspendLayout();
            pnlRoom2.SuspendLayout();
            tabRooms.SuspendLayout();
            gbSelectedRooms.SuspendLayout();
            tabConfirm.SuspendLayout();
            pnlGuestCC.SuspendLayout();
            pnlGuestInfo.SuspendLayout();
            gbSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close;
            btnClose.Location = new Point(1105, 2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 6;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // tabControl1
            // 
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.Controls.Add(tabDetails);
            tabControl1.Controls.Add(tabRooms);
            tabControl1.Controls.Add(tabConfirm);
            tabControl1.Location = new Point(27, 52);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1084, 608);
            tabControl1.TabIndex = 7;
            tabControl1.Selecting += tabControl1_Selecting;
            // 
            // tabDetails
            // 
            tabDetails.BackColor = SystemColors.Control;
            tabDetails.Controls.Add(pnlDetails);
            tabDetails.Controls.Add(btnProceedDetails);
            tabDetails.Controls.Add(materialLabel3);
            tabDetails.Controls.Add(cbNumberOfRooms);
            tabDetails.Controls.Add(materialLabel2);
            tabDetails.Controls.Add(materialLabel1);
            tabDetails.Controls.Add(dtpCheckOut);
            tabDetails.Controls.Add(dtpCheckIn);
            tabDetails.Location = new Point(4, 27);
            tabDetails.Name = "tabDetails";
            tabDetails.Padding = new Padding(3);
            tabDetails.Size = new Size(1076, 577);
            tabDetails.TabIndex = 0;
            tabDetails.Text = "Details";
            // 
            // pnlDetails
            // 
            pnlDetails.Controls.Add(pnlRoom1);
            pnlDetails.Controls.Add(pnlRoom5);
            pnlDetails.Controls.Add(pnlRoom4);
            pnlDetails.Controls.Add(pnlRoom3);
            pnlDetails.Controls.Add(pnlRoom2);
            pnlDetails.Location = new Point(597, 229);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(474, 298);
            pnlDetails.TabIndex = 35;
            // 
            // pnlRoom1
            // 
            pnlRoom1.Controls.Add(txtRoom1Children);
            pnlRoom1.Controls.Add(txtRoom1Adults);
            pnlRoom1.Controls.Add(materialLabel9);
            pnlRoom1.Controls.Add(materialLabel4);
            pnlRoom1.Location = new Point(25, 28);
            pnlRoom1.Name = "pnlRoom1";
            pnlRoom1.Size = new Size(433, 47);
            pnlRoom1.TabIndex = 35;
            // 
            // txtRoom1Children
            // 
            txtRoom1Children.Location = new Point(369, 18);
            txtRoom1Children.Name = "txtRoom1Children";
            txtRoom1Children.Size = new Size(39, 23);
            txtRoom1Children.TabIndex = 21;
            txtRoom1Children.Text = "0";
            txtRoom1Children.Validated += txtRoomChildren_Validated;
            // 
            // txtRoom1Adults
            // 
            txtRoom1Adults.Location = new Point(128, 18);
            txtRoom1Adults.Multiline = true;
            txtRoom1Adults.Name = "txtRoom1Adults";
            txtRoom1Adults.Size = new Size(39, 23);
            txtRoom1Adults.TabIndex = 20;
            txtRoom1Adults.Tag = "1";
            txtRoom1Adults.Text = "1";
            txtRoom1Adults.Validated += txtRoomAdults_Validated;
            // 
            // materialLabel9
            // 
            materialLabel9.AutoSize = true;
            materialLabel9.Depth = 0;
            materialLabel9.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel9.Location = new Point(244, 22);
            materialLabel9.MouseState = MouseState.HOVER;
            materialLabel9.Name = "materialLabel9";
            materialLabel9.Size = new Size(63, 19);
            materialLabel9.TabIndex = 13;
            materialLabel9.Text = "Children:";
            // 
            // materialLabel4
            // 
            materialLabel4.AutoSize = true;
            materialLabel4.Depth = 0;
            materialLabel4.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel4.Location = new Point(12, 22);
            materialLabel4.MouseState = MouseState.HOVER;
            materialLabel4.Name = "materialLabel4";
            materialLabel4.Size = new Size(50, 19);
            materialLabel4.TabIndex = 7;
            materialLabel4.Text = "Adults:";
            // 
            // pnlRoom5
            // 
            pnlRoom5.Controls.Add(txtRoom5Children);
            pnlRoom5.Controls.Add(txtRoom5Adults);
            pnlRoom5.Controls.Add(materialLabel13);
            pnlRoom5.Controls.Add(materialLabel8);
            pnlRoom5.Location = new Point(16, 243);
            pnlRoom5.Name = "pnlRoom5";
            pnlRoom5.Size = new Size(453, 46);
            pnlRoom5.TabIndex = 34;
            pnlRoom5.Visible = false;
            // 
            // txtRoom5Children
            // 
            txtRoom5Children.Location = new Point(378, 11);
            txtRoom5Children.Name = "txtRoom5Children";
            txtRoom5Children.Size = new Size(39, 23);
            txtRoom5Children.TabIndex = 29;
            txtRoom5Children.Text = "0";
            txtRoom5Children.Validated += txtRoomChildren_Validated;
            // 
            // txtRoom5Adults
            // 
            txtRoom5Adults.Location = new Point(137, 11);
            txtRoom5Adults.Name = "txtRoom5Adults";
            txtRoom5Adults.Size = new Size(39, 23);
            txtRoom5Adults.TabIndex = 26;
            txtRoom5Adults.Tag = "1";
            txtRoom5Adults.Text = "1";
            txtRoom5Adults.Validated += txtRoomAdults_Validated;
            // 
            // materialLabel13
            // 
            materialLabel13.AutoSize = true;
            materialLabel13.Depth = 0;
            materialLabel13.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel13.Location = new Point(253, 15);
            materialLabel13.MouseState = MouseState.HOVER;
            materialLabel13.Name = "materialLabel13";
            materialLabel13.Size = new Size(63, 19);
            materialLabel13.TabIndex = 18;
            materialLabel13.Text = "Children:";
            // 
            // materialLabel8
            // 
            materialLabel8.AutoSize = true;
            materialLabel8.Depth = 0;
            materialLabel8.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel8.Location = new Point(21, 15);
            materialLabel8.MouseState = MouseState.HOVER;
            materialLabel8.Name = "materialLabel8";
            materialLabel8.Size = new Size(50, 19);
            materialLabel8.TabIndex = 12;
            materialLabel8.Text = "Adults:";
            // 
            // pnlRoom4
            // 
            pnlRoom4.Controls.Add(txtRoom4Children);
            pnlRoom4.Controls.Add(txtRoom4Adults);
            pnlRoom4.Controls.Add(materialLabel10);
            pnlRoom4.Controls.Add(materialLabel5);
            pnlRoom4.Location = new Point(22, 190);
            pnlRoom4.Name = "pnlRoom4";
            pnlRoom4.Size = new Size(443, 52);
            pnlRoom4.TabIndex = 33;
            pnlRoom4.Visible = false;
            // 
            // txtRoom4Children
            // 
            txtRoom4Children.Location = new Point(372, 14);
            txtRoom4Children.Name = "txtRoom4Children";
            txtRoom4Children.Size = new Size(39, 23);
            txtRoom4Children.TabIndex = 28;
            txtRoom4Children.Text = "0";
            txtRoom4Children.Validated += txtRoomChildren_Validated;
            // 
            // txtRoom4Adults
            // 
            txtRoom4Adults.Location = new Point(131, 12);
            txtRoom4Adults.Name = "txtRoom4Adults";
            txtRoom4Adults.Size = new Size(39, 23);
            txtRoom4Adults.TabIndex = 27;
            txtRoom4Adults.Tag = "1";
            txtRoom4Adults.Text = "1";
            txtRoom4Adults.Validated += txtRoomAdults_Validated;
            // 
            // materialLabel10
            // 
            materialLabel10.AutoSize = true;
            materialLabel10.Depth = 0;
            materialLabel10.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel10.Location = new Point(247, 16);
            materialLabel10.MouseState = MouseState.HOVER;
            materialLabel10.Name = "materialLabel10";
            materialLabel10.Size = new Size(63, 19);
            materialLabel10.TabIndex = 15;
            materialLabel10.Text = "Children:";
            // 
            // materialLabel5
            // 
            materialLabel5.AutoSize = true;
            materialLabel5.Depth = 0;
            materialLabel5.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel5.Location = new Point(15, 16);
            materialLabel5.MouseState = MouseState.HOVER;
            materialLabel5.Name = "materialLabel5";
            materialLabel5.Size = new Size(50, 19);
            materialLabel5.TabIndex = 8;
            materialLabel5.Text = "Adults:";
            // 
            // pnlRoom3
            // 
            pnlRoom3.Controls.Add(txtRoom3Adults);
            pnlRoom3.Controls.Add(txtRoom3Children);
            pnlRoom3.Controls.Add(materialLabel11);
            pnlRoom3.Controls.Add(materialLabel6);
            pnlRoom3.Location = new Point(17, 146);
            pnlRoom3.Name = "pnlRoom3";
            pnlRoom3.Size = new Size(449, 40);
            pnlRoom3.TabIndex = 32;
            pnlRoom3.Visible = false;
            // 
            // txtRoom3Adults
            // 
            txtRoom3Adults.Location = new Point(136, 4);
            txtRoom3Adults.Name = "txtRoom3Adults";
            txtRoom3Adults.Size = new Size(39, 23);
            txtRoom3Adults.TabIndex = 23;
            txtRoom3Adults.Tag = "1";
            txtRoom3Adults.Text = "1";
            txtRoom3Adults.Validated += txtRoomAdults_Validated;
            // 
            // txtRoom3Children
            // 
            txtRoom3Children.Location = new Point(377, 6);
            txtRoom3Children.Name = "txtRoom3Children";
            txtRoom3Children.Size = new Size(39, 23);
            txtRoom3Children.TabIndex = 22;
            txtRoom3Children.Text = "0";
            txtRoom3Children.Validated += txtRoomChildren_Validated;
            // 
            // materialLabel11
            // 
            materialLabel11.AutoSize = true;
            materialLabel11.Depth = 0;
            materialLabel11.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel11.Location = new Point(252, 8);
            materialLabel11.MouseState = MouseState.HOVER;
            materialLabel11.Name = "materialLabel11";
            materialLabel11.Size = new Size(63, 19);
            materialLabel11.TabIndex = 16;
            materialLabel11.Text = "Children:";
            // 
            // materialLabel6
            // 
            materialLabel6.AutoSize = true;
            materialLabel6.Depth = 0;
            materialLabel6.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel6.Location = new Point(20, 8);
            materialLabel6.MouseState = MouseState.HOVER;
            materialLabel6.Name = "materialLabel6";
            materialLabel6.Size = new Size(50, 19);
            materialLabel6.TabIndex = 9;
            materialLabel6.Text = "Adults:";
            // 
            // pnlRoom2
            // 
            pnlRoom2.Controls.Add(txtRoom2Adults);
            pnlRoom2.Controls.Add(txtRoom2Children);
            pnlRoom2.Controls.Add(materialLabel12);
            pnlRoom2.Controls.Add(materialLabel7);
            pnlRoom2.Location = new Point(19, 76);
            pnlRoom2.Name = "pnlRoom2";
            pnlRoom2.Size = new Size(448, 67);
            pnlRoom2.TabIndex = 31;
            pnlRoom2.Visible = false;
            // 
            // txtRoom2Adults
            // 
            txtRoom2Adults.Location = new Point(134, 24);
            txtRoom2Adults.Name = "txtRoom2Adults";
            txtRoom2Adults.Size = new Size(39, 23);
            txtRoom2Adults.TabIndex = 25;
            txtRoom2Adults.Tag = "1";
            txtRoom2Adults.Text = "1";
            txtRoom2Adults.Validated += txtRoomAdults_Validated;
            // 
            // txtRoom2Children
            // 
            txtRoom2Children.Location = new Point(375, 24);
            txtRoom2Children.Name = "txtRoom2Children";
            txtRoom2Children.Size = new Size(39, 23);
            txtRoom2Children.TabIndex = 24;
            txtRoom2Children.Text = "0";
            txtRoom2Children.Validated += txtRoomChildren_Validated;
            // 
            // materialLabel12
            // 
            materialLabel12.AutoSize = true;
            materialLabel12.Depth = 0;
            materialLabel12.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel12.Location = new Point(250, 26);
            materialLabel12.MouseState = MouseState.HOVER;
            materialLabel12.Name = "materialLabel12";
            materialLabel12.Size = new Size(63, 19);
            materialLabel12.TabIndex = 17;
            materialLabel12.Text = "Children:";
            // 
            // materialLabel7
            // 
            materialLabel7.AutoSize = true;
            materialLabel7.Depth = 0;
            materialLabel7.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel7.Location = new Point(18, 26);
            materialLabel7.MouseState = MouseState.HOVER;
            materialLabel7.Name = "materialLabel7";
            materialLabel7.Size = new Size(50, 19);
            materialLabel7.TabIndex = 10;
            materialLabel7.Text = "Adults:";
            // 
            // btnProceedDetails
            // 
            btnProceedDetails.AutoSize = false;
            btnProceedDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnProceedDetails.Density = MaterialButton.MaterialButtonDensity.Default;
            btnProceedDetails.Depth = 0;
            btnProceedDetails.HighEmphasis = true;
            btnProceedDetails.Icon = null;
            btnProceedDetails.ImageAlign = ContentAlignment.MiddleLeft;
            btnProceedDetails.Location = new Point(830, 535);
            btnProceedDetails.Margin = new Padding(4, 6, 4, 6);
            btnProceedDetails.MouseState = MouseState.HOVER;
            btnProceedDetails.Name = "btnProceedDetails";
            btnProceedDetails.NoAccentTextColor = Color.Empty;
            btnProceedDetails.Size = new Size(239, 36);
            btnProceedDetails.TabIndex = 30;
            btnProceedDetails.Text = "Proceed";
            btnProceedDetails.Type = MaterialButton.MaterialButtonType.Contained;
            btnProceedDetails.UseAccentColor = false;
            btnProceedDetails.UseVisualStyleBackColor = true;
            btnProceedDetails.Click += btnProceedDetails_Click;
            // 
            // materialLabel3
            // 
            materialLabel3.AutoSize = true;
            materialLabel3.Depth = 0;
            materialLabel3.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel3.Location = new Point(175, 297);
            materialLabel3.MouseState = MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(55, 19);
            materialLabel3.TabIndex = 6;
            materialLabel3.Text = "Rooms:";
            // 
            // cbNumberOfRooms
            // 
            cbNumberOfRooms.AutoResize = false;
            cbNumberOfRooms.BackColor = Color.FromArgb(255, 255, 255);
            cbNumberOfRooms.Depth = 0;
            cbNumberOfRooms.DrawMode = DrawMode.OwnerDrawVariable;
            cbNumberOfRooms.DropDownHeight = 174;
            cbNumberOfRooms.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNumberOfRooms.DropDownWidth = 121;
            cbNumberOfRooms.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbNumberOfRooms.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbNumberOfRooms.FormattingEnabled = true;
            cbNumberOfRooms.IntegralHeight = false;
            cbNumberOfRooms.ItemHeight = 43;
            cbNumberOfRooms.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            cbNumberOfRooms.Location = new Point(276, 279);
            cbNumberOfRooms.MaxDropDownItems = 4;
            cbNumberOfRooms.MouseState = MouseState.OUT;
            cbNumberOfRooms.Name = "cbNumberOfRooms";
            cbNumberOfRooms.Size = new Size(121, 49);
            cbNumberOfRooms.StartIndex = 0;
            cbNumberOfRooms.TabIndex = 5;
            cbNumberOfRooms.SelectedIndexChanged += cbNumberOfRooms_SelectedIndexChanged;
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(635, 107);
            materialLabel2.MouseState = MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(75, 19);
            materialLabel2.TabIndex = 4;
            materialLabel2.Text = "Check out:";
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(175, 108);
            materialLabel1.MouseState = MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(65, 19);
            materialLabel1.TabIndex = 3;
            materialLabel1.Text = "Check in:";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new Point(751, 105);
            dtpCheckOut.MinDate = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(130, 23);
            dtpCheckOut.TabIndex = 1;
            dtpCheckOut.Value = new DateTime(2026, 1, 30, 15, 35, 27, 0);
            dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new Point(276, 107);
            dtpCheckIn.MinDate = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(130, 23);
            dtpCheckIn.TabIndex = 0;
            dtpCheckIn.Value = new DateTime(2026, 1, 30, 15, 35, 27, 0);
            dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;
            // 
            // tabRooms
            // 
            tabRooms.BackColor = SystemColors.Control;
            tabRooms.Controls.Add(flpRooms);
            tabRooms.Controls.Add(gbSelectedRooms);
            tabRooms.Controls.Add(btnProceedRooms);
            tabRooms.Location = new Point(4, 27);
            tabRooms.Name = "tabRooms";
            tabRooms.Padding = new Padding(3);
            tabRooms.Size = new Size(1076, 577);
            tabRooms.TabIndex = 1;
            tabRooms.Text = "Rooms";
            // 
            // flpRooms
            // 
            flpRooms.AutoScroll = true;
            flpRooms.Location = new Point(6, 6);
            flpRooms.Name = "flpRooms";
            flpRooms.Size = new Size(1064, 470);
            flpRooms.TabIndex = 5;
            // 
            // gbSelectedRooms
            // 
            gbSelectedRooms.Controls.Add(pnlRequestedRooms);
            gbSelectedRooms.Controls.Add(lblTotalPoints);
            gbSelectedRooms.Controls.Add(label3);
            gbSelectedRooms.Controls.Add(lblTotalPrice);
            gbSelectedRooms.Controls.Add(lblRoomsRequired);
            gbSelectedRooms.Controls.Add(label2);
            gbSelectedRooms.Controls.Add(label1);
            gbSelectedRooms.Controls.Add(lblSelectedRooms);
            gbSelectedRooms.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbSelectedRooms.Location = new Point(6, 492);
            gbSelectedRooms.Name = "gbSelectedRooms";
            gbSelectedRooms.Size = new Size(805, 82);
            gbSelectedRooms.TabIndex = 32;
            gbSelectedRooms.TabStop = false;
            gbSelectedRooms.Text = "Selected Rooms";
            // 
            // pnlRequestedRooms
            // 
            pnlRequestedRooms.Location = new Point(153, 45);
            pnlRequestedRooms.Name = "pnlRequestedRooms";
            pnlRequestedRooms.Size = new Size(255, 35);
            pnlRequestedRooms.TabIndex = 12;
            // 
            // lblTotalPoints
            // 
            lblTotalPoints.AutoSize = true;
            lblTotalPoints.Location = new Point(542, 57);
            lblTotalPoints.Name = "lblTotalPoints";
            lblTotalPoints.Size = new Size(14, 15);
            lblTotalPoints.TabIndex = 6;
            lblTotalPoints.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(447, 57);
            label3.Name = "label3";
            label3.Size = new Size(77, 15);
            label3.TabIndex = 5;
            label3.Text = "Total Points:";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Location = new Point(694, 57);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(14, 15);
            lblTotalPrice.TabIndex = 4;
            lblTotalPrice.Text = "0";
            // 
            // lblRoomsRequired
            // 
            lblRoomsRequired.AutoSize = true;
            lblRoomsRequired.Location = new Point(115, 57);
            lblRoomsRequired.Name = "lblRoomsRequired";
            lblRoomsRequired.Size = new Size(14, 15);
            lblRoomsRequired.TabIndex = 3;
            lblRoomsRequired.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(605, 57);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 2;
            label2.Text = "Total Price:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 57);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 1;
            label1.Text = "Rooms Required:";
            // 
            // lblSelectedRooms
            // 
            lblSelectedRooms.AutoSize = true;
            lblSelectedRooms.Location = new Point(6, 24);
            lblSelectedRooms.Name = "lblSelectedRooms";
            lblSelectedRooms.Size = new Size(0, 15);
            lblSelectedRooms.TabIndex = 0;
            // 
            // btnProceedRooms
            // 
            btnProceedRooms.AutoSize = false;
            btnProceedRooms.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnProceedRooms.Density = MaterialButton.MaterialButtonDensity.Default;
            btnProceedRooms.Depth = 0;
            btnProceedRooms.Enabled = false;
            btnProceedRooms.HighEmphasis = true;
            btnProceedRooms.Icon = null;
            btnProceedRooms.ImageAlign = ContentAlignment.MiddleLeft;
            btnProceedRooms.Location = new Point(830, 538);
            btnProceedRooms.Margin = new Padding(4, 6, 4, 6);
            btnProceedRooms.MouseState = MouseState.HOVER;
            btnProceedRooms.Name = "btnProceedRooms";
            btnProceedRooms.NoAccentTextColor = Color.Empty;
            btnProceedRooms.Size = new Size(239, 36);
            btnProceedRooms.TabIndex = 31;
            btnProceedRooms.Text = "Proceed";
            btnProceedRooms.Type = MaterialButton.MaterialButtonType.Contained;
            btnProceedRooms.UseAccentColor = false;
            btnProceedRooms.UseVisualStyleBackColor = true;
            btnProceedRooms.Click += btnProceedRooms_Click;
            // 
            // tabConfirm
            // 
            tabConfirm.BackColor = SystemColors.Control;
            tabConfirm.Controls.Add(pnlGuestCC);
            tabConfirm.Controls.Add(pnlGuestInfo);
            tabConfirm.Controls.Add(lblCheckOut);
            tabConfirm.Controls.Add(lblCheckIn);
            tabConfirm.Controls.Add(lblChildren);
            tabConfirm.Controls.Add(lblAdults);
            tabConfirm.Controls.Add(lblRooms);
            tabConfirm.Controls.Add(materialLabel30);
            tabConfirm.Controls.Add(txtNotes);
            tabConfirm.Controls.Add(materialLabel28);
            tabConfirm.Controls.Add(materialLabel26);
            tabConfirm.Controls.Add(gbSummary);
            tabConfirm.Controls.Add(btnConfirm);
            tabConfirm.Controls.Add(materialLabel20);
            tabConfirm.Controls.Add(materialLabel19);
            tabConfirm.Controls.Add(materialLabel18);
            tabConfirm.Controls.Add(materialLabel15);
            tabConfirm.Controls.Add(materialLabel14);
            tabConfirm.Location = new Point(4, 27);
            tabConfirm.Name = "tabConfirm";
            tabConfirm.Size = new Size(1076, 577);
            tabConfirm.TabIndex = 2;
            tabConfirm.Text = "Confirm";
            // 
            // pnlGuestCC
            // 
            pnlGuestCC.Controls.Add(materialLabel32);
            pnlGuestCC.Controls.Add(txtExpiryMonth);
            pnlGuestCC.Controls.Add(materialLabel31);
            pnlGuestCC.Controls.Add(materialLabel29);
            pnlGuestCC.Controls.Add(txtCVV);
            pnlGuestCC.Controls.Add(txtExpiryYear);
            pnlGuestCC.Controls.Add(txtCreditCard);
            pnlGuestCC.Location = new Point(191, 288);
            pnlGuestCC.Name = "pnlGuestCC";
            pnlGuestCC.Size = new Size(486, 139);
            pnlGuestCC.TabIndex = 57;
            // 
            // materialLabel32
            // 
            materialLabel32.AutoSize = true;
            materialLabel32.Depth = 0;
            materialLabel32.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel32.Location = new Point(120, 96);
            materialLabel32.MouseState = MouseState.HOVER;
            materialLabel32.Name = "materialLabel32";
            materialLabel32.Size = new Size(19, 19);
            materialLabel32.TabIndex = 45;
            materialLabel32.Text = "M:";
            // 
            // txtExpiryMonth
            // 
            txtExpiryMonth.AnimateReadOnly = false;
            txtExpiryMonth.BackgroundImageLayout = ImageLayout.None;
            txtExpiryMonth.CharacterCasing = CharacterCasing.Normal;
            txtExpiryMonth.Depth = 0;
            txtExpiryMonth.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtExpiryMonth.HideSelection = true;
            txtExpiryMonth.LeadingIcon = Properties.Resources.calendar32;
            txtExpiryMonth.Location = new Point(148, 82);
            txtExpiryMonth.MaxLength = 2;
            txtExpiryMonth.MouseState = MouseState.OUT;
            txtExpiryMonth.Name = "txtExpiryMonth";
            txtExpiryMonth.PasswordChar = '\0';
            txtExpiryMonth.PrefixSuffixText = null;
            txtExpiryMonth.ReadOnly = false;
            txtExpiryMonth.RightToLeft = RightToLeft.No;
            txtExpiryMonth.SelectedText = "";
            txtExpiryMonth.SelectionLength = 0;
            txtExpiryMonth.SelectionStart = 0;
            txtExpiryMonth.ShortcutsEnabled = true;
            txtExpiryMonth.Size = new Size(76, 48);
            txtExpiryMonth.TabIndex = 44;
            txtExpiryMonth.TabStop = false;
            txtExpiryMonth.TextAlign = HorizontalAlignment.Left;
            txtExpiryMonth.TrailingIcon = null;
            txtExpiryMonth.UseSystemPasswordChar = false;
            txtExpiryMonth.KeyPress += txtExpiryMonth_KeyPress;
            txtExpiryMonth.Validated += txtExpiryMonth_Validated;
            txtExpiryMonth.Validating += _ValidateEmptyTextBox;
            // 
            // materialLabel31
            // 
            materialLabel31.AutoSize = true;
            materialLabel31.Depth = 0;
            materialLabel31.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel31.Location = new Point(7, 96);
            materialLabel31.MouseState = MouseState.HOVER;
            materialLabel31.Name = "materialLabel31";
            materialLabel31.Size = new Size(15, 19);
            materialLabel31.TabIndex = 43;
            materialLabel31.Text = "Y:";
            // 
            // materialLabel29
            // 
            materialLabel29.AutoSize = true;
            materialLabel29.Depth = 0;
            materialLabel29.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel29.Location = new Point(230, 96);
            materialLabel29.MouseState = MouseState.HOVER;
            materialLabel29.Name = "materialLabel29";
            materialLabel29.Size = new Size(35, 19);
            materialLabel29.TabIndex = 42;
            materialLabel29.Text = "CVV:";
            // 
            // txtCVV
            // 
            txtCVV.AnimateReadOnly = false;
            txtCVV.BackgroundImageLayout = ImageLayout.None;
            txtCVV.CharacterCasing = CharacterCasing.Normal;
            txtCVV.Depth = 0;
            txtCVV.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCVV.HideSelection = true;
            txtCVV.LeadingIcon = Properties.Resources.creditcardcvv;
            txtCVV.Location = new Point(294, 82);
            txtCVV.MaxLength = 4;
            txtCVV.MouseState = MouseState.OUT;
            txtCVV.Name = "txtCVV";
            txtCVV.PasswordChar = '\0';
            txtCVV.PrefixSuffixText = null;
            txtCVV.ReadOnly = false;
            txtCVV.RightToLeft = RightToLeft.No;
            txtCVV.SelectedText = "";
            txtCVV.SelectionLength = 0;
            txtCVV.SelectionStart = 0;
            txtCVV.ShortcutsEnabled = true;
            txtCVV.Size = new Size(132, 48);
            txtCVV.TabIndex = 40;
            txtCVV.TabStop = false;
            txtCVV.TextAlign = HorizontalAlignment.Left;
            txtCVV.TrailingIcon = null;
            txtCVV.UseSystemPasswordChar = false;
            txtCVV.KeyPress += txtCVV_KeyPress;
            txtCVV.Validated += txtCVV_Validated;
            txtCVV.Validating += _ValidateEmptyTextBox;
            // 
            // txtExpiryYear
            // 
            txtExpiryYear.AnimateReadOnly = false;
            txtExpiryYear.BackgroundImageLayout = ImageLayout.None;
            txtExpiryYear.CharacterCasing = CharacterCasing.Normal;
            txtExpiryYear.Depth = 0;
            txtExpiryYear.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtExpiryYear.HideSelection = true;
            txtExpiryYear.LeadingIcon = Properties.Resources.calendar32;
            txtExpiryYear.Location = new Point(32, 82);
            txtExpiryYear.MaxLength = 2;
            txtExpiryYear.MouseState = MouseState.OUT;
            txtExpiryYear.Name = "txtExpiryYear";
            txtExpiryYear.PasswordChar = '\0';
            txtExpiryYear.PrefixSuffixText = null;
            txtExpiryYear.ReadOnly = false;
            txtExpiryYear.RightToLeft = RightToLeft.No;
            txtExpiryYear.SelectedText = "";
            txtExpiryYear.SelectionLength = 0;
            txtExpiryYear.SelectionStart = 0;
            txtExpiryYear.ShortcutsEnabled = true;
            txtExpiryYear.Size = new Size(76, 48);
            txtExpiryYear.TabIndex = 38;
            txtExpiryYear.TabStop = false;
            txtExpiryYear.TextAlign = HorizontalAlignment.Left;
            txtExpiryYear.TrailingIcon = null;
            txtExpiryYear.UseSystemPasswordChar = false;
            txtExpiryYear.KeyPress += txtExpiryYear_KeyPress;
            txtExpiryYear.Validated += txtExpiryYear_Validated;
            txtExpiryYear.Validating += _ValidateEmptyTextBox;
            // 
            // txtCreditCard
            // 
            txtCreditCard.AnimateReadOnly = false;
            txtCreditCard.BackgroundImageLayout = ImageLayout.None;
            txtCreditCard.CharacterCasing = CharacterCasing.Normal;
            txtCreditCard.Depth = 0;
            txtCreditCard.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCreditCard.HideSelection = true;
            txtCreditCard.LeadingIcon = Properties.Resources.creditcard32;
            txtCreditCard.Location = new Point(29, 4);
            txtCreditCard.MaxLength = 19;
            txtCreditCard.MouseState = MouseState.OUT;
            txtCreditCard.Name = "txtCreditCard";
            txtCreditCard.PasswordChar = '\0';
            txtCreditCard.PrefixSuffixText = null;
            txtCreditCard.ReadOnly = false;
            txtCreditCard.RightToLeft = RightToLeft.No;
            txtCreditCard.SelectedText = "";
            txtCreditCard.SelectionLength = 0;
            txtCreditCard.SelectionStart = 0;
            txtCreditCard.ShortcutsEnabled = true;
            txtCreditCard.Size = new Size(410, 48);
            txtCreditCard.TabIndex = 37;
            txtCreditCard.TabStop = false;
            txtCreditCard.TextAlign = HorizontalAlignment.Left;
            txtCreditCard.TrailingIcon = null;
            txtCreditCard.UseSystemPasswordChar = false;
            txtCreditCard.KeyPress += txtCreditCard_KeyPress;
            txtCreditCard.Validated += txtCreditCard_Validated;
            txtCreditCard.Validating += _ValidateEmptyTextBox;
            // 
            // pnlGuestInfo
            // 
            pnlGuestInfo.Controls.Add(txtAddress);
            pnlGuestInfo.Controls.Add(txtEmail);
            pnlGuestInfo.Controls.Add(txtPhoneNumber);
            pnlGuestInfo.Controls.Add(txtLastName);
            pnlGuestInfo.Controls.Add(txtFirstName);
            pnlGuestInfo.Controls.Add(materialLabel24);
            pnlGuestInfo.Controls.Add(cbCountry);
            pnlGuestInfo.Controls.Add(materialLabel23);
            pnlGuestInfo.Controls.Add(materialLabel22);
            pnlGuestInfo.Controls.Add(materialLabel21);
            pnlGuestInfo.Controls.Add(materialLabel17);
            pnlGuestInfo.Controls.Add(materialLabel16);
            pnlGuestInfo.Location = new Point(16, 53);
            pnlGuestInfo.Name = "pnlGuestInfo";
            pnlGuestInfo.Size = new Size(993, 229);
            pnlGuestInfo.TabIndex = 56;
            // 
            // txtAddress
            // 
            txtAddress.AnimateReadOnly = false;
            txtAddress.BackgroundImageLayout = ImageLayout.None;
            txtAddress.CharacterCasing = CharacterCasing.Normal;
            txtAddress.Depth = 0;
            txtAddress.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtAddress.HideSelection = true;
            txtAddress.LeadingIcon = Properties.Resources.address32;
            txtAddress.Location = new Point(695, 159);
            txtAddress.MaxLength = 32767;
            txtAddress.MouseState = MouseState.OUT;
            txtAddress.Name = "txtAddress";
            txtAddress.PasswordChar = '\0';
            txtAddress.PrefixSuffixText = null;
            txtAddress.ReadOnly = false;
            txtAddress.RightToLeft = RightToLeft.No;
            txtAddress.SelectedText = "";
            txtAddress.SelectionLength = 0;
            txtAddress.SelectionStart = 0;
            txtAddress.ShortcutsEnabled = true;
            txtAddress.Size = new Size(278, 48);
            txtAddress.TabIndex = 55;
            txtAddress.TabStop = false;
            txtAddress.TextAlign = HorizontalAlignment.Left;
            txtAddress.TrailingIcon = null;
            txtAddress.UseSystemPasswordChar = false;
            // 
            // txtEmail
            // 
            txtEmail.AnimateReadOnly = false;
            txtEmail.BackgroundImageLayout = ImageLayout.None;
            txtEmail.CharacterCasing = CharacterCasing.Normal;
            txtEmail.Depth = 0;
            txtEmail.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEmail.HideSelection = true;
            txtEmail.LeadingIcon = Properties.Resources.email32;
            txtEmail.Location = new Point(204, 86);
            txtEmail.MaxLength = 32767;
            txtEmail.MouseState = MouseState.OUT;
            txtEmail.Name = "txtEmail";
            txtEmail.PasswordChar = '\0';
            txtEmail.PrefixSuffixText = null;
            txtEmail.ReadOnly = false;
            txtEmail.RightToLeft = RightToLeft.No;
            txtEmail.SelectedText = "";
            txtEmail.SelectionLength = 0;
            txtEmail.SelectionStart = 0;
            txtEmail.ShortcutsEnabled = true;
            txtEmail.Size = new Size(278, 48);
            txtEmail.TabIndex = 54;
            txtEmail.TabStop = false;
            txtEmail.TextAlign = HorizontalAlignment.Left;
            txtEmail.TrailingIcon = null;
            txtEmail.UseSystemPasswordChar = false;
            txtEmail.Validated += txtEmail_Validated;
            txtEmail.Validating += _ValidateEmptyTextBox;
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
            txtPhoneNumber.Location = new Point(695, 86);
            txtPhoneNumber.MaxLength = 32767;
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
            txtPhoneNumber.Size = new Size(278, 48);
            txtPhoneNumber.TabIndex = 52;
            txtPhoneNumber.TabStop = false;
            txtPhoneNumber.TextAlign = HorizontalAlignment.Left;
            txtPhoneNumber.TrailingIcon = null;
            txtPhoneNumber.UseSystemPasswordChar = false;
            txtPhoneNumber.Validating += _ValidateEmptyTextBox;
            // 
            // txtLastName
            // 
            txtLastName.AnimateReadOnly = false;
            txtLastName.BackgroundImageLayout = ImageLayout.None;
            txtLastName.CharacterCasing = CharacterCasing.Normal;
            txtLastName.Depth = 0;
            txtLastName.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtLastName.HideSelection = true;
            txtLastName.LeadingIcon = Properties.Resources.User_32;
            txtLastName.Location = new Point(695, 21);
            txtLastName.MaxLength = 32767;
            txtLastName.MouseState = MouseState.OUT;
            txtLastName.Name = "txtLastName";
            txtLastName.PasswordChar = '\0';
            txtLastName.PrefixSuffixText = null;
            txtLastName.ReadOnly = false;
            txtLastName.RightToLeft = RightToLeft.No;
            txtLastName.SelectedText = "";
            txtLastName.SelectionLength = 0;
            txtLastName.SelectionStart = 0;
            txtLastName.ShortcutsEnabled = true;
            txtLastName.Size = new Size(278, 48);
            txtLastName.TabIndex = 51;
            txtLastName.TabStop = false;
            txtLastName.TextAlign = HorizontalAlignment.Left;
            txtLastName.TrailingIcon = null;
            txtLastName.UseSystemPasswordChar = false;
            txtLastName.Validating += _ValidateEmptyTextBox;
            // 
            // txtFirstName
            // 
            txtFirstName.AnimateReadOnly = false;
            txtFirstName.BackgroundImageLayout = ImageLayout.None;
            txtFirstName.CharacterCasing = CharacterCasing.Normal;
            txtFirstName.Depth = 0;
            txtFirstName.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtFirstName.HideSelection = true;
            txtFirstName.LeadingIcon = Properties.Resources.User_32;
            txtFirstName.Location = new Point(204, 21);
            txtFirstName.MaxLength = 32767;
            txtFirstName.MouseState = MouseState.OUT;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PasswordChar = '\0';
            txtFirstName.PrefixSuffixText = null;
            txtFirstName.ReadOnly = false;
            txtFirstName.RightToLeft = RightToLeft.No;
            txtFirstName.SelectedText = "";
            txtFirstName.SelectionLength = 0;
            txtFirstName.SelectionStart = 0;
            txtFirstName.ShortcutsEnabled = true;
            txtFirstName.Size = new Size(278, 48);
            txtFirstName.TabIndex = 50;
            txtFirstName.TabStop = false;
            txtFirstName.TextAlign = HorizontalAlignment.Left;
            txtFirstName.TrailingIcon = null;
            txtFirstName.UseSystemPasswordChar = false;
            txtFirstName.Validating += _ValidateEmptyTextBox;
            // 
            // materialLabel24
            // 
            materialLabel24.AutoSize = true;
            materialLabel24.Depth = 0;
            materialLabel24.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel24.Location = new Point(97, 172);
            materialLabel24.MouseState = MouseState.HOVER;
            materialLabel24.Name = "materialLabel24";
            materialLabel24.Size = new Size(60, 19);
            materialLabel24.TabIndex = 19;
            materialLabel24.Text = "Country:";
            // 
            // cbCountry
            // 
            cbCountry.AutoResize = false;
            cbCountry.BackColor = Color.FromArgb(255, 255, 255);
            cbCountry.Depth = 0;
            cbCountry.DrawMode = DrawMode.OwnerDrawVariable;
            cbCountry.DropDownHeight = 174;
            cbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCountry.DropDownWidth = 121;
            cbCountry.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbCountry.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbCountry.FormattingEnabled = true;
            cbCountry.IntegralHeight = false;
            cbCountry.ItemHeight = 43;
            cbCountry.Location = new Point(204, 159);
            cbCountry.MaxDropDownItems = 4;
            cbCountry.MouseState = MouseState.OUT;
            cbCountry.Name = "cbCountry";
            cbCountry.Size = new Size(199, 49);
            cbCountry.StartIndex = 0;
            cbCountry.TabIndex = 18;
            // 
            // materialLabel23
            // 
            materialLabel23.AutoSize = true;
            materialLabel23.Depth = 0;
            materialLabel23.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel23.Location = new Point(558, 102);
            materialLabel23.MouseState = MouseState.HOVER;
            materialLabel23.Name = "materialLabel23";
            materialLabel23.Size = new Size(110, 19);
            materialLabel23.TabIndex = 13;
            materialLabel23.Text = "Phone Number:";
            // 
            // materialLabel22
            // 
            materialLabel22.AutoSize = true;
            materialLabel22.Depth = 0;
            materialLabel22.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel22.Location = new Point(606, 172);
            materialLabel22.MouseState = MouseState.HOVER;
            materialLabel22.Name = "materialLabel22";
            materialLabel22.Size = new Size(62, 19);
            materialLabel22.TabIndex = 12;
            materialLabel22.Text = "Address:";
            // 
            // materialLabel21
            // 
            materialLabel21.AutoSize = true;
            materialLabel21.Depth = 0;
            materialLabel21.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel21.Location = new Point(112, 102);
            materialLabel21.MouseState = MouseState.HOVER;
            materialLabel21.Name = "materialLabel21";
            materialLabel21.Size = new Size(45, 19);
            materialLabel21.TabIndex = 11;
            materialLabel21.Text = "Email:";
            // 
            // materialLabel17
            // 
            materialLabel17.AutoSize = true;
            materialLabel17.Depth = 0;
            materialLabel17.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel17.Location = new Point(586, 33);
            materialLabel17.MouseState = MouseState.HOVER;
            materialLabel17.Name = "materialLabel17";
            materialLabel17.Size = new Size(82, 19);
            materialLabel17.TabIndex = 7;
            materialLabel17.Text = "Last Name:";
            // 
            // materialLabel16
            // 
            materialLabel16.AutoSize = true;
            materialLabel16.Depth = 0;
            materialLabel16.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel16.Location = new Point(75, 33);
            materialLabel16.MouseState = MouseState.HOVER;
            materialLabel16.Name = "materialLabel16";
            materialLabel16.Size = new Size(82, 19);
            materialLabel16.TabIndex = 6;
            materialLabel16.Text = "First Name:";
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Depth = 0;
            lblCheckOut.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblCheckOut.Location = new Point(981, 22);
            lblCheckOut.MouseState = MouseState.HOVER;
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(17, 19);
            lblCheckOut.TabIndex = 49;
            lblCheckOut.Text = "??";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Depth = 0;
            lblCheckIn.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblCheckIn.Location = new Point(749, 22);
            lblCheckIn.MouseState = MouseState.HOVER;
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(17, 19);
            lblCheckIn.TabIndex = 48;
            lblCheckIn.Text = "??";
            // 
            // lblChildren
            // 
            lblChildren.AutoSize = true;
            lblChildren.Depth = 0;
            lblChildren.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblChildren.Location = new Point(528, 22);
            lblChildren.MouseState = MouseState.HOVER;
            lblChildren.Name = "lblChildren";
            lblChildren.Size = new Size(17, 19);
            lblChildren.TabIndex = 47;
            lblChildren.Text = "??";
            // 
            // lblAdults
            // 
            lblAdults.AutoSize = true;
            lblAdults.Depth = 0;
            lblAdults.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAdults.Location = new Point(322, 22);
            lblAdults.MouseState = MouseState.HOVER;
            lblAdults.Name = "lblAdults";
            lblAdults.Size = new Size(17, 19);
            lblAdults.TabIndex = 46;
            lblAdults.Text = "??";
            // 
            // lblRooms
            // 
            lblRooms.AutoSize = true;
            lblRooms.Depth = 0;
            lblRooms.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblRooms.Location = new Point(113, 22);
            lblRooms.MouseState = MouseState.HOVER;
            lblRooms.Name = "lblRooms";
            lblRooms.Size = new Size(17, 19);
            lblRooms.TabIndex = 45;
            lblRooms.Text = "??";
            // 
            // materialLabel30
            // 
            materialLabel30.AutoSize = true;
            materialLabel30.Depth = 0;
            materialLabel30.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel30.Location = new Point(127, 495);
            materialLabel30.MouseState = MouseState.HOVER;
            materialLabel30.Name = "materialLabel30";
            materialLabel30.Size = new Size(46, 19);
            materialLabel30.TabIndex = 44;
            materialLabel30.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.AnimateReadOnly = false;
            txtNotes.BackgroundImageLayout = ImageLayout.None;
            txtNotes.CharacterCasing = CharacterCasing.Normal;
            txtNotes.Depth = 0;
            txtNotes.HideSelection = true;
            txtNotes.Location = new Point(220, 451);
            txtNotes.MaxLength = 250;
            txtNotes.MouseState = MouseState.OUT;
            txtNotes.Name = "txtNotes";
            txtNotes.PasswordChar = '\0';
            txtNotes.ReadOnly = false;
            txtNotes.ScrollBars = ScrollBars.None;
            txtNotes.SelectedText = "";
            txtNotes.SelectionLength = 0;
            txtNotes.SelectionStart = 0;
            txtNotes.ShortcutsEnabled = true;
            txtNotes.Size = new Size(489, 120);
            txtNotes.TabIndex = 43;
            txtNotes.TabStop = false;
            txtNotes.TextAlign = HorizontalAlignment.Left;
            txtNotes.UseSystemPasswordChar = false;
            // 
            // materialLabel28
            // 
            materialLabel28.AutoSize = true;
            materialLabel28.Depth = 0;
            materialLabel28.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel28.Location = new Point(88, 384);
            materialLabel28.MouseState = MouseState.HOVER;
            materialLabel28.Name = "materialLabel28";
            materialLabel28.Size = new Size(85, 19);
            materialLabel28.TabIndex = 41;
            materialLabel28.Text = "Expiry Date:";
            // 
            // materialLabel26
            // 
            materialLabel26.AutoSize = true;
            materialLabel26.Depth = 0;
            materialLabel26.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel26.Location = new Point(30, 306);
            materialLabel26.MouseState = MouseState.HOVER;
            materialLabel26.Name = "materialLabel26";
            materialLabel26.Size = new Size(143, 19);
            materialLabel26.TabIndex = 39;
            materialLabel26.Text = "Credit Card Number:";
            // 
            // gbSummary
            // 
            gbSummary.Controls.Add(lblPoints);
            gbSummary.Controls.Add(lblTotal);
            gbSummary.Controls.Add(materialLabel27);
            gbSummary.Controls.Add(materialLabel25);
            gbSummary.Font = new Font("Roboto", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbSummary.Location = new Point(830, 328);
            gbSummary.Name = "gbSummary";
            gbSummary.Size = new Size(239, 198);
            gbSummary.TabIndex = 35;
            gbSummary.TabStop = false;
            gbSummary.Text = "Summary:";
            // 
            // lblPoints
            // 
            lblPoints.AutoSize = true;
            lblPoints.Depth = 0;
            lblPoints.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPoints.Location = new Point(39, 155);
            lblPoints.MouseState = MouseState.HOVER;
            lblPoints.Name = "lblPoints";
            lblPoints.Size = new Size(10, 19);
            lblPoints.TabIndex = 40;
            lblPoints.Text = "0";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Depth = 0;
            lblTotal.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTotal.Location = new Point(39, 71);
            lblTotal.MouseState = MouseState.HOVER;
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(10, 19);
            lblTotal.TabIndex = 39;
            lblTotal.Text = "0";
            // 
            // materialLabel27
            // 
            materialLabel27.AutoSize = true;
            materialLabel27.Depth = 0;
            materialLabel27.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel27.Location = new Point(6, 114);
            materialLabel27.MouseState = MouseState.HOVER;
            materialLabel27.Name = "materialLabel27";
            materialLabel27.Size = new Size(89, 19);
            materialLabel27.TabIndex = 38;
            materialLabel27.Text = "Points Used:";
            // 
            // materialLabel25
            // 
            materialLabel25.AutoSize = true;
            materialLabel25.Depth = 0;
            materialLabel25.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel25.Location = new Point(6, 33);
            materialLabel25.MouseState = MouseState.HOVER;
            materialLabel25.Name = "materialLabel25";
            materialLabel25.Size = new Size(105, 19);
            materialLabel25.TabIndex = 36;
            materialLabel25.Text = "Total For Stay:";
            // 
            // btnConfirm
            // 
            btnConfirm.AutoSize = false;
            btnConfirm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnConfirm.Density = MaterialButton.MaterialButtonDensity.Default;
            btnConfirm.Depth = 0;
            btnConfirm.HighEmphasis = true;
            btnConfirm.Icon = null;
            btnConfirm.ImageAlign = ContentAlignment.MiddleLeft;
            btnConfirm.Location = new Point(830, 535);
            btnConfirm.Margin = new Padding(4, 6, 4, 6);
            btnConfirm.MouseState = MouseState.HOVER;
            btnConfirm.Name = "btnConfirm";
            btnConfirm.NoAccentTextColor = Color.Empty;
            btnConfirm.Size = new Size(239, 36);
            btnConfirm.TabIndex = 31;
            btnConfirm.Text = "Confirm";
            btnConfirm.Type = MaterialButton.MaterialButtonType.Contained;
            btnConfirm.UseAccentColor = false;
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // materialLabel20
            // 
            materialLabel20.AutoSize = true;
            materialLabel20.Depth = 0;
            materialLabel20.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel20.Location = new Point(16, 22);
            materialLabel20.MouseState = MouseState.HOVER;
            materialLabel20.Name = "materialLabel20";
            materialLabel20.Size = new Size(55, 19);
            materialLabel20.TabIndex = 10;
            materialLabel20.Text = "Rooms:";
            // 
            // materialLabel19
            // 
            materialLabel19.AutoSize = true;
            materialLabel19.Depth = 0;
            materialLabel19.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel19.Location = new Point(419, 22);
            materialLabel19.MouseState = MouseState.HOVER;
            materialLabel19.Name = "materialLabel19";
            materialLabel19.Size = new Size(63, 19);
            materialLabel19.TabIndex = 9;
            materialLabel19.Text = "Children:";
            // 
            // materialLabel18
            // 
            materialLabel18.AutoSize = true;
            materialLabel18.Depth = 0;
            materialLabel18.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel18.Location = new Point(220, 22);
            materialLabel18.MouseState = MouseState.HOVER;
            materialLabel18.Name = "materialLabel18";
            materialLabel18.Size = new Size(50, 19);
            materialLabel18.TabIndex = 8;
            materialLabel18.Text = "Adults:";
            // 
            // materialLabel15
            // 
            materialLabel15.AutoSize = true;
            materialLabel15.Depth = 0;
            materialLabel15.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel15.Location = new Point(845, 22);
            materialLabel15.MouseState = MouseState.HOVER;
            materialLabel15.Name = "materialLabel15";
            materialLabel15.Size = new Size(75, 19);
            materialLabel15.TabIndex = 5;
            materialLabel15.Text = "Check out:";
            // 
            // materialLabel14
            // 
            materialLabel14.AutoSize = true;
            materialLabel14.Depth = 0;
            materialLabel14.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel14.Location = new Point(631, 22);
            materialLabel14.MouseState = MouseState.HOVER;
            materialLabel14.Name = "materialLabel14";
            materialLabel14.Size = new Size(65, 19);
            materialLabel14.TabIndex = 4;
            materialLabel14.Text = "Check in:";
            // 
            // lblAddUpdateUser
            // 
            lblAddUpdateUser.AutoSize = true;
            lblAddUpdateUser.Font = new Font("Roboto Light", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddUpdateUser.Location = new Point(384, 10);
            lblAddUpdateUser.Name = "lblAddUpdateUser";
            lblAddUpdateUser.Size = new Size(331, 35);
            lblAddUpdateUser.TabIndex = 15;
            lblAddUpdateUser.Text = "Make a New Reservation";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmMakeaNewReservation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(1146, 680);
            Controls.Add(lblAddUpdateUser);
            Controls.Add(tabControl1);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmMakeaNewReservation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Make A New Reservation";
            tabControl1.ResumeLayout(false);
            tabDetails.ResumeLayout(false);
            tabDetails.PerformLayout();
            pnlDetails.ResumeLayout(false);
            pnlRoom1.ResumeLayout(false);
            pnlRoom1.PerformLayout();
            pnlRoom5.ResumeLayout(false);
            pnlRoom5.PerformLayout();
            pnlRoom4.ResumeLayout(false);
            pnlRoom4.PerformLayout();
            pnlRoom3.ResumeLayout(false);
            pnlRoom3.PerformLayout();
            pnlRoom2.ResumeLayout(false);
            pnlRoom2.PerformLayout();
            tabRooms.ResumeLayout(false);
            gbSelectedRooms.ResumeLayout(false);
            gbSelectedRooms.PerformLayout();
            tabConfirm.ResumeLayout(false);
            tabConfirm.PerformLayout();
            pnlGuestCC.ResumeLayout(false);
            pnlGuestCC.PerformLayout();
            pnlGuestInfo.ResumeLayout(false);
            pnlGuestInfo.PerformLayout();
            gbSummary.ResumeLayout(false);
            gbSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private TabControl tabControl1;
        private TabPage tabDetails;
        private TabPage tabRooms;
        private DateTimePicker dtpCheckIn;
        private Label lblAddUpdateUser;
        private DateTimePicker dtpCheckOut;
        private MaterialLabel materialLabel3;
        private MaterialComboBox cbNumberOfRooms;
        private MaterialLabel materialLabel2;
        private MaterialLabel materialLabel1;
        private MaterialLabel materialLabel7;
        private MaterialLabel materialLabel6;
        private MaterialLabel materialLabel5;
        private MaterialLabel materialLabel4;
        private TextBox txtRoom5Children;
        private TextBox txtRoom4Children;
        private TextBox txtRoom4Adults;
        private TextBox txtRoom5Adults;
        private TextBox txtRoom2Adults;
        private TextBox txtRoom2Children;
        private TextBox txtRoom3Adults;
        private TextBox txtRoom3Children;
        private TextBox txtRoom1Children;
        private TextBox txtRoom1Adults;
        private MaterialLabel materialLabel13;
        private MaterialLabel materialLabel12;
        private MaterialLabel materialLabel11;
        private MaterialLabel materialLabel10;
        private MaterialLabel materialLabel9;
        private MaterialLabel materialLabel8;
        private MaterialButton btnProceedDetails;
        private TabPage tabConfirm;
        private MaterialLabel materialLabel20;
        private MaterialLabel materialLabel19;
        private MaterialLabel materialLabel18;
        private MaterialLabel materialLabel17;
        private MaterialLabel materialLabel16;
        private MaterialLabel materialLabel15;
        private MaterialLabel materialLabel14;
        private MaterialLabel materialLabel23;
        private MaterialLabel materialLabel22;
        private MaterialLabel materialLabel21;
        private MaterialLabel materialLabel24;
        private MaterialComboBox cbCountry;
        private MaterialButton btnConfirm;
        private GroupBox gbSummary;
        private MaterialLabel materialLabel27;
        private MaterialLabel materialLabel25;
        private MaterialTextBox2 txtCreditCard;
        private MaterialLabel materialLabel29;
        private MaterialLabel materialLabel28;
        private MaterialTextBox2 txtCVV;
        private MaterialLabel materialLabel26;
        private MaterialTextBox2 txtExpiryYear;
        private MaterialLabel materialLabel30;
        private MaterialMultiLineTextBox2 txtNotes;
        private MaterialLabel lblCheckOut;
        private MaterialLabel lblCheckIn;
        private MaterialLabel lblChildren;
        private MaterialLabel lblAdults;
        private MaterialLabel lblRooms;
        private MaterialTextBox2 txtPhoneNumber;
        private MaterialTextBox2 txtLastName;
        private MaterialTextBox2 txtFirstName;
        private MaterialTextBox2 txtEmail;
        private MaterialTextBox2 txtAddress;
        private MaterialLabel lblPoints;
        private MaterialLabel lblTotal;
        private MaterialButton btnProceedRooms;
        private GroupBox gbSelectedRooms;
        private Label lblTotalPrice;
        private Label lblRoomsRequired;
        private Label label2;
        private Label label1;
        private Label lblSelectedRooms;
        private FlowLayoutPanel flpRooms;
        private Label lblTotalPoints;
        private Label label3;
        private ErrorProvider errorProvider1;
        private Panel pnlRoom5;
        private Panel pnlRoom4;
        private Panel pnlRoom3;
        private Panel pnlRoom2;
        private Panel pnlDetails;
        private Panel pnlRoom1;
        private Panel pnlRequestedRooms;
        private Panel pnlGuestCC;
        private Panel pnlGuestInfo;
        private MaterialLabel materialLabel32;
        private MaterialTextBox2 txtExpiryMonth;
        private MaterialLabel materialLabel31;
    }
}