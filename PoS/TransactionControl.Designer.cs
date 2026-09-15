namespace PoS
{
    partial class TransactionControl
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblHeader = new Label();
            pnlContent = new Panel();
            tlpMainArea = new TableLayoutPanel();
            dgvSummary = new DataGridView();
            colItem = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colSubtotal = new DataGridViewTextBoxColumn();
            pnlActionCard = new Panel();
            btnCheckout = new Button();
            lblTotalAmount = new Label();
            lblTotalTitle = new Label();
            pnlInputBar = new Panel();
            btnAdd = new Button();
            txtQuantity = new TextBox();
            lblQty = new Label();
            cmbMenu = new ComboBox();
            lblSelectItem = new Label();
            pnlDimOverlay = new Panel();
            pnlReceiptCard = new Panel();
            btnCloseReceipt = new Button();
            rtbReceipt = new RichTextBox();
            lblReceiptTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpMainArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSummary).BeginInit();
            pnlActionCard.SuspendLayout();
            pnlInputBar.SuspendLayout();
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
            lblHeader.Text = "Transaction";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(tlpMainArea);
            pnlContent.Controls.Add(pnlInputBar);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 65);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(800, 535);
            pnlContent.TabIndex = 1;
            // 
            // tlpMainArea
            // 
            tlpMainArea.ColumnCount = 2;
            tlpMainArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tlpMainArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpMainArea.Controls.Add(dgvSummary, 0, 0);
            tlpMainArea.Controls.Add(pnlActionCard, 1, 0);
            tlpMainArea.Dock = DockStyle.Fill;
            tlpMainArea.Location = new Point(20, 90);
            tlpMainArea.Name = "tlpMainArea";
            tlpMainArea.RowCount = 1;
            tlpMainArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMainArea.Size = new Size(760, 425);
            tlpMainArea.TabIndex = 1;
            // 
            // dgvSummary
            // 
            dgvSummary.AllowUserToAddRows = false;
            dgvSummary.AllowUserToDeleteRows = false;
            dgvSummary.AllowUserToResizeRows = false;
            dgvSummary.BackgroundColor = Color.White;
            dgvSummary.BorderStyle = BorderStyle.Fixed3D;
            dgvSummary.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSummary.ColumnHeadersHeight = 38;
            dgvSummary.Columns.AddRange(new DataGridViewColumn[] { colItem, colQty, colPrice, colSubtotal });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(235, 240, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSummary.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSummary.Dock = DockStyle.Fill;
            dgvSummary.EnableHeadersVisualStyles = false;
            dgvSummary.GridColor = Color.FromArgb(226, 232, 240);
            dgvSummary.Location = new Point(0, 0);
            dgvSummary.Margin = new Padding(0, 0, 15, 0);
            dgvSummary.MultiSelect = false;
            dgvSummary.Name = "dgvSummary";
            dgvSummary.ReadOnly = true;
            dgvSummary.RowHeadersVisible = false;
            dgvSummary.RowTemplate.Height = 32;
            dgvSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSummary.Size = new Size(517, 425);
            dgvSummary.TabIndex = 0;
            // 
            // colItem
            // 
            colItem.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colItem.HeaderText = "Item Name";
            colItem.Name = "colItem";
            colItem.ReadOnly = true;
            // 
            // colQty
            // 
            colQty.FillWeight = 40F;
            colQty.HeaderText = "Qty";
            colQty.Name = "colQty";
            colQty.ReadOnly = true;
            colQty.Width = 60;
            // 
            // colPrice
            // 
            colPrice.FillWeight = 60F;
            colPrice.HeaderText = "Price";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 90;
            // 
            // colSubtotal
            // 
            colSubtotal.FillWeight = 70F;
            colSubtotal.HeaderText = "Subtotal";
            colSubtotal.Name = "colSubtotal";
            colSubtotal.ReadOnly = true;
            colSubtotal.Width = 105;
            // 
            // pnlActionCard
            // 
            pnlActionCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlActionCard.BorderStyle = BorderStyle.FixedSingle;
            pnlActionCard.Controls.Add(btnCheckout);
            pnlActionCard.Controls.Add(lblTotalAmount);
            pnlActionCard.Controls.Add(lblTotalTitle);
            pnlActionCard.Dock = DockStyle.Fill;
            pnlActionCard.Location = new Point(532, 0);
            pnlActionCard.Margin = new Padding(0);
            pnlActionCard.Name = "pnlActionCard";
            pnlActionCard.Padding = new Padding(15);
            pnlActionCard.Size = new Size(228, 425);
            pnlActionCard.TabIndex = 1;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.FromArgb(13, 110, 253);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Dock = DockStyle.Bottom;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(15, 360);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(196, 48);
            btnCheckout.TabIndex = 2;
            btnCheckout.Text = "Print Receipt";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.Dock = DockStyle.Top;
            lblTotalAmount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(13, 110, 253);
            lblTotalAmount.Location = new Point(15, 45);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(196, 45);
            lblTotalAmount.TabIndex = 1;
            lblTotalAmount.Text = "Rp 0";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.Dock = DockStyle.Top;
            lblTotalTitle.Font = new Font("Segoe UI", 10F);
            lblTotalTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalTitle.Location = new Point(15, 15);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(196, 30);
            lblTotalTitle.TabIndex = 0;
            lblTotalTitle.Text = "Total Payment";
            lblTotalTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlInputBar
            // 
            pnlInputBar.Controls.Add(btnAdd);
            pnlInputBar.Controls.Add(txtQuantity);
            pnlInputBar.Controls.Add(lblQty);
            pnlInputBar.Controls.Add(cmbMenu);
            pnlInputBar.Controls.Add(lblSelectItem);
            pnlInputBar.Dock = DockStyle.Top;
            pnlInputBar.Location = new Point(20, 20);
            pnlInputBar.Name = "pnlInputBar";
            pnlInputBar.Size = new Size(760, 70);
            pnlInputBar.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(13, 110, 253);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(415, 25);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 30);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtQuantity
            // 
            txtQuantity.BorderStyle = BorderStyle.FixedSingle;
            txtQuantity.Font = new Font("Segoe UI", 10F);
            txtQuantity.Location = new Point(295, 27);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(100, 25);
            txtQuantity.TabIndex = 3;
            txtQuantity.Text = "1";
            txtQuantity.TextAlign = HorizontalAlignment.Center;
            txtQuantity.KeyPress += txtQuantity_KeyPress;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQty.ForeColor = Color.FromArgb(71, 85, 105);
            lblQty.Location = new Point(295, 8);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(55, 15);
            lblQty.TabIndex = 2;
            lblQty.Text = "Quantity";
            // 
            // cmbMenu
            // 
            cmbMenu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMenu.Font = new Font("Segoe UI", 9.5F);
            cmbMenu.FormattingEnabled = true;
            cmbMenu.Location = new Point(0, 27);
            cmbMenu.Name = "cmbMenu";
            cmbMenu.Size = new Size(275, 25);
            cmbMenu.TabIndex = 1;
            // 
            // lblSelectItem
            // 
            lblSelectItem.AutoSize = true;
            lblSelectItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSelectItem.ForeColor = Color.FromArgb(71, 85, 105);
            lblSelectItem.Location = new Point(0, 8);
            lblSelectItem.Name = "lblSelectItem";
            lblSelectItem.Size = new Size(70, 15);
            lblSelectItem.TabIndex = 0;
            lblSelectItem.Text = "Select Item";
            // 
            // pnlDimOverlay
            // 
            pnlDimOverlay.BackColor = Color.FromArgb(170, 15, 23, 42);
            pnlDimOverlay.Controls.Add(pnlReceiptCard);
            pnlDimOverlay.Dock = DockStyle.Fill;
            pnlDimOverlay.Location = new Point(0, 0);
            pnlDimOverlay.Name = "pnlDimOverlay";
            pnlDimOverlay.Size = new Size(800, 600);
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
            pnlReceiptCard.Location = new Point(225, 60);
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
            // TransactionControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlDimOverlay);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Margin = new Padding(0);
            Name = "TransactionControl";
            Size = new Size(800, 600);
            pnlHeader.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            tlpMainArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSummary).EndInit();
            pnlActionCard.ResumeLayout(false);
            pnlInputBar.ResumeLayout(false);
            pnlInputBar.PerformLayout();
            pnlDimOverlay.ResumeLayout(false);
            pnlReceiptCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeader;
        private Panel pnlContent;
        private Panel pnlInputBar;
        private Label lblSelectItem;
        private ComboBox cmbMenu;
        private Label lblQty;
        private TextBox txtQuantity;
        private Button btnAdd;
        private TableLayoutPanel tlpMainArea;
        private DataGridView dgvSummary;
        private Panel pnlActionCard;
        private Label lblTotalTitle;
        private Label lblTotalAmount;
        private Button btnCheckout;
        private DataGridViewTextBoxColumn colItem;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colSubtotal;
        private Panel pnlDimOverlay;
        private Panel pnlReceiptCard;
        private Label lblReceiptTitle;
        private RichTextBox rtbReceipt;
        private Button btnCloseReceipt;
    }
}