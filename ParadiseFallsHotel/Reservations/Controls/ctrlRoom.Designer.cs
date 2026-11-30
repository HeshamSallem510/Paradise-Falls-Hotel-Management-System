namespace ParadiseFalls.Reservations.Controls
{
    partial class ctrlRoom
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
            lblRoomName = new Label();
            txtRoomDescription = new RichTextBox();
            btnStandardRate = new MaterialButton();
            btnParadiseDiscount = new MaterialButton();
            pbRoomPicture = new PictureBox();
            label1 = new Label();
            lblOccupancy = new Label();
            btnDeselect = new Button();
            pnlRates = new Panel();
            label2 = new Label();
            lblAvailableRooms = new Label();
            ((System.ComponentModel.ISupportInitialize)pbRoomPicture).BeginInit();
            pnlRates.SuspendLayout();
            SuspendLayout();
            // 
            // lblRoomName
            // 
            lblRoomName.AutoSize = true;
            lblRoomName.Font = new Font("Roboto", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoomName.Location = new Point(4, 209);
            lblRoomName.Name = "lblRoomName";
            lblRoomName.Size = new Size(117, 23);
            lblRoomName.TabIndex = 0;
            lblRoomName.Text = "Room Name";
            // 
            // txtRoomDescription
            // 
            txtRoomDescription.BackColor = SystemColors.Control;
            txtRoomDescription.BorderStyle = BorderStyle.None;
            txtRoomDescription.Location = new Point(8, 245);
            txtRoomDescription.Name = "txtRoomDescription";
            txtRoomDescription.Size = new Size(323, 86);
            txtRoomDescription.TabIndex = 3;
            txtRoomDescription.Text = "";
            // 
            // btnStandardRate
            // 
            btnStandardRate.AutoSize = false;
            btnStandardRate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnStandardRate.Density = MaterialButton.MaterialButtonDensity.Default;
            btnStandardRate.Depth = 0;
            btnStandardRate.HighEmphasis = true;
            btnStandardRate.Icon = null;
            btnStandardRate.ImageAlign = ContentAlignment.MiddleLeft;
            btnStandardRate.Location = new Point(1, 4);
            btnStandardRate.Margin = new Padding(4, 6, 4, 6);
            btnStandardRate.MouseState = MouseState.HOVER;
            btnStandardRate.Name = "btnStandardRate";
            btnStandardRate.NoAccentTextColor = Color.Empty;
            btnStandardRate.Size = new Size(323, 36);
            btnStandardRate.TabIndex = 31;
            btnStandardRate.Text = "Standard Rate";
            btnStandardRate.Type = MaterialButton.MaterialButtonType.Contained;
            btnStandardRate.UseAccentColor = false;
            btnStandardRate.UseVisualStyleBackColor = true;
            btnStandardRate.Click += btnStandardRate_Click;
            // 
            // btnParadiseDiscount
            // 
            btnParadiseDiscount.AutoSize = false;
            btnParadiseDiscount.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnParadiseDiscount.Density = MaterialButton.MaterialButtonDensity.Default;
            btnParadiseDiscount.Depth = 0;
            btnParadiseDiscount.HighEmphasis = true;
            btnParadiseDiscount.Icon = null;
            btnParadiseDiscount.ImageAlign = ContentAlignment.MiddleLeft;
            btnParadiseDiscount.Location = new Point(1, 52);
            btnParadiseDiscount.Margin = new Padding(4, 6, 4, 6);
            btnParadiseDiscount.MouseState = MouseState.HOVER;
            btnParadiseDiscount.Name = "btnParadiseDiscount";
            btnParadiseDiscount.NoAccentTextColor = Color.Empty;
            btnParadiseDiscount.Size = new Size(323, 36);
            btnParadiseDiscount.TabIndex = 32;
            btnParadiseDiscount.Text = "Paradise Discount";
            btnParadiseDiscount.Type = MaterialButton.MaterialButtonType.Contained;
            btnParadiseDiscount.UseAccentColor = false;
            btnParadiseDiscount.UseVisualStyleBackColor = true;
            btnParadiseDiscount.Click += btnParadiseDiscount_Click;
            // 
            // pbRoomPicture
            // 
            pbRoomPicture.Location = new Point(8, 10);
            pbRoomPicture.Name = "pbRoomPicture";
            pbRoomPicture.Size = new Size(323, 183);
            pbRoomPicture.TabIndex = 34;
            pbRoomPicture.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(28, 495);
            label1.Name = "label1";
            label1.Size = new Size(85, 18);
            label1.TabIndex = 35;
            label1.Text = "Occupancy:";
            // 
            // lblOccupancy
            // 
            lblOccupancy.AutoSize = true;
            lblOccupancy.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOccupancy.Location = new Point(113, 496);
            lblOccupancy.Name = "lblOccupancy";
            lblOccupancy.Size = new Size(16, 18);
            lblOccupancy.TabIndex = 36;
            lblOccupancy.Text = "0";
            // 
            // btnDeselect
            // 
            btnDeselect.BackgroundImage = Properties.Resources.deselect32;
            btnDeselect.Location = new Point(154, 440);
            btnDeselect.Name = "btnDeselect";
            btnDeselect.Size = new Size(31, 31);
            btnDeselect.TabIndex = 37;
            btnDeselect.UseVisualStyleBackColor = true;
            btnDeselect.Visible = false;
            btnDeselect.Click += btnDeselect_Click;
            // 
            // pnlRates
            // 
            pnlRates.Controls.Add(btnParadiseDiscount);
            pnlRates.Controls.Add(btnStandardRate);
            pnlRates.Location = new Point(7, 343);
            pnlRates.Name = "pnlRates";
            pnlRates.Size = new Size(327, 93);
            pnlRates.TabIndex = 38;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(169, 495);
            label2.Name = "label2";
            label2.Size = new Size(125, 18);
            label2.TabIndex = 39;
            label2.Text = "Available Rooms:";
            // 
            // lblAvailableRooms
            // 
            lblAvailableRooms.AutoSize = true;
            lblAvailableRooms.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvailableRooms.Location = new Point(294, 495);
            lblAvailableRooms.Name = "lblAvailableRooms";
            lblAvailableRooms.Size = new Size(16, 18);
            lblAvailableRooms.TabIndex = 40;
            lblAvailableRooms.Text = "0";
            // 
            // ctrlRoom
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblAvailableRooms);
            Controls.Add(label2);
            Controls.Add(pnlRates);
            Controls.Add(btnDeselect);
            Controls.Add(lblOccupancy);
            Controls.Add(label1);
            Controls.Add(pbRoomPicture);
            Controls.Add(txtRoomDescription);
            Controls.Add(lblRoomName);
            Name = "ctrlRoom";
            Size = new Size(342, 522);
            ((System.ComponentModel.ISupportInitialize)pbRoomPicture).EndInit();
            pnlRates.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRoomName;
        private RichTextBox txtRoomDescription;
        private MaterialButton btnStandardRate;
        private MaterialButton btnParadiseDiscount;
        private PictureBox pbRoomPicture;
        private Label label1;
        private Label lblOccupancy;
        private Button btnDeselect;
        private Panel pnlRates;
        private Label label2;
        public Label lblAvailableRooms;
    }
}
