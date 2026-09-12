namespace PoS
{
    partial class loginPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginPage));
            gridLayout = new TableLayoutPanel();
            exitBtn = new PictureBox();
            logoApp = new PictureBox();
            loginForm = new TableLayoutPanel();
            headerLoginForm = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            loginBtn = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            gridLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)exitBtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logoApp).BeginInit();
            loginForm.SuspendLayout();
            SuspendLayout();
            // 
            // gridLayout
            // 
            gridLayout.BackColor = Color.Transparent;
            gridLayout.ColumnCount = 5;
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            gridLayout.Controls.Add(exitBtn, 4, 0);
            gridLayout.Controls.Add(logoApp, 0, 0);
            gridLayout.Controls.Add(loginForm, 2, 1);
            gridLayout.Dock = DockStyle.Fill;
            gridLayout.Location = new Point(0, 0);
            gridLayout.Name = "gridLayout";
            gridLayout.RowCount = 3;
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            gridLayout.Size = new Size(800, 450);
            gridLayout.TabIndex = 1;
            gridLayout.Paint += tableLayoutPanel1_Paint;
            // 
            // exitBtn
            // 
            exitBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            exitBtn.Image = (Image)resources.GetObject("exitBtn.Image");
            exitBtn.Location = new Point(749, 15);
            exitBtn.Margin = new Padding(3, 15, 15, 3);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(36, 40);
            exitBtn.SizeMode = PictureBoxSizeMode.Zoom;
            exitBtn.TabIndex = 1;
            exitBtn.TabStop = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // logoApp
            // 
            logoApp.Dock = DockStyle.Top;
            logoApp.Image = (Image)resources.GetObject("logoApp.Image");
            logoApp.Location = new Point(15, 15);
            logoApp.Margin = new Padding(15, 15, 3, 3);
            logoApp.Name = "logoApp";
            logoApp.Size = new Size(142, 40);
            logoApp.SizeMode = PictureBoxSizeMode.Zoom;
            logoApp.TabIndex = 0;
            logoApp.TabStop = false;
            // 
            // loginForm
            // 
            loginForm.Anchor = AnchorStyles.None;
            loginForm.BackColor = Color.White;
            loginForm.ColumnCount = 1;
            loginForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            loginForm.Controls.Add(headerLoginForm, 0, 0);
            loginForm.Controls.Add(txtUsername, 0, 1);
            loginForm.Controls.Add(txtPassword, 0, 2);
            loginForm.Controls.Add(loginBtn, 0, 3);
            loginForm.Location = new Point(280, 70);
            loginForm.Margin = new Padding(0);
            loginForm.Name = "loginForm";
            loginForm.Padding = new Padding(30, 25, 30, 25);
            loginForm.RowCount = 4;
            loginForm.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            loginForm.RowStyles.Add(new RowStyle(SizeType.Percent, 21F));
            loginForm.RowStyles.Add(new RowStyle(SizeType.Percent, 21F));
            loginForm.RowStyles.Add(new RowStyle(SizeType.Percent, 23F));
            loginForm.Size = new Size(240, 310);
            loginForm.TabIndex = 4;
            // 
            // headerLoginForm
            // 
            headerLoginForm.Anchor = AnchorStyles.None;
            headerLoginForm.AutoSize = true;
            headerLoginForm.BackColor = Color.Transparent;
            headerLoginForm.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerLoginForm.ForeColor = Color.RoyalBlue;
            headerLoginForm.Location = new Point(65, 38);
            headerLoginForm.Name = "headerLoginForm";
            headerLoginForm.Size = new Size(109, 64);
            headerLoginForm.TabIndex = 0;
            headerLoginForm.Text = "Account Login";
            headerLoginForm.TextAlign = ContentAlignment.MiddleCenter;
            headerLoginForm.Click += headerLoginForm_Click;
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(33, 129);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(174, 27);
            txtUsername.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(33, 183);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(174, 27);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += textBox2_TextChanged;
            // 
            // loginBtn
            // 
            loginBtn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            loginBtn.FlatStyle = FlatStyle.Flat;
            loginBtn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginBtn.ForeColor = Color.White;
            loginBtn.Image = (Image)resources.GetObject("loginBtn.Image");
            loginBtn.Location = new Point(33, 235);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(174, 38);
            loginBtn.TabIndex = 3;
            loginBtn.Text = "Login";
            loginBtn.UseVisualStyleBackColor = true;
            loginBtn.Click += loginBtn_Click;
            // 
            // loginPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(gridLayout);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "loginPage";
            Text = "Login Page";
            WindowState = FormWindowState.Maximized;
            gridLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)exitBtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)logoApp).EndInit();
            loginForm.ResumeLayout(false);
            loginForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel gridLayout;
        private PictureBox logoApp;
        private PictureBox exitBtn;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TableLayoutPanel loginForm;
        private Button loginBtn;
        private Label headerLoginForm;
        private TextBox txtPassword;
        private TextBox txtUsername;
    }
}