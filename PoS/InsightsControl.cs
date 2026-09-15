using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PoS
{
    public partial class InsightsControl : UserControl
    {
        // Data dinamis dari Database
        private List<string> freqLabels = new List<string>();
        private List<int> freqValues = new List<int>();

        private List<string> menuLabels = new List<string>();
        private List<int> menuValues = new List<int>();

        public InsightsControl()
        {
            InitializeComponent();

            pnlFrequencyChart.Paint += PnlFrequencyChart_Paint;
            pnlFrequencyChart.Resize += (s, e) => pnlFrequencyChart.Invalidate();

            pnlHistogramChart.Paint += PnlHistogramChart_Paint;
            pnlHistogramChart.Resize += (s, e) => pnlHistogramChart.Invalidate();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadInsightData();
        }

        public void LoadInsightData()
        {
            freqLabels.Clear();
            freqValues.Clear();
            menuLabels.Clear();
            menuValues.Clear();

            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();

                    // 1. Ambil frekuensi transaksi 7 hari terakhir
                    string freqQuery = @"
                        SELECT 
                            DATE_FORMAT(transaction_date, '%d/%m') AS t_date,
                            COUNT(id_transaction) AS total_customer
                        FROM header_transaction
                        WHERE transaction_date >= DATE_SUB(CURDATE(), INTERVAL 6 DAY)
                        GROUP BY DATE(transaction_date), t_date
                        ORDER BY DATE(transaction_date) ASC;";

                    using (MySqlCommand cmd = new MySqlCommand(freqQuery, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            freqLabels.Add(reader["t_date"].ToString());
                            freqValues.Add(Convert.ToInt32(reader["total_customer"]));
                        }
                    }

                    // 2. Ambil Top 5 Menu terlaris 1 bulan terakhir
                    string menuQuery = @"
                        SELECT 
                            m.menu_name, 
                            IFNULL(SUM(dt.quantity), 0) AS total_sold
                        FROM detail_transaction dt
                        JOIN header_transaction ht ON dt.id_transaction = ht.id_transaction
                        JOIN menu m ON dt.id_menu = m.id_menu
                        WHERE ht.transaction_date >= DATE_SUB(NOW(), INTERVAL 1 MONTH)
                        GROUP BY m.id_menu, m.menu_name
                        ORDER BY total_sold DESC
                        LIMIT 5;";

                    using (MySqlCommand cmd = new MySqlCommand(menuQuery, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            menuLabels.Add(reader["menu_name"].ToString());
                            menuValues.Add(Convert.ToInt32(reader["total_sold"]));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal mengambil data insight: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Refresh tampilan canvas chart
            pnlFrequencyChart.Invalidate();
            pnlHistogramChart.Invalidate();
        }

        // --- Render Line Chart (Frequent of Customer) ---
        private void PnlFrequencyChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = pnlFrequencyChart.Width;
            int h = pnlFrequencyChart.Height;
            int pad = 40;

            if (w <= pad * 2 || h <= pad * 2) return;

            using (Pen gridPen = new Pen(Color.FromArgb(226, 232, 240), 1))
            using (Pen linePen = new Pen(Color.FromArgb(59, 130, 246), 3))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (Brush dotBrush = new SolidBrush(Color.FromArgb(37, 99, 235)))
            using (Font font = new Font("Segoe UI", 9F))
            {
                // Grid garis horizontal acuan
                for (int i = 0; i <= 4; i++)
                {
                    float y = pad + i * (h - pad * 2) / 4f;
                    g.DrawLine(gridPen, pad, y, w - pad, y);
                }

                if (freqValues.Count == 0)
                {
                    string noData = "Belum ada transaksi 7 hari terakhir";
                    SizeF sz = g.MeasureString(noData, font);
                    g.DrawString(noData, font, textBrush, (w - sz.Width) / 2, (h - sz.Height) / 2);
                    return;
                }

                // Cari nilai tertinggi untuk skala vertikal
                int maxVal = 5;
                foreach (int v in freqValues)
                {
                    if (v > maxVal) maxVal = v;
                }

                PointF[] points = new PointF[freqValues.Count];
                float stepX = (freqValues.Count > 1) ? (w - pad * 2) / (float)(freqValues.Count - 1) : 0;

                for (int i = 0; i < freqValues.Count; i++)
                {
                    float x = (freqValues.Count > 1) ? (pad + i * stepX) : (w / 2f);
                    float y = (h - pad) - ((float)freqValues[i] / maxVal) * (h - pad * 2);
                    points[i] = new PointF(x, y);

                    // Tanggal di bawah
                    SizeF txtSize = g.MeasureString(freqLabels[i], font);
                    g.DrawString(freqLabels[i], font, textBrush, x - (txtSize.Width / 2), h - pad + 10);

                    // Angka pelanggan di atas titik
                    string valText = freqValues[i].ToString();
                    SizeF valSize = g.MeasureString(valText, font);
                    g.DrawString(valText, font, textBrush, x - (valSize.Width / 2), y - 20);
                }

                if (points.Length > 1)
                {
                    g.DrawLines(linePen, points);
                }

                foreach (PointF pt in points)
                {
                    g.FillEllipse(dotBrush, pt.X - 5, pt.Y - 5, 10, 10);
                    g.FillEllipse(Brushes.White, pt.X - 2, pt.Y - 2, 4, 4);
                }
            }
        }

        // --- Render Histogram (Menu Sales Last Month) ---
        private void PnlHistogramChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = pnlHistogramChart.Width;
            int h = pnlHistogramChart.Height;
            int pad = 40;

            if (w <= pad * 2 || h <= pad * 2) return;

            using (Pen gridPen = new Pen(Color.FromArgb(226, 232, 240), 1))
            using (Brush barBrush = new SolidBrush(Color.FromArgb(79, 70, 229)))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (Font font = new Font("Segoe UI", 8.5F))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float y = pad + i * (h - pad * 2) / 4f;
                    g.DrawLine(gridPen, pad, y, w - pad, y);
                }

                if (menuValues.Count == 0)
                {
                    string noData = "Belum ada penjualan 1 bulan terakhir";
                    SizeF sz = g.MeasureString(noData, font);
                    g.DrawString(noData, font, textBrush, (w - sz.Width) / 2, (h - sz.Height) / 2);
                    return;
                }

                int maxVal = 5;
                foreach (int v in menuValues)
                {
                    if (v > maxVal) maxVal = v;
                }

                float slotWidth = (w - pad * 2) / (float)menuValues.Count;
                float barWidth = Math.Min(50f, slotWidth * 0.55f);

                for (int i = 0; i < menuValues.Count; i++)
                {
                    float barHeight = ((float)menuValues[i] / maxVal) * (h - pad * 2);
                    float x = pad + (i * slotWidth) + (slotWidth - barWidth) / 2;
                    float y = (h - pad) - barHeight;

                    // Gambar Bar Histogram
                    g.FillRectangle(barBrush, x, y, barWidth, barHeight);

                    // Angka total qty di atas bar
                    string qty = menuValues[i].ToString();
                    SizeF qtySize = g.MeasureString(qty, font);
                    g.DrawString(qty, font, textBrush, x + (barWidth - qtySize.Width) / 2, y - 18);

                    // Nama Menu di bawah sumbu X (dipotong jika terlalu panjang)
                    string displayName = menuLabels[i].Length > 8 ? menuLabels[i].Substring(0, 7) + ".." : menuLabels[i];
                    SizeF txtSize = g.MeasureString(displayName, font);
                    g.DrawString(displayName, font, textBrush, x + (barWidth - txtSize.Width) / 2, h - pad + 10);
                }
            }
        }
    }
}