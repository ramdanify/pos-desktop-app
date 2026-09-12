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
            backgroundPct = new PictureBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)exitBtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logoApp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)backgroundPct).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.75F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 83.25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
            tableLayoutPanel1.Controls.Add(exitBtn, 2, 0);
            tableLayoutPanel1.Controls.Add(logoApp, 0, 0);
            tableLayoutPanel1.Controls.Add(backgroundPct, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 23.2484074F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 76.7515945F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // exitBtn
            // 
            exitBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            exitBtn.Image = (Image)resources.GetObject("exitBtn.Image");
            exitBtn.Location = new Point(745, 15);
            exitBtn.Margin = new Padding(3, 15, 15, 3);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(40, 40);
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
            logoApp.Size = new Size(103, 40);
            logoApp.SizeMode = PictureBoxSizeMode.Zoom;
            logoApp.TabIndex = 0;
            logoApp.TabStop = false;
            // 
            // backgroundPct
            // 
            tableLayoutPanel1.SetColumnSpan(backgroundPct, 3);
            backgroundPct.Dock = DockStyle.Fill;
            backgroundPct.Image = (Image)resources.GetObject("backgroundPct.Image");
            backgroundPct.Location = new Point(3, 367);
            backgroundPct.Name = "backgroundPct";
            backgroundPct.Size = new Size(794, 80);
            backgroundPct.SizeMode = PictureBoxSizeMode.StretchImage;
            backgroundPct.TabIndex = 2;
            backgroundPct.TabStop = false;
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
            ((System.ComponentModel.ISupportInitialize)backgroundPct).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox logoApp;
        private PictureBox exitBtn;
        private PictureBox backgroundPct;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}
