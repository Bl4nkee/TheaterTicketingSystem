using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheaterTicketingSystem.Forms;
using TheaterTicketingSystem.View.Admin.UserControl;

namespace TheaterTicketingSystem.View.Admin.Forms
{
    public partial class AdminDashboardForm : DevExpress.XtraEditors.XtraForm
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
            this.Load += AdminDashboardForm_Load;

        }

        #region Functions   
        private void LoadManageMovies()
        {
            panelForUC.Controls.Clear();

            ManageMoviesUC manageMovies = new ManageMoviesUC();
            manageMovies.Dock = DockStyle.Fill;
            panelForUC.Controls.Add(manageMovies);
        }
        #endregion

        #region Event Handlers   
        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            LoadManageMovies();
        }

        private void buttonManageMovies_Click(object sender, EventArgs e)
        {
            LoadManageMovies();
        }

        private void buttonManageShowtimes_Click(object sender, EventArgs e)
        {
            panelForUC.Controls.Clear();

            ManageShowtimeUC manageShowtimeUC = new ManageShowtimeUC();
            manageShowtimeUC.Dock = DockStyle.Fill;
            panelForUC.Controls.Add(manageShowtimeUC);
        }

        private void buttonManageHallsAndSeats_Click(object sender, EventArgs e)
        {
            panelForUC.Controls.Clear();
            ManageHallsAndSeatsUC manageHallsAndSeatsUC = new ManageHallsAndSeatsUC();
            manageHallsAndSeatsUC.Dock = DockStyle.Fill;
            panelForUC.Controls.Add(manageHallsAndSeatsUC);
        }
        private void buttonManageUsers_Click(object sender, EventArgs e)
        {
            panelForUC.Controls.Clear();
            ManageUsersUC manageUsersUC = new ManageUsersUC();
            manageUsersUC.Dock = DockStyle.Fill;
            panelForUC.Controls.Add(manageUsersUC);
        }

        private void buttonViewLogs_Click(object sender, EventArgs e)
        {
            panelForUC.Controls.Clear();
            UserLogsUC userLogsUC = new UserLogsUC();
            userLogsUC.Dock = DockStyle.Fill;
            panelForUC.Controls.Add(userLogsUC);
        }

        private void buttonReportsAndAnalytics_Click(object sender, EventArgs e)
        {
            panelForUC.Controls.Clear();
            ReportsUC reportsUC = new ReportsUC();
            reportsUC.Dock = DockStyle.Fill;
            panelForUC.Controls.Add(reportsUC);
        }

        private void buttonSignOut_Click(object sender, EventArgs e)
        {
            DialogResult result = XtraMessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();

                System.Windows.Forms.Form parentForm = this.FindForm();
                if (parentForm != null)
                {
                    parentForm.Close();
                }
            }
        }
        #endregion


    }
}