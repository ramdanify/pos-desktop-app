using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PoS
{
    public partial class HistoryControl : UserControl
    {
        private static readonly CultureInfo IdCulture = new CultureInfo("id-ID");

        private class TransactionRecord
        {
            public long IdTransaction { get; set; }
            public DateTime Date { get; set; }
            public decimal TotalPrice { get; set; }
            public string CashierName { get; set; }
        }

        public HistoryControl()
        {
            InitializeComponent();
            flpHistory.Resize += (s, e) => AdjustRowWidths();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadTransactionHistory();
        }

        public void LoadTransactionHistory()
        {
            flpHistory.Controls.Clear();
            List<TransactionRecord> historyList = new List<TransactionRecord>();

            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            ht.id_transaction, 
                            ht.transaction_date, 
                            ht.total_price, 
                            IFNULL(c.cashier_name, 'Cashier') AS cashier_name
                        FROM header_transaction ht
                        LEFT JOIN cashier c ON ht.id_cashier = c.id_cashier
                        ORDER BY ht.transaction_date DESC;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            historyList.Add(new TransactionRecord
                            {
                                IdTransaction = Convert.ToInt64(reader["id_transaction"]),
                                Date = Convert.ToDateTime(reader["transaction_date"]),
                                TotalPrice = Convert.ToDecimal(reader["total_price"]),
                                CashierName = reader["cashier_name"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load history: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (historyList.Count == 0)
            {
                Label lblEmpty = new Label
                {
                    Text = "No transaction history available.",
                    Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    AutoSize = true,
                    Margin = new Padding(10)
                };
                flpHistory.Controls.Add(lblEmpty);
                return;
            }

            foreach (var record in historyList)
            {
                flpHistory.Controls.Add(CreateTransactionRow(record));
            }

            AdjustRowWidths();
        }

        private Panel CreateTransactionRow(TransactionRecord record)
        {
            int rowWidth = Math.Max(500, flpHistory.ClientSize.Width - 45);

            Panel rowPanel = new Panel
            {
                Width = rowWidth,
                Height = 65,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(15, 10, 15, 10)
            };

            Button btnReceipt = new Button
            {
                Text = "Receipt",
                Width = 95,
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnReceipt.FlatAppearance.BorderSize = 0;
            btnReceipt.Click += (s, e) => ShowHistoryReceipt(record);

            Panel pnlInfo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            string transCode = $"TRX-{record.Date:yyyyMMdd}-{record.IdTransaction:D3}";

            Label lblCodeAndTime = new Label
            {
                Text = $"{transCode}   •   {record.Date:dd/MM/yyyy HH:mm}",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblDetails = new Label
            {
                Text = $"Total: Rp {record.TotalPrice.ToString("N0", IdCulture)}   |   Cashier: {record.CashierName}",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Bottom,
                Height = 20,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlInfo.Controls.Add(lblCodeAndTime);
            pnlInfo.Controls.Add(lblDetails);

            rowPanel.Controls.Add(pnlInfo);
            rowPanel.Controls.Add(btnReceipt);

            return rowPanel;
        }

        private void AdjustRowWidths()
        {
            int targetWidth = flpHistory.ClientSize.Width - 45;
            if (targetWidth < 300) return;

            foreach (Control ctrl in flpHistory.Controls)
            {
                if (ctrl is Panel pnl)
                {
                    pnl.Width = targetWidth;
                }
            }
        }

        private void ShowHistoryReceipt(TransactionRecord record)
        {
            List<(string Name, int Qty, decimal Price, decimal Subtotal)> items = new List<(string, int, decimal, decimal)>();

            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT m.menu_name, m.price, dt.quantity, dt.subtotal 
                        FROM detail_transaction dt
                        JOIN menu m ON dt.id_menu = m.id_menu
                        WHERE dt.id_transaction = @transId;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@transId", record.IdTransaction);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string name = reader["menu_name"].ToString();
                                decimal price = Convert.ToDecimal(reader["price"]);
                                if (price < 1000) price *= 1000;

                                int qty = Convert.ToInt32(reader["quantity"]);
                                decimal subtotal = Convert.ToDecimal(reader["subtotal"]);
                                if (subtotal < 1000) subtotal = price * qty;

                                items.Add((name, qty, price, subtotal));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to fetch receipt details: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal subtotalSum = 0;
            foreach (var item in items) subtotalSum += item.Subtotal;
            decimal tax = subtotalSum * 0.10m;
            decimal totalDue = record.TotalPrice;

            string dividerDouble = "==================================";
            string dividerSingle = "----------------------------------";
            string transactionCode = $"TRX-{record.Date:yyyyMMdd}-{record.IdTransaction:D3}";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(dividerDouble);
            sb.AppendLine("           COFFEE & BREAD         ");
            sb.AppendLine(dividerDouble);
            sb.AppendLine($"Transaction No : {transactionCode}");
            sb.AppendLine($"Date           : {record.Date:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Cashier        : {record.CashierName}");
            sb.AppendLine(dividerSingle);
            sb.AppendLine(string.Format("{0,-13} {1,3}  {2,7}  {3,7}", "Item", "Qty", "Price", "Total"));
            sb.AppendLine(dividerSingle);

            foreach (var item in items)
            {
                string name = item.Name.Length > 13 ? item.Name.Substring(0, 11) + ".." : item.Name;
                string price = item.Price.ToString("N0", IdCulture);
                string sub = item.Subtotal.ToString("N0", IdCulture);

                sb.AppendLine(string.Format("{0,-13} {1,3}  {2,7}  {3,7}", name, item.Qty, price, sub));
            }

            sb.AppendLine(dividerSingle);
            sb.AppendLine(string.Format("{0,-14} : Rp {1,11}", "Subtotal", subtotalSum.ToString("N0", IdCulture)));
            sb.AppendLine(string.Format("{0,-14} : Rp {1,11}", "Tax (10%)", tax.ToString("N0", IdCulture)));
            sb.AppendLine(string.Format("{0,-14} : Rp {1,11}", "TOTAL DUE", totalDue.ToString("N0", IdCulture)));
            sb.AppendLine(dividerDouble);

            rtbReceipt.Text = sb.ToString();

            pnlDimOverlay.BringToFront();
            pnlDimOverlay.Visible = true;
        }

        private void btnCloseReceipt_Click(object sender, EventArgs e)
        {
            pnlDimOverlay.Visible = false;
        }

        private void lblHeader_Click(object sender, EventArgs e)
        {

        }
    }
}