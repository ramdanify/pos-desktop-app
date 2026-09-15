using System;
using System.Drawing;
using System.Windows.Forms;

namespace PoS
{
    public partial class DashboardPage : Form
    {
        public string CurrentUsername { get; private set; }

        public DashboardPage(string username)
        {
            InitializeComponent();
            CurrentUsername = username;

            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BringToFront();
            SwitchPage(new ProfileControl(CurrentUsername));
            HighlightActiveButton(btnProfile);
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
            SwitchPage(new ProfileControl(CurrentUsername));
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

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInsights_Click(object sender, EventArgs e)
        {
            SwitchPage(new InsightsControl());
            HighlightActiveButton(btnInsights);
        }

        private void btnTransaction_Click(object sender, EventArgs e)
        {
            SwitchPage(new TransactionControl(CurrentUsername));
            HighlightActiveButton(btnTransaction);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            SwitchPage(new HistoryControl());
            HighlightActiveButton(btnHistory);
        }

        private void btnCatalog_Click(object sender, EventArgs e)
        {
            SwitchPage(new CatalogControl());
            HighlightActiveButton(btnCatalog);
        }
    }
}