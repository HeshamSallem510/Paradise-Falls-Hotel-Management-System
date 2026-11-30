namespace ParadiseFalls.Global.Controls
{
    partial class ctrlCreatedUpdatedAt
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblCreatedByUserID = new Label();
            lblUpdatedByUserID = new Label();
            lblCreatedAt = new Label();
            lblUpdatedAt = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(53, 53);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(69, 15);
            label1.TabIndex = 0;
            label1.Text = "Created At:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 14);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.No;
            label2.Size = new Size(113, 15);
            label2.TabIndex = 1;
            label2.Text = "Created By UserID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(262, 14);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(116, 15);
            label3.TabIndex = 2;
            label3.Text = "Updated By UserID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(283, 53);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.No;
            label4.Size = new Size(72, 15);
            label4.TabIndex = 3;
            label4.Text = "Updated At:";
            // 
            // lblCreatedByUserID
            // 
            lblCreatedByUserID.AutoSize = true;
            lblCreatedByUserID.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCreatedByUserID.ForeColor = Color.FromArgb(63, 81, 181);
            lblCreatedByUserID.Location = new Point(79, 33);
            lblCreatedByUserID.Name = "lblCreatedByUserID";
            lblCreatedByUserID.RightToLeft = RightToLeft.No;
            lblCreatedByUserID.Size = new Size(11, 15);
            lblCreatedByUserID.TabIndex = 4;
            lblCreatedByUserID.Text = "-";
            // 
            // lblUpdatedByUserID
            // 
            lblUpdatedByUserID.AutoSize = true;
            lblUpdatedByUserID.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUpdatedByUserID.ForeColor = Color.FromArgb(63, 81, 181);
            lblUpdatedByUserID.Location = new Point(314, 33);
            lblUpdatedByUserID.Name = "lblUpdatedByUserID";
            lblUpdatedByUserID.RightToLeft = RightToLeft.No;
            lblUpdatedByUserID.Size = new Size(11, 15);
            lblUpdatedByUserID.TabIndex = 5;
            lblUpdatedByUserID.Text = "-";
            // 
            // lblCreatedAt
            // 
            lblCreatedAt.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCreatedAt.ForeColor = Color.FromArgb(63, 81, 181);
            lblCreatedAt.Location = new Point(30, 71);
            lblCreatedAt.Name = "lblCreatedAt";
            lblCreatedAt.RightToLeft = RightToLeft.No;
            lblCreatedAt.Size = new Size(113, 15);
            lblCreatedAt.TabIndex = 6;
            lblCreatedAt.Text = "-";
            lblCreatedAt.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUpdatedAt
            // 
            lblUpdatedAt.Font = new Font("Roboto", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUpdatedAt.ForeColor = Color.FromArgb(63, 81, 181);
            lblUpdatedAt.Location = new Point(262, 68);
            lblUpdatedAt.Name = "lblUpdatedAt";
            lblUpdatedAt.RightToLeft = RightToLeft.No;
            lblUpdatedAt.Size = new Size(116, 18);
            lblUpdatedAt.TabIndex = 7;
            lblUpdatedAt.Text = "-";
            lblUpdatedAt.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ctrlCreatedUpdatedAt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblUpdatedAt);
            Controls.Add(lblCreatedAt);
            Controls.Add(lblUpdatedByUserID);
            Controls.Add(lblCreatedByUserID);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ctrlCreatedUpdatedAt";
            Size = new Size(444, 95);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblCreatedByUserID;
        private Label lblUpdatedByUserID;
        private Label lblCreatedAt;
        private Label lblUpdatedAt;
    }
}
