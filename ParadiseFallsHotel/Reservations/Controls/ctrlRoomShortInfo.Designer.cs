namespace ParadiseFalls.Reservations.Controls
{
    partial class ctrlRoomShortInfo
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
            lblRoomName = new MaterialLabel();
            materialLabel2 = new MaterialLabel();
            lblActiveCancelled = new Label();
            lblAdults = new MaterialLabel();
            lblChildren = new MaterialLabel();
            MATERIAL = new MaterialLabel();
            lblNightlyRate = new MaterialLabel();
            materialLabel4 = new MaterialLabel();
            lblTotalRate = new MaterialLabel();
            SuspendLayout();
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(70, 10);
            materialLabel1.MouseState = MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(93, 19);
            materialLabel1.TabIndex = 10;
            materialLabel1.Text = "Room Name:";
            // 
            // lblRoomName
            // 
            lblRoomName.AutoSize = true;
            lblRoomName.Depth = 0;
            lblRoomName.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblRoomName.Location = new Point(40, 29);
            lblRoomName.MouseState = MouseState.HOVER;
            lblRoomName.Name = "lblRoomName";
            lblRoomName.Size = new Size(17, 19);
            lblRoomName.TabIndex = 11;
            lblRoomName.Text = "??";
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(70, 57);
            materialLabel2.MouseState = MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(84, 19);
            materialLabel2.TabIndex = 12;
            materialLabel2.Text = "Occupancy:";
            // 
            // lblActiveCancelled
            // 
            lblActiveCancelled.AutoSize = true;
            lblActiveCancelled.Font = new Font("Roboto", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActiveCancelled.Location = new Point(18, 13);
            lblActiveCancelled.Name = "lblActiveCancelled";
            lblActiveCancelled.Size = new Size(17, 13);
            lblActiveCancelled.TabIndex = 13;
            lblActiveCancelled.Text = "??";
            // 
            // lblAdults
            // 
            lblAdults.AutoSize = true;
            lblAdults.Depth = 0;
            lblAdults.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAdults.Location = new Point(40, 79);
            lblAdults.MouseState = MouseState.HOVER;
            lblAdults.Name = "lblAdults";
            lblAdults.Size = new Size(31, 19);
            lblAdults.TabIndex = 14;
            lblAdults.Text = "?? A";
            // 
            // lblChildren
            // 
            lblChildren.AutoSize = true;
            lblChildren.Depth = 0;
            lblChildren.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblChildren.Location = new Point(154, 79);
            lblChildren.MouseState = MouseState.HOVER;
            lblChildren.Name = "lblChildren";
            lblChildren.Size = new Size(31, 19);
            lblChildren.TabIndex = 15;
            lblChildren.Text = "?? C";
            // 
            // MATERIAL
            // 
            MATERIAL.AutoSize = true;
            MATERIAL.Depth = 0;
            MATERIAL.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            MATERIAL.Location = new Point(70, 98);
            MATERIAL.MouseState = MouseState.HOVER;
            MATERIAL.Name = "MATERIAL";
            MATERIAL.Size = new Size(91, 19);
            MATERIAL.TabIndex = 16;
            MATERIAL.Text = "Nightly Rate:";
            // 
            // lblNightlyRate
            // 
            lblNightlyRate.AutoSize = true;
            lblNightlyRate.Depth = 0;
            lblNightlyRate.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblNightlyRate.Location = new Point(103, 124);
            lblNightlyRate.MouseState = MouseState.HOVER;
            lblNightlyRate.Name = "lblNightlyRate";
            lblNightlyRate.Size = new Size(17, 19);
            lblNightlyRate.TabIndex = 17;
            lblNightlyRate.Text = "??";
            // 
            // materialLabel4
            // 
            materialLabel4.AutoSize = true;
            materialLabel4.Depth = 0;
            materialLabel4.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel4.Location = new Point(70, 149);
            materialLabel4.MouseState = MouseState.HOVER;
            materialLabel4.Name = "materialLabel4";
            materialLabel4.Size = new Size(78, 19);
            materialLabel4.TabIndex = 18;
            materialLabel4.Text = "Total Rate:";
            // 
            // lblTotalRate
            // 
            lblTotalRate.AutoSize = true;
            lblTotalRate.Depth = 0;
            lblTotalRate.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTotalRate.Location = new Point(103, 175);
            lblTotalRate.MouseState = MouseState.HOVER;
            lblTotalRate.Name = "lblTotalRate";
            lblTotalRate.Size = new Size(17, 19);
            lblTotalRate.TabIndex = 19;
            lblTotalRate.Text = "??";
            // 
            // ctrlRoomShortInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblTotalRate);
            Controls.Add(materialLabel4);
            Controls.Add(lblNightlyRate);
            Controls.Add(MATERIAL);
            Controls.Add(lblChildren);
            Controls.Add(lblAdults);
            Controls.Add(lblActiveCancelled);
            Controls.Add(materialLabel2);
            Controls.Add(lblRoomName);
            Controls.Add(materialLabel1);
            Name = "ctrlRoomShortInfo";
            Size = new Size(230, 200);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaterialLabel materialLabel1;
        private MaterialLabel lblRoomName;
        private MaterialLabel materialLabel2;
        private Label lblActiveCancelled;
        private MaterialLabel lblAdults;
        private MaterialLabel lblChildren;
        private MaterialLabel MATERIAL;
        private MaterialLabel lblNightlyRate;
        private MaterialLabel materialLabel4;
        private MaterialLabel lblTotalRate;
    }
}
