namespace PoS
{
    partial class DashboardPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardPage));
            sidePanel = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            btnProfile = new Button();
            btnInsights = new Button();
            btnTransaction = new Button();
            btnCatalog = new Button();
            btnHistory = new Button();
            btnLogout = new Button();
            mainPanel = new TableLayoutPanel();
            sidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // sidePanel
            // 
            sidePanel.BackColor = Color.FromArgb(216, 230, 253);
            sidePanel.ColumnCount = 1;
            sidePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sidePanel.Controls.Add(pictureBox1, 0, 0);
            sidePanel.Controls.Add(btnProfile, 0, 1);
            sidePanel.Controls.Add(btnInsights, 0, 2);
            sidePanel.Controls.Add(btnTransaction, 0, 3);
            sidePanel.Controls.Add(btnCatalog, 0, 4);
            sidePanel.Controls.Add(btnHistory, 0, 5);
            sidePanel.Controls.Add(btnLogout, 0, 7);
            sidePanel.Dock = DockStyle.Left;
            sidePanel.Location = new Point(0, 0);
            sidePanel.Name = "sidePanel";
            sidePanel.RowCount = 8;
            sidePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            sidePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            sidePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            sidePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            sidePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            sidePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            sidePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sidePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            sidePanel.Size = new Size(180, 450);
            sidePanel.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(174, 59);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnProfile
            // 
            btnProfile.Dock = DockStyle.Fill;
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnProfile.ForeColor = Color.FromArgb(43, 123, 244);
            btnProfile.Location = new Point(10, 68);
            btnProfile.Margin = new Padding(10, 3, 10, 3);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(160, 34);
            btnProfile.TabIndex = 1;
            btnProfile.Text = "Profile";
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnInsights
            // 
            btnInsights.Dock = DockStyle.Fill;
            btnInsights.FlatAppearance.BorderSize = 0;
            btnInsights.FlatStyle = FlatStyle.Flat;
            btnInsights.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnInsights.ForeColor = Color.FromArgb(43, 123, 244);
            btnInsights.Location = new Point(10, 108);
            btnInsights.Margin = new Padding(10, 3, 10, 3);
            btnInsights.Name = "btnInsights";
            btnInsights.Size = new Size(160, 34);
            btnInsights.TabIndex = 2;
            btnInsights.Text = "Insights";
            btnInsights.UseVisualStyleBackColor = true;
            btnInsights.Click += btnInsights_Click;
            // 
            // btnTransaction
            // 
            btnTransaction.Dock = DockStyle.Fill;
            btnTransaction.FlatAppearance.BorderSize = 0;
            btnTransaction.FlatStyle = FlatStyle.Flat;
            btnTransaction.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnTransaction.ForeColor = Color.FromArgb(43, 123, 244);
            btnTransaction.Location = new Point(10, 148);
            btnTransaction.Margin = new Padding(10, 3, 10, 3);
            btnTransaction.Name = "btnTransaction";
            btnTransaction.Size = new Size(160, 34);
            btnTransaction.TabIndex = 3;
            btnTransaction.Text = "Transaction";
            btnTransaction.UseVisualStyleBackColor = true;
            btnTransaction.Click += btnTransaction_Click;
            // 
            // btnCatalog
            // 
            btnCatalog.Dock = DockStyle.Fill;
            btnCatalog.FlatAppearance.BorderSize = 0;
            btnCatalog.FlatStyle = FlatStyle.Flat;
            btnCatalog.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCatalog.ForeColor = Color.FromArgb(43, 123, 244);
            btnCatalog.Location = new Point(10, 188);
            btnCatalog.Margin = new Padding(10, 3, 10, 3);
            btnCatalog.Name = "btnCatalog";
            btnCatalog.Size = new Size(160, 34);
            btnCatalog.TabIndex = 4;
            btnCatalog.Text = "Catalog";
            btnCatalog.UseVisualStyleBackColor = true;
            btnCatalog.Click += btnCatalog_Click;
            // 
            // btnHistory
            // 
            btnHistory.Dock = DockStyle.Fill;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnHistory.ForeColor = Color.FromArgb(43, 123, 244);
            btnHistory.Location = new Point(10, 228);
            btnHistory.Margin = new Padding(10, 3, 10, 3);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(160, 34);
            btnHistory.TabIndex = 5;
            btnHistory.Text = "History";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnLogout
            // 
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLogout.ForeColor = Color.FromArgb(220, 38, 38);
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(10, 408);
            btnLogout.Margin = new Padding(10, 3, 10, 5);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(10, 0, 0, 0);
            btnLogout.Size = new Size(160, 37);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "  Log out";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // mainPanel
            // 
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(180, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            mainPanel.Size = new Size(620, 450);
            mainPanel.TabIndex = 1;
            // 
            // DashboardPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(mainPanel);
            Controls.Add(sidePanel);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DashboardPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard Page";
            WindowState = FormWindowState.Maximized;
            sidePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel sidePanel;
        private PictureBox pictureBox1;
        private Button btnProfile;
        private Button btnInsights;
        private Button btnTransaction;
        private Button btnCatalog;
        private Button btnHistory;
        private Button btnLogout;
        private TableLayoutPanel mainPanel;
    }
}