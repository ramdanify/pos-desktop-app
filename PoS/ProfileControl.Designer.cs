namespace PoS
{
    partial class ProfileControl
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
            tlpProfile = new TableLayoutPanel();
            lblHeader = new Label();
            cashierPic = new PictureBox();
            lblName = new Label();
            lblUsername = new Label();
            lblId = new Label();
            lblShift = new Label();
            tlpProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cashierPic).BeginInit();
            SuspendLayout();
            // 
            // tlpProfile
            // 
            tlpProfile.BackColor = Color.White;
            tlpProfile.ColumnCount = 1;
            tlpProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpProfile.Controls.Add(lblHeader, 0, 0);
            tlpProfile.Controls.Add(cashierPic, 0, 2);
            tlpProfile.Controls.Add(lblName, 0, 3);
            tlpProfile.Controls.Add(lblUsername, 0, 4);
            tlpProfile.Controls.Add(lblId, 0, 5);
            tlpProfile.Controls.Add(lblShift, 0, 6);
            tlpProfile.Dock = DockStyle.Fill;
            tlpProfile.Location = new Point(0, 0);
            tlpProfile.Margin = new Padding(0);
            tlpProfile.Name = "tlpProfile";
            tlpProfile.RowCount = 8;
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpProfile.Size = new Size(800, 600);
            tlpProfile.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.BackColor = Color.FromArgb(241, 245, 249);
            lblHeader.Dock = DockStyle.Fill;
            lblHeader.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(30, 41, 59);
            lblHeader.Location = new Point(0, 0);
            lblHeader.Margin = new Padding(0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(800, 65);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Profile";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cashierPic
            // 
            cashierPic.Anchor = AnchorStyles.None;
            cashierPic.BackColor = Color.FromArgb(226, 232, 240);
            cashierPic.BorderStyle = BorderStyle.FixedSingle;
            cashierPic.Location = new Point(320, 165);
            cashierPic.Margin = new Padding(0);
            cashierPic.Name = "cashierPic";
            cashierPic.Size = new Size(160, 160);
            cashierPic.SizeMode = PictureBoxSizeMode.Zoom;
            cashierPic.TabIndex = 1;
            cashierPic.TabStop = false;
            // 
            // lblName
            // 
            lblName.Dock = DockStyle.Fill;
            lblName.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(15, 23, 42);
            lblName.Location = new Point(0, 335);
            lblName.Margin = new Padding(0);
            lblName.Name = "lblName";
            lblName.Size = new Size(800, 50);
            lblName.TabIndex = 2;
            lblName.Text = "Cashier Name";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            lblUsername.Dock = DockStyle.Fill;
            lblUsername.Font = new Font("Segoe UI", 12F);
            lblUsername.ForeColor = Color.FromArgb(100, 116, 139);
            lblUsername.Location = new Point(0, 385);
            lblUsername.Margin = new Padding(0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(800, 35);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "@username";
            lblUsername.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblId
            // 
            lblId.Dock = DockStyle.Fill;
            lblId.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblId.ForeColor = Color.FromArgb(51, 65, 85);
            lblId.Location = new Point(0, 420);
            lblId.Margin = new Padding(0);
            lblId.Name = "lblId";
            lblId.Size = new Size(800, 45);
            lblId.TabIndex = 4;
            lblId.Text = "ID: EMP-001";
            lblId.TextAlign = ContentAlignment.MiddleCenter;
            lblId.Click += lblId_Click;
            // 
            // lblShift
            // 
            lblShift.Dock = DockStyle.Fill;
            lblShift.Font = new Font("Segoe UI", 12.5F);
            lblShift.ForeColor = Color.FromArgb(30, 41, 59);
            lblShift.Location = new Point(0, 465);
            lblShift.Margin = new Padding(0);
            lblShift.Name = "lblShift";
            lblShift.Size = new Size(800, 45);
            lblShift.TabIndex = 5;
            lblShift.Text = "Shift: Daytime (08:00 - 16:00)";
            lblShift.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ProfileControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(tlpProfile);
            Margin = new Padding(0);
            Name = "ProfileControl";
            Size = new Size(800, 600);
            tlpProfile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cashierPic).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpProfile;
        private Label lblHeader;
        private PictureBox cashierPic;
        private Label lblName;
        private Label lblUsername;
        private Label lblId;
        private Label lblShift;
    }
}