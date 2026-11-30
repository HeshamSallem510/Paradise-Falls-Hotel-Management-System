namespace ParadiseFalls.Users
{
    partial class frmFindUser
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
            ctrlUserInfoWithFilter1 = new ParadiseFalls.Users.Controls.ctrlUserInfoWithFilter();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close;
            btnClose.Location = new Point(730, 1);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 37);
            btnClose.TabIndex = 6;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ctrlUserInfoWithFilter1
            // 
            ctrlUserInfoWithFilter1.Location = new Point(49, 23);
            ctrlUserInfoWithFilter1.Name = "ctrlUserInfoWithFilter1";
            ctrlUserInfoWithFilter1.Size = new Size(675, 403);
            ctrlUserInfoWithFilter1.TabIndex = 7;
            // 
            // frmFindUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(771, 449);
            Controls.Add(ctrlUserInfoWithFilter1);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmFindUser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmFindUser";
            ResumeLayout(false);
        }

        #endregion

        private Button btnClose;
        private Controls.ctrlUserInfoWithFilter ctrlUserInfoWithFilter1;
    }
}