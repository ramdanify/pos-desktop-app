namespace PoS
{
    partial class HistoryControl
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
            pnlHeader = new Panel();
            lblHeader = new Label();
            flpHistory = new FlowLayoutPanel();
            pnlDimOverlay = new Panel();
            pnlReceiptCard = new Panel();
            btnCloseReceipt = new Button();
            rtbReceipt = new RichTextBox();
            lblReceiptTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlDimOverlay.SuspendLayout();
            pnlReceiptCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(241, 245, 249);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(800, 65);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Fill;
            lblHeader.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(30, 41, 59);
            lblHeader.Location = new Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(800, 65);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "History";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Click += lblHeader_Click;
            // 
            // flpHistory
            // 
            flpHistory.AutoScroll = true;
            flpHistory.BackColor = Color.White;
            flpHistory.Dock = DockStyle.Fill;
            flpHistory.FlowDirection = FlowDirection.TopDown;
            flpHistory.Location = new Point(0, 65);
            flpHistory.Name = "flpHistory";
            flpHistory.Padding = new Padding(20);
            flpHistory.Size = new Size(800, 535);
            flpHistory.TabIndex = 1;
            flpHistory.WrapContents = false;
            // 
            // pnlDimOverlay
            // 
            pnlDimOverlay.BackColor = Color.FromArgb(170, 15, 23, 42);
            pnlDimOverlay.Controls.Add(pnlReceiptCard);
            pnlDimOverlay.Dock = DockStyle.Fill;
            pnlDimOverlay.Location = new Point(0, 65);
            pnlDimOverlay.Name = "pnlDimOverlay";
            pnlDimOverlay.Size = new Size(800, 535);
            pnlDimOverlay.TabIndex = 2;
            pnlDimOverlay.Visible = false;
            // 
            // pnlReceiptCard
            // 
            pnlReceiptCard.Anchor = AnchorStyles.None;
            pnlReceiptCard.BackColor = Color.White;
            pnlReceiptCard.BorderStyle = BorderStyle.FixedSingle;
            pnlReceiptCard.Controls.Add(btnCloseReceipt);
            pnlReceiptCard.Controls.Add(rtbReceipt);
            pnlReceiptCard.Controls.Add(lblReceiptTitle);
            pnlReceiptCard.Location = new Point(225, 27);
            pnlReceiptCard.Name = "pnlReceiptCard";
            pnlReceiptCard.Padding = new Padding(20);
            pnlReceiptCard.Size = new Size(350, 480);
            pnlReceiptCard.TabIndex = 0;
            // 
            // btnCloseReceipt
            // 
            btnCloseReceipt.BackColor = Color.FromArgb(220, 38, 38);
            btnCloseReceipt.Cursor = Cursors.Hand;
            btnCloseReceipt.Dock = DockStyle.Bottom;
            btnCloseReceipt.FlatAppearance.BorderSize = 0;
            btnCloseReceipt.FlatStyle = FlatStyle.Flat;
            btnCloseReceipt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCloseReceipt.ForeColor = Color.White;
            btnCloseReceipt.Location = new Point(20, 418);
            btnCloseReceipt.Name = "btnCloseReceipt";
            btnCloseReceipt.Size = new Size(308, 40);
            btnCloseReceipt.TabIndex = 2;
            btnCloseReceipt.Text = "Close";
            btnCloseReceipt.UseVisualStyleBackColor = false;
            btnCloseReceipt.Click += btnCloseReceipt_Click;
            // 
            // rtbReceipt
            // 
            rtbReceipt.BackColor = Color.White;
            rtbReceipt.BorderStyle = BorderStyle.None;
            rtbReceipt.Dock = DockStyle.Top;
            rtbReceipt.Font = new Font("Consolas", 9.5F);
            rtbReceipt.ForeColor = Color.FromArgb(30, 41, 59);
            rtbReceipt.Location = new Point(20, 55);
            rtbReceipt.Name = "rtbReceipt";
            rtbReceipt.ReadOnly = true;
            rtbReceipt.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbReceipt.Size = new Size(308, 345);
            rtbReceipt.TabIndex = 1;
            rtbReceipt.Text = "";
            // 
            // lblReceiptTitle
            // 
            lblReceiptTitle.Dock = DockStyle.Top;
            lblReceiptTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblReceiptTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblReceiptTitle.Location = new Point(20, 20);
            lblReceiptTitle.Name = "lblReceiptTitle";
            lblReceiptTitle.Size = new Size(308, 35);
            lblReceiptTitle.TabIndex = 0;
            lblReceiptTitle.Text = "TRANSACTION RECEIPT";
            lblReceiptTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // HistoryControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlDimOverlay);
            Controls.Add(flpHistory);
            Controls.Add(pnlHeader);
            Margin = new Padding(0);
            Name = "HistoryControl";
            Size = new Size(800, 600);
            pnlHeader.ResumeLayout(false);
            pnlDimOverlay.ResumeLayout(false);
            pnlReceiptCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeader;
        private FlowLayoutPanel flpHistory;
        private Panel pnlDimOverlay;
        private Panel pnlReceiptCard;
        private Label lblReceiptTitle;
        private RichTextBox rtbReceipt;
        private Button btnCloseReceipt;
    }
}