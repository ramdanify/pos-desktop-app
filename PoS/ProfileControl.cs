using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PoS
{
    public partial class ProfileControl : UserControl
    {
        private readonly string currentUsername;

        public ProfileControl(string username)
        {
            InitializeComponent();
            currentUsername = username;
        }

        public ProfileControl() : this("")
        {
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!string.IsNullOrEmpty(currentUsername))
            {
                LoadProfileByUsername(currentUsername);
            }
        }

        private void LoadProfileByUsername(string username)
        {
            using (MySqlConnection conn = loginPage.GetConnection())
            {
                string query = "SELECT id_cashier, profile_picture, cashier_name, username, shift " +
                               "FROM cashier WHERE username = @username LIMIT 1";

                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblId.Text = $"ID: EMP-{Convert.ToInt32(reader["id_cashier"]):D3}";
                                lblName.Text = reader["cashier_name"].ToString();
                                lblUsername.Text = "@" + reader["username"].ToString();
                                string shift = reader["shift"]?.ToString()?.Trim();

                                if (string.Equals(shift, "daytime", StringComparison.OrdinalIgnoreCase))
                                {
                                    lblShift.Text = "Shift: 07:00 - 14:00";
                                }
                                else
                                {
                                    lblShift.Text = "Shift: 14:00 - 21:00";
                                }

                                if (!reader.IsDBNull(reader.GetOrdinal("profile_picture")))
                                {
                                    byte[] imgBytes = (byte[])reader["profile_picture"];
                                    if (imgBytes.Length > 0)
                                    {
                                        using (MemoryStream ms = new MemoryStream(imgBytes))
                                        {
                                            cashierPic.Image?.Dispose();
                                            cashierPic.Image = Image.FromStream(ms);
                                        }
                                    }
                                    else
                                    {
                                        cashierPic.Image = null;
                                    }
                                }
                                else
                                {
                                    cashierPic.Image = null;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Gagal memuat profil: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}