namespace PoS
{
    partial class InsightsControl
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
            tlpMain = new TableLayoutPanel();
            lblHeader = new Label();
            tlpCharts = new TableLayoutPanel();
            pnlLeftCard = new Panel();
            pnlFrequencyChart = new Panel();
            lblLeftTitle = new Label();
            pnlRightCard = new Panel();
            pnlHistogramChart = new Panel();
            lblRightTitle = new Label();
            tlpMain.SuspendLayout();
            tlpCharts.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            pnlRightCard.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.White;
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(lblHeader, 0, 0);
            tlpMain.Controls.Add(tlpCharts, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(800, 600);
            tlpMain.TabIndex = 0;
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
            lblHeader.Text = "Insights";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpCharts
            // 
            tlpCharts.ColumnCount = 2;
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpCharts.Controls.Add(pnlLeftCard, 0, 0);
            tlpCharts.Controls.Add(pnlRightCard, 1, 0);
            tlpCharts.Dock = DockStyle.Fill;
            tlpCharts.Location = new Point(15, 80);
            tlpCharts.Margin = new Padding(15);
            tlpCharts.Name = "tlpCharts";
            tlpCharts.RowCount = 1;
            tlpCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCharts.Size = new Size(770, 505);
            tlpCharts.TabIndex = 1;
            // 
            // pnlLeftCard
            // 
            pnlLeftCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlLeftCard.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftCard.Controls.Add(pnlFrequencyChart);
            pnlLeftCard.Controls.Add(lblLeftTitle);
            pnlLeftCard.Dock = DockStyle.Fill;
            pnlLeftCard.Location = new Point(0, 0);
            pnlLeftCard.Margin = new Padding(0, 0, 10, 0);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Padding = new Padding(15);
            pnlLeftCard.Size = new Size(375, 505);
            pnlLeftCard.TabIndex = 0;
            // 
            // pnlFrequencyChart
            // 
            pnlFrequencyChart.BackColor = Color.Transparent;
            pnlFrequencyChart.Dock = DockStyle.Fill;
            pnlFrequencyChart.Location = new Point(15, 55);
            pnlFrequencyChart.Name = "pnlFrequencyChart";
            pnlFrequencyChart.Size = new Size(343, 433);
            pnlFrequencyChart.TabIndex = 1;
            // 
            // lblLeftTitle
            // 
            lblLeftTitle.Dock = DockStyle.Top;
            lblLeftTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLeftTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblLeftTitle.Location = new Point(15, 15);
            lblLeftTitle.Name = "lblLeftTitle";
            lblLeftTitle.Size = new Size(343, 40);
            lblLeftTitle.TabIndex = 0;
            lblLeftTitle.Text = "Frequent of Customer";
            lblLeftTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlRightCard
            // 
            pnlRightCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlRightCard.BorderStyle = BorderStyle.FixedSingle;
            pnlRightCard.Controls.Add(pnlHistogramChart);
            pnlRightCard.Controls.Add(lblRightTitle);
            pnlRightCard.Dock = DockStyle.Fill;
            pnlRightCard.Location = new Point(395, 0);
            pnlRightCard.Margin = new Padding(10, 0, 0, 0);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Padding = new Padding(15);
            pnlRightCard.Size = new Size(375, 505);
            pnlRightCard.TabIndex = 1;
            // 
            // pnlHistogramChart
            // 
            pnlHistogramChart.BackColor = Color.Transparent;
            pnlHistogramChart.Dock = DockStyle.Fill;
            pnlHistogramChart.Location = new Point(15, 55);
            pnlHistogramChart.Name = "pnlHistogramChart";
            pnlHistogramChart.Size = new Size(343, 433);
            pnlHistogramChart.TabIndex = 1;
            // 
            // lblRightTitle
            // 
            lblRightTitle.Dock = DockStyle.Top;
            lblRightTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRightTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblRightTitle.Location = new Point(15, 15);
            lblRightTitle.Name = "lblRightTitle";
            lblRightTitle.Size = new Size(343, 40);
            lblRightTitle.TabIndex = 0;
            lblRightTitle.Text = "Menu Sales (Last Month)";
            lblRightTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // InsightsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(tlpMain);
            Margin = new Padding(0);
            Name = "InsightsControl";
            Size = new Size(800, 600);
            tlpMain.ResumeLayout(false);
            tlpCharts.ResumeLayout(false);
            pnlLeftCard.ResumeLayout(false);
            pnlRightCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Label lblHeader;
        private TableLayoutPanel tlpCharts;
        private Panel pnlLeftCard;
        private Panel pnlRightCard;
        private Label lblLeftTitle;
        private Label lblRightTitle;
        private Panel pnlFrequencyChart;
        private Panel pnlHistogramChart;
    }
}