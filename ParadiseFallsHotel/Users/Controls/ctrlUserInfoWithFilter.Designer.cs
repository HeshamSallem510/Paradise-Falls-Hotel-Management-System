namespace ParadiseFalls.Users.Controls
{
    partial class ctrlUserInfoWithFilter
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
            components = new System.ComponentModel.Container();
            ctrlUserInfo1 = new ctrlUserInfo();
            gbFilter = new GroupBox();
            btnFind = new MaterialButton();
            txtUserInfo = new MaterialTextBox2();
            materialLabel7 = new MaterialLabel();
            cbFindBy = new MaterialComboBox();
            errorProvider1 = new ErrorProvider(components);
            gbFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // ctrlUserInfo1
            // 
            ctrlUserInfo1.Location = new Point(14, 93);
            ctrlUserInfo1.Name = "ctrlUserInfo1";
            ctrlUserInfo1.Size = new Size(649, 297);
            ctrlUserInfo1.TabIndex = 0;
            // 
            // gbFilter
            // 
            gbFilter.Controls.Add(btnFind);
            gbFilter.Controls.Add(txtUserInfo);
            gbFilter.Controls.Add(materialLabel7);
            gbFilter.Controls.Add(cbFindBy);
            gbFilter.Font = new Font("Roboto", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbFilter.ForeColor = Color.RoyalBlue;
            gbFilter.Location = new Point(14, 3);
            gbFilter.Name = "gbFilter";
            gbFilter.Size = new Size(649, 84);
            gbFilter.TabIndex = 1;
            gbFilter.TabStop = false;
            gbFilter.Text = "Search";
            // 
            // btnFind
            // 
            btnFind.AutoSize = false;
            btnFind.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnFind.Density = MaterialButton.MaterialButtonDensity.Default;
            btnFind.Depth = 0;
            btnFind.HighEmphasis = true;
            btnFind.Icon = Properties.Resources.finduser32;
            btnFind.Location = new Point(596, 31);
            btnFind.Margin = new Padding(4, 6, 4, 6);
            btnFind.MouseState = MouseState.HOVER;
            btnFind.Name = "btnFind";
            btnFind.NoAccentTextColor = Color.Empty;
            btnFind.Size = new Size(40, 36);
            btnFind.TabIndex = 27;
            btnFind.Text = "Save";
            btnFind.Type = MaterialButton.MaterialButtonType.Contained;
            btnFind.UseAccentColor = false;
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            // 
            // txtUserInfo
            // 
            txtUserInfo.AnimateReadOnly = false;
            txtUserInfo.BackgroundImageLayout = ImageLayout.None;
            txtUserInfo.CharacterCasing = CharacterCasing.Normal;
            txtUserInfo.Depth = 0;
            txtUserInfo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtUserInfo.HideSelection = true;
            txtUserInfo.LeadingIcon = Properties.Resources.User_32;
            txtUserInfo.Location = new Point(252, 25);
            txtUserInfo.MaxLength = 32767;
            txtUserInfo.MouseState = MouseState.OUT;
            txtUserInfo.Name = "txtUserInfo";
            txtUserInfo.PasswordChar = '\0';
            txtUserInfo.PrefixSuffixText = null;
            txtUserInfo.ReadOnly = false;
            txtUserInfo.RightToLeft = RightToLeft.No;
            txtUserInfo.SelectedText = "";
            txtUserInfo.SelectionLength = 0;
            txtUserInfo.SelectionStart = 0;
            txtUserInfo.ShortcutsEnabled = true;
            txtUserInfo.Size = new Size(333, 48);
            txtUserInfo.TabIndex = 12;
            txtUserInfo.TabStop = false;
            txtUserInfo.TextAlign = HorizontalAlignment.Left;
            txtUserInfo.TrailingIcon = null;
            txtUserInfo.UseSystemPasswordChar = false;
            txtUserInfo.KeyPress += txtUserInfo_KeyPress;
            txtUserInfo.Validating += txtUserInfo_Validating;
            // 
            // materialLabel7
            // 
            materialLabel7.AutoSize = true;
            materialLabel7.Depth = 0;
            materialLabel7.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel7.Location = new Point(13, 41);
            materialLabel7.MouseState = MouseState.HOVER;
            materialLabel7.Name = "materialLabel7";
            materialLabel7.Size = new Size(58, 19);
            materialLabel7.TabIndex = 11;
            materialLabel7.Text = "Find By:";
            // 
            // cbFindBy
            // 
            cbFindBy.AutoResize = false;
            cbFindBy.BackColor = Color.FromArgb(255, 255, 255);
            cbFindBy.Depth = 0;
            cbFindBy.DrawMode = DrawMode.OwnerDrawVariable;
            cbFindBy.DropDownHeight = 174;
            cbFindBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFindBy.DropDownWidth = 121;
            cbFindBy.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cbFindBy.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cbFindBy.FormattingEnabled = true;
            cbFindBy.IntegralHeight = false;
            cbFindBy.ItemHeight = 43;
            cbFindBy.Items.AddRange(new object[] { "User ID", "Username" });
            cbFindBy.Location = new Point(77, 24);
            cbFindBy.MaxDropDownItems = 4;
            cbFindBy.MouseState = MouseState.OUT;
            cbFindBy.Name = "cbFindBy";
            cbFindBy.Size = new Size(169, 49);
            cbFindBy.StartIndex = 0;
            cbFindBy.TabIndex = 0;
            cbFindBy.SelectedIndexChanged += cbFindBy_SelectedIndexChanged;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // ctrlUserInfoWithFilter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gbFilter);
            Controls.Add(ctrlUserInfo1);
            Name = "ctrlUserInfoWithFilter";
            Size = new Size(675, 403);
            Load += ctrlUserInfoWithFilter_Load;
            gbFilter.ResumeLayout(false);
            gbFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ctrlUserInfo ctrlUserInfo1;
        private GroupBox gbFilter;
        private MaterialComboBox cbFindBy;
        private MaterialLabel materialLabel7;
        private MaterialTextBox2 txtUserInfo;
        private MaterialButton btnFind;
        private ErrorProvider errorProvider1;
    }
}
