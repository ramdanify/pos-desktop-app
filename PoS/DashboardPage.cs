using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PoS
{
    public partial class DashboardPage : Form
    {
        public DashboardPage()
        {
            InitializeComponent();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BringToFront();
        }

        private void SwitchPage(UserControl page)
        {
            mainPanel.Controls.Clear();
            page.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(page);
            page.BringToFront();
        }

        private void HighlightActiveButton(Button activeButton)
        {
            Button[] navButtons = { btnProfile, btnInsights, btnTransaction, btnCatalog, btnHistory };

            foreach (Button btn in navButtons)
            {
                if (btn == activeButton)
                {
                    btn.BackColor = Color.FromArgb(235, 240, 255);
                    btn.ForeColor = Color.FromArgb(13, 110, 253);
                }
                else
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.DimGray;
                }
            }
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            SwitchPage(new ProfileControl());
            HighlightActiveButton(btnProfile);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                loginPage login = new loginPage();
                login.Show();
                this.Dispose();
            }
        }

        private void DashboardPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}