using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PoS
{
    public partial class TransactionControl : UserControl
    {
        private static readonly CultureInfo IdCulture = new CultureInfo("id-ID");

        private class MenuItem
        {
            public int IdMenu { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Stock { get; set; }

            public decimal FormattedPrice => Price < 1000 ? Price * 1000 : Price;

            public override string ToString()
            {
                return $"{Name} - {FormattedPrice.ToString("N0", IdCulture)} (Stock: {Stock})";
            }
        }

        private class CartItem
        {
            public int IdMenu { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public decimal Subtotal => Price * Quantity;
        }

        private readonly string currentUsername;
        private int cashierId = 1;
        private string cashierName = "Cashier";
        private readonly List<CartItem> cartList = new List<CartItem>();

        public TransactionControl(string username)
        {
            InitializeComponent();
            currentUsername = username;
        }

        public TransactionControl() : this("")
        {
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ResolveCashierInfo();
            LoadMenuItems();
            UpdateCartUI();
        }

        private void ResolveCashierInfo()
        {
            if (string.IsNullOrEmpty(currentUsername)) return;

            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id_cashier, cashier_name FROM cashier WHERE username = @username LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", currentUsername);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cashierId = Convert.ToInt32(reader["id_cashier"]);
                                cashierName = reader["cashier_name"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to resolve cashier details: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMenuItems()
        {
            cmbMenu.Items.Clear();
            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id_menu, menu_name, price, stock FROM menu ORDER BY menu_name ASC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbMenu.Items.Add(new MenuItem
                            {
                                IdMenu = Convert.ToInt32(reader["id_menu"]),
                                Name = reader["menu_name"].ToString(),
                                Price = Convert.ToDecimal(reader["price"]),
                                Stock = Convert.ToInt32(reader["stock"])
                            });
                        }
                    }
                }

                if (cmbMenu.Items.Count > 0)
                {
                    cmbMenu.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load menu list: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetCurrentStock(int idMenu)
        {
            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT stock FROM menu WHERE id_menu = @id LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idMenu);
                        object result = cmd.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int stock))
                        {
                            return stock;
                        }
                    }
                }
            }
            catch
            {
            }
            return 0;
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedItem is not MenuItem selectedMenu)
            {
                MessageBox.Show("Please select an item first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity (minimum 1).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            int availableStock = GetCurrentStock(selectedMenu.IdMenu);
            CartItem existing = cartList.Find(c => c.IdMenu == selectedMenu.IdMenu);
            int currentCartQty = existing != null ? existing.Quantity : 0;
            int requestedTotal = currentCartQty + qty;

            if (availableStock <= 0)
            {
                MessageBox.Show($"Item '{selectedMenu.Name}' is out of stock.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (requestedTotal > availableStock)
            {
                MessageBox.Show($"Insufficient stock for '{selectedMenu.Name}'.\nAvailable stock: {availableStock}\nAlready in cart: {currentCartQty}", "Stock Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                cartList.Add(new CartItem
                {
                    IdMenu = selectedMenu.IdMenu,
                    Name = selectedMenu.Name,
                    Price = selectedMenu.FormattedPrice,
                    Quantity = qty
                });
            }

            txtQuantity.Text = "1";
            UpdateCartUI();
        }

        private (decimal Subtotal, decimal Tax, decimal GrandTotal) CalculateTotals()
        {
            decimal subtotal = 0;
            foreach (var item in cartList)
            {
                subtotal += item.Subtotal;
            }

            decimal tax = subtotal * 0.10m;
            decimal grandTotal = subtotal + tax;

            return (subtotal, tax, grandTotal);
        }

        private void UpdateCartUI()
        {
            dgvSummary.Rows.Clear();

            foreach (var item in cartList)
            {
                dgvSummary.Rows.Add(
                    item.Name,
                    item.Quantity,
                    $"Rp {item.Price.ToString("N0", IdCulture)}",
                    $"Rp {item.Subtotal.ToString("N0", IdCulture)}"
                );
            }

            var totals = CalculateTotals();
            lblTotalAmount.Text = $"Rp {totals.GrandTotal.ToString("N0", IdCulture)}";
            btnCheckout.Enabled = cartList.Count > 0;
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cartList.Count == 0) return;

            var totals = CalculateTotals();
            long newTransactionId = 0;
            DateTime transactionTime = DateTime.Now;

            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();
                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string headerQuery = "INSERT INTO header_transaction (transaction_date, total_price, id_cashier) " +
                                                 "VALUES (@date, @total, @cashier); SELECT LAST_INSERT_ID();";

                            using (MySqlCommand cmdHeader = new MySqlCommand(headerQuery, conn, transaction))
                            {
                                cmdHeader.Parameters.AddWithValue("@date", transactionTime);
                                cmdHeader.Parameters.AddWithValue("@total", totals.GrandTotal);
                                cmdHeader.Parameters.AddWithValue("@cashier", cashierId);
                                newTransactionId = Convert.ToInt64(cmdHeader.ExecuteScalar());
                            }

                            string detailQuery = "INSERT INTO detail_transaction (id_transaction, id_menu, quantity, subtotal) " +
                                                 "VALUES (@transId, @menuId, @qty, @subtotal)";

                            string updateStockQuery = "UPDATE menu SET stock = stock - @qty WHERE id_menu = @menuId AND stock >= @qty";

                            foreach (var item in cartList)
                            {
                                using (MySqlCommand cmdStock = new MySqlCommand(updateStockQuery, conn, transaction))
                                {
                                    cmdStock.Parameters.AddWithValue("@qty", item.Quantity);
                                    cmdStock.Parameters.AddWithValue("@menuId", item.IdMenu);
                                    int rowsAffected = cmdStock.ExecuteNonQuery();
                                    if (rowsAffected == 0)
                                    {
                                        throw new Exception($"Stock for '{item.Name}' is no longer sufficient to complete the checkout.");
                                    }
                                }

                                using (MySqlCommand cmdDetail = new MySqlCommand(detailQuery, conn, transaction))
                                {
                                    cmdDetail.Parameters.AddWithValue("@transId", newTransactionId);
                                    cmdDetail.Parameters.AddWithValue("@menuId", item.IdMenu);
                                    cmdDetail.Parameters.AddWithValue("@qty", item.Quantity);
                                    cmdDetail.Parameters.AddWithValue("@subtotal", item.Subtotal);
                                    cmdDetail.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                LoadMenuItems();
                ShowReceiptPopup(newTransactionId, transactionTime, totals.Subtotal, totals.Tax, totals.GrandTotal);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to complete transaction: {ex.Message}", "Transaction Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowReceiptPopup(long transactionId, DateTime date, decimal subtotal, decimal tax, decimal grandTotal)
        {
            string dividerDouble = "==================================";
            string dividerSingle = "----------------------------------";
            string transactionCode = $"TRX-{date:yyyyMMdd}-{transactionId:D3}";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(dividerDouble);
            sb.AppendLine("           COFFEE & BREAD         ");
            sb.AppendLine(dividerDouble);
            sb.AppendLine($"Transaction No : {transactionCode}");
            sb.AppendLine($"Date           : {date:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Cashier        : {cashierName}");
            sb.AppendLine(dividerSingle);
            sb.AppendLine(string.Format("{0,-13} {1,3}  {2,7}  {3,7}", "Item", "Qty", "Price", "Total"));
            sb.AppendLine(dividerSingle);

            foreach (var item in cartList)
            {
                string name = item.Name.Length > 13 ? item.Name.Substring(0, 11) + ".." : item.Name;
                string price = item.Price.ToString("N0", IdCulture);
                string sub = item.Subtotal.ToString("N0", IdCulture);

                sb.AppendLine(string.Format("{0,-13} {1,3}  {2,7}  {3,7}", name, item.Quantity, price, sub));
            }

            sb.AppendLine(dividerSingle);
            sb.AppendLine(string.Format("{0,-14} : Rp {1,11}", "Subtotal", subtotal.ToString("N0", IdCulture)));
            sb.AppendLine(string.Format("{0,-14} : Rp {1,11}", "Tax (10%)", tax.ToString("N0", IdCulture)));
            sb.AppendLine(string.Format("{0,-14} : Rp {1,11}", "TOTAL DUE", grandTotal.ToString("N0", IdCulture)));
            sb.AppendLine(dividerDouble);

            rtbReceipt.Text = sb.ToString();

            pnlDimOverlay.BringToFront();
            pnlDimOverlay.Visible = true;
        }

        private void btnCloseReceipt_Click(object sender, EventArgs e)
        {
            pnlDimOverlay.Visible = false;

            cartList.Clear();
            UpdateCartUI();
            LoadMenuItems();
            txtQuantity.Text = "1";
        }
    }
}