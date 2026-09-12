namespace PoS
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tableLayoutPanel1 = new TableLayoutPanel();
            exitBtn = new PictureBox();
            logoApp = new PictureBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            headerLoginForm = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            loginBtn = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)exitBtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logoApp).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Controls.Add(exitBtn, 4, 0);
            tableLayoutPanel1.Controls.Add(logoApp, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 2, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 1;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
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
            logoApp.Size = new Size(116, 40);
            logoApp.SizeMode = PictureBoxSizeMode.Zoom;
            logoApp.TabIndex = 0;
            logoApp.TabStop = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.None;
            tableLayoutPanel2.BackColor = Color.White;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(headerLoginForm, 0, 0);
            tableLayoutPanel2.Controls.Add(txtUsername, 0, 1);
            tableLayoutPanel2.Controls.Add(txtPassword, 0, 2);
            tableLayoutPanel2.Controls.Add(loginBtn, 0, 3);
            tableLayoutPanel2.Location = new Point(240, 15);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.Padding = new Padding(30, 25, 30, 25);
            tableLayoutPanel2.RowCount = 4;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 21F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 21F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 23F));
            tableLayoutPanel2.Size = new Size(320, 420);
            tableLayoutPanel2.TabIndex = 4;
            // 
            // headerLoginForm
            // 
            headerLoginForm.Anchor = AnchorStyles.None;
            headerLoginForm.AutoSize = true;
            headerLoginForm.BackColor = Color.Transparent;
            headerLoginForm.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerLoginForm.ForeColor = Color.RoyalBlue;
            headerLoginForm.Location = new Point(69, 48);
            headerLoginForm.Name = "headerLoginForm";
            headerLoginForm.Size = new Size(181, 32);
            headerLoginForm.TabIndex = 0;
            headerLoginForm.Text = "Account Login";
            headerLoginForm.TextAlign = ContentAlignment.MiddleCenter;
            headerLoginForm.Click += headerLoginForm_Click;
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(33, 154);
            txtUsername.Margin = new Padding(3);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(254, 27);
            txtUsername.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(33, 231);
            txtPassword.Margin = new Padding(3);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(254, 27);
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
            loginBtn.Location = new Point(33, 332);
            loginBtn.Margin = new Padding(3);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(254, 38);
            loginBtn.TabIndex = 3;
            loginBtn.Text = "Login";
            loginBtn.UseVisualStyleBackColor = true;
            loginBtn.Click += loginBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(tableLayoutPanel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)exitBtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)logoApp).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox logoApp;
        private PictureBox exitBtn;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TableLayoutPanel tableLayoutPanel2;
        private Button loginBtn;
        private Label headerLoginForm;
        private TextBox txtPassword;
        private TextBox txtUsername;
    }
}