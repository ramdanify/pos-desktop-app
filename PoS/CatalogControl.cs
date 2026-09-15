using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PoS
{
    public partial class CatalogControl : UserControl
    {
        private static readonly CultureInfo IdCulture = new CultureInfo("id-ID");

        private class MenuData
        {
            public int IdMenu { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public decimal Price { get; set; }
            public int Stock { get; set; }
        }

        public CatalogControl()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadCatalog();
        }

        public void LoadCatalog()
        {
            flpCatalog.Controls.Clear();

            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id_menu, menu_name, category, price, stock FROM menu ORDER BY id_menu ASC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal priceVal = Convert.ToDecimal(reader["price"]);
                            if (priceVal < 1000) priceVal *= 1000;

                            MenuData data = new MenuData
                            {
                                IdMenu = Convert.ToInt32(reader["id_menu"]),
                                Name = reader["menu_name"].ToString(),
                                Category = reader["category"].ToString(),
                                Price = priceVal,
                                Stock = Convert.ToInt32(reader["stock"])
                            };

                            flpCatalog.Controls.Add(CreateProductCard(data));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load catalog: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            flpCatalog.Controls.Add(CreateAddCard());
        }

        private Panel CreateProductCard(MenuData item)
        {
            Panel card = new Panel
            {
                Size = new Size(215, 215),
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                Padding = new Padding(12)
            };

            Label lblItemName = new Label
            {
                Text = item.Name,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblItemCategory = new Label
            {
                Text = item.Category,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Top,
                Height = 20,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblItemPrice = new Label
            {
                Text = $"Rp {item.Price.ToString("N0", IdCulture)}",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 110, 253),
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel pnlStockControls = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.Transparent
            };

            Button btnMinus = new Button
            {
                Text = "-",
                Size = new Size(36, 36),
                Location = new Point(25, 4),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnMinus.FlatAppearance.BorderSize = 0;

            TextBox txtStockDisplay = new TextBox
            {
                Text = item.Stock.ToString(),
                Size = new Size(60, 36),
                Location = new Point(66, 9),
                TextAlign = HorizontalAlignment.Center,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtStockDisplay.KeyPress += txtNumeric_KeyPress;

            Button btnPlus = new Button
            {
                Text = "+",
                Size = new Size(36, 36),
                Location = new Point(131, 4),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPlus.FlatAppearance.BorderSize = 0;

            btnMinus.Click += (s, e) =>
            {
                if (int.TryParse(txtStockDisplay.Text, out int curStock) && curStock > 0)
                {
                    curStock--;
                    txtStockDisplay.Text = curStock.ToString();
                    UpdateStockDatabase(item.IdMenu, curStock);
                }
            };

            btnPlus.Click += (s, e) =>
            {
                if (int.TryParse(txtStockDisplay.Text, out int curStock))
                {
                    curStock++;
                    txtStockDisplay.Text = curStock.ToString();
                    UpdateStockDatabase(item.IdMenu, curStock);
                }
            };

            txtStockDisplay.Leave += (s, e) =>
            {
                if (int.TryParse(txtStockDisplay.Text, out int newStock) && newStock >= 0)
                {
                    UpdateStockDatabase(item.IdMenu, newStock);
                }
                else
                {
                    txtStockDisplay.Text = "0";
                    UpdateStockDatabase(item.IdMenu, 0);
                }
            };

            pnlStockControls.Controls.Add(btnMinus);
            pnlStockControls.Controls.Add(txtStockDisplay);
            pnlStockControls.Controls.Add(btnPlus);

            card.Controls.Add(pnlStockControls);
            card.Controls.Add(lblItemPrice);
            card.Controls.Add(lblItemCategory);
            card.Controls.Add(lblItemName);

            return card;
        }

        private Panel CreateAddCard()
        {
            Panel card = new Panel
            {
                Size = new Size(215, 215),
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                Padding = new Padding(8)
            };

            Button btnAddBig = new Button
            {
                Text = "+\nAdd Product",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(13, 110, 253),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAddBig.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
            btnAddBig.FlatAppearance.BorderSize = 2;
            btnAddBig.Click += (s, e) =>
            {
                txtName.Clear();
                txtCategory.Clear();
                txtPrice.Clear();
                txtStock.Clear();
                pnlDimOverlay.BringToFront();
                pnlDimOverlay.Visible = true;
                txtName.Focus();
            };

            card.Controls.Add(btnAddBig);
            return card;
        }

        private void UpdateStockDatabase(int idMenu, int newStock)
        {
            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE menu SET stock = @stock WHERE id_menu = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@stock", newStock);
                        cmd.Parameters.AddWithValue("@id", idMenu);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update stock: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string category = txtCategory.Text.Trim();
            string priceInput = txtPrice.Text.Trim();
            string stockInput = txtStock.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category) || string.IsNullOrEmpty(priceInput) || string.IsNullOrEmpty(stockInput))
            {
                MessageBox.Show("Please fill out all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(priceInput, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return;
            }

            if (!int.TryParse(stockInput, out int stock) || stock < 0)
            {
                MessageBox.Show("Please enter a valid stock quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStock.Focus();
                return;
            }

            try
            {
                using (MySqlConnection conn = loginPage.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO menu (menu_name, category, price, stock) VALUES (@name, @cat, @price, @stock)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@cat", category);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.ExecuteNonQuery();
                    }
                }

                pnlDimOverlay.Visible = false;
                LoadCatalog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add product: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCloseModal_Click(object sender, EventArgs e)
        {
            pnlDimOverlay.Visible = false;
        }

        private void txtNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}