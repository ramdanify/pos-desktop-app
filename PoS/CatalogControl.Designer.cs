namespace PoS
{
    partial class CatalogControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblHeader = new Label();
            flpCatalog = new FlowLayoutPanel();
            pnlDimOverlay = new Panel();
            pnlModal = new Panel();
            btnAdd = new Button();
            txtStock = new TextBox();
            lblStock = new Label();
            txtPrice = new TextBox();
            lblPrice = new Label();
            txtCategory = new TextBox();
            lblCategory = new Label();
            txtName = new TextBox();
            lblName = new Label();
            btnCloseModal = new Button();
            lblModalTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlDimOverlay.SuspendLayout();
            pnlModal.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(241, 245, 249);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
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
            lblHeader.Text = "Menu Catalog";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpCatalog
            // 
            flpCatalog.AutoScroll = true;
            flpCatalog.BackColor = Color.White;
            flpCatalog.Dock = DockStyle.Fill;
            flpCatalog.Location = new Point(0, 65);
            flpCatalog.Name = "flpCatalog";
            flpCatalog.Padding = new Padding(20);
            flpCatalog.Size = new Size(800, 535);
            flpCatalog.TabIndex = 1;
            // 
            // pnlDimOverlay
            // 
            pnlDimOverlay.BackColor = Color.FromArgb(170, 15, 23, 42);
            pnlDimOverlay.Controls.Add(pnlModal);
            pnlDimOverlay.Dock = DockStyle.Fill;
            pnlDimOverlay.Location = new Point(0, 0);
            pnlDimOverlay.Name = "pnlDimOverlay";
            pnlDimOverlay.Size = new Size(800, 600);
            pnlDimOverlay.TabIndex = 2;
            pnlDimOverlay.Visible = false;
            // 
            // pnlModal
            // 
            pnlModal.Anchor = AnchorStyles.None;
            pnlModal.BackColor = Color.White;
            pnlModal.BorderStyle = BorderStyle.FixedSingle;
            pnlModal.Controls.Add(btnAdd);
            pnlModal.Controls.Add(txtStock);
            pnlModal.Controls.Add(lblStock);
            pnlModal.Controls.Add(txtPrice);
            pnlModal.Controls.Add(lblPrice);
            pnlModal.Controls.Add(txtCategory);
            pnlModal.Controls.Add(lblCategory);
            pnlModal.Controls.Add(txtName);
            pnlModal.Controls.Add(lblName);
            pnlModal.Controls.Add(btnCloseModal);
            pnlModal.Controls.Add(lblModalTitle);
            pnlModal.Location = new Point(225, 65);
            pnlModal.Name = "pnlModal";
            pnlModal.Padding = new Padding(25);
            pnlModal.Size = new Size(350, 465);
            pnlModal.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(13, 110, 253);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Dock = DockStyle.Bottom;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(25, 398);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(298, 40);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add Product";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtStock
            // 
            txtStock.BorderStyle = BorderStyle.FixedSingle;
            txtStock.Font = new Font("Segoe UI", 10F);
            txtStock.Location = new Point(25, 335);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(298, 25);
            txtStock.TabIndex = 9;
            txtStock.KeyPress += txtNumeric_KeyPress;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStock.ForeColor = Color.FromArgb(71, 85, 105);
            lblStock.Location = new Point(25, 315);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(38, 15);
            lblStock.TabIndex = 8;
            lblStock.Text = "Stock";
            // 
            // txtPrice
            // 
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Font = new Font("Segoe UI", 10F);
            txtPrice.Location = new Point(25, 265);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(298, 25);
            txtPrice.TabIndex = 7;
            txtPrice.KeyPress += txtNumeric_KeyPress;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(71, 85, 105);
            lblPrice.Location = new Point(25, 245);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(35, 15);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Price";
            // 
            // txtCategory
            // 
            txtCategory.BorderStyle = BorderStyle.FixedSingle;
            txtCategory.Font = new Font("Segoe UI", 10F);
            txtCategory.Location = new Point(25, 195);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(298, 25);
            txtCategory.TabIndex = 5;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(71, 85, 105);
            lblCategory.Location = new Point(25, 175);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(57, 15);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Category";
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(25, 125);
            txtName.Name = "txtName";
            txtName.Size = new Size(298, 25);
            txtName.TabIndex = 3;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(71, 85, 105);
            lblName.Location = new Point(25, 105);
            lblName.Name = "lblName";
            lblName.Size = new Size(86, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Product Name";
            // 
            // btnCloseModal
            // 
            btnCloseModal.Cursor = Cursors.Hand;
            btnCloseModal.FlatAppearance.BorderSize = 0;
            btnCloseModal.FlatStyle = FlatStyle.Flat;
            btnCloseModal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCloseModal.ForeColor = Color.FromArgb(100, 116, 139);
            btnCloseModal.Location = new Point(305, 12);
            btnCloseModal.Name = "btnCloseModal";
            btnCloseModal.Size = new Size(32, 32);
            btnCloseModal.TabIndex = 1;
            btnCloseModal.Text = "✕";
            btnCloseModal.UseVisualStyleBackColor = true;
            btnCloseModal.Click += btnCloseModal_Click;
            // 
            // lblModalTitle
            // 
            lblModalTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblModalTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblModalTitle.Location = new Point(25, 20);
            lblModalTitle.Name = "lblModalTitle";
            lblModalTitle.Size = new Size(270, 30);
            lblModalTitle.TabIndex = 0;
            lblModalTitle.Text = "Add New Product";
            lblModalTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // CatalogControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlDimOverlay);
            Controls.Add(flpCatalog);
            Controls.Add(pnlHeader);
            Margin = new Padding(0);
            Name = "CatalogControl";
            Size = new Size(800, 600);
            pnlHeader.ResumeLayout(false);
            pnlDimOverlay.ResumeLayout(false);
            pnlModal.ResumeLayout(false);
            pnlModal.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeader;
        private FlowLayoutPanel flpCatalog;
        private Panel pnlDimOverlay;
        private Panel pnlModal;
        private Label lblModalTitle;
        private Button btnCloseModal;
        private Label lblName;
        private TextBox txtName;
        private Label lblCategory;
        private TextBox txtCategory;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblStock;
        private TextBox txtStock;
        private Button btnAdd;
    }
}