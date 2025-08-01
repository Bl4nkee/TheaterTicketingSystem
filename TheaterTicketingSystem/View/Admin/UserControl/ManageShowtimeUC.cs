using Dapper;
using DevExpress.CodeParser;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;
using TheaterTicketingSystem.View.Admin.Forms;

namespace TheaterTicketingSystem.View.Admin.UserControl
{
    public partial class ManageShowtimeUC : DevExpress.XtraEditors.XtraUserControl
    {
        public ManageShowtimeUC()
        {
            InitializeComponent();
            LoadShowtimes();
            this.Load += ManageShowtimeUC_Load;
        }

        #region Functions

        private void DeleteShowtime(int showtimeId)
        {
            using (var conn = new SqlConnection(new ConnectionString().connectionString))
            {
                conn.Execute("DELETE FROM Showtimes WHERE ShowtimeID = @ShowtimeID", new { ShowtimeID = showtimeId });
            }
        }

        private void LoadShowtimes()
        {
            try
            {
                using (var conn = new SqlConnection(new ConnectionString().connectionString))
                {
                    string query = @"
                                    SELECT
                                    s.ShowtimeID,
                                    s.MovieID,
                                    m.Title AS MovieTitle,
                                    s.HallID,
                                    h.HallName,
                                    s.ShowtimeDate,
                                    s.StartTime,
                                    s.Price
                                    FROM Showtimes s
                                    INNER JOIN Movies m ON s.MovieID = m.MovieID
                                    INNER JOIN Halls h ON s.HallID = h.HallID";

                    var showtimes = conn.Query<Showtime>(query).ToList();

                    gridControlManageShowtimes.DataSource = showtimes;
                    gridViewManageShowtimes.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Failed to load showtimes: " + ex.Message);
            }
        }

        // ireload after pag add sa showtime
        public void ReloadShowtimes()
        {
            using (var conn = new SqlConnection(new ConnectionString().connectionString))
            {
                string query = @"
                                SELECT s.ShowtimeID, s.MovieID, s.HallID, s.ShowtimeDate, s.StartTime, s.Price,
                                m.Title AS MovieTitle,
                                h.HallName
                                FROM Showtimes s
                                JOIN Movies m ON s.MovieID = m.MovieID
                                JOIN Halls h ON s.HallID = h.HallID";

                var showtimes = conn.Query<dynamic>(query).ToList();

                gridControlManageShowtimes.DataSource = showtimes;
                gridViewManageShowtimes.BestFitColumns();
            }
        }

        #endregion

        #region Event Handlers

        private void ManageShowtimeUC_Load(object sender, EventArgs e)
        {
            repositoryItemButtonEditActions.ButtonClick -= repositoryItemButtonEditActions_ButtonClick;
            repositoryItemButtonEditActions.ButtonClick += repositoryItemButtonEditActions_ButtonClick;
        }

        private void repositoryItemButtonEditActions_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            var showtime = gridViewManageShowtimes.GetRow(gridViewManageShowtimes.FocusedRowHandle) as Showtime;
            if (showtime == null) return;

            if (e.Button.Index == 0) // Edit
            {
                XtraMessageBox.Show("Edit Showtime: " + showtime.ShowtimeID);
                // TODO: Open EditShowtimeForm
            }
            else if (e.Button.Index == 1) // Delete
            {
                DialogResult result = XtraMessageBox.Show($"Are you sure you want to delete showtime for '{showtime.MovieTitle}'?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    DeleteShowtime(showtime.ShowtimeID);
                    LoadShowtimes();
                }
            }
        }

        private void simpleButtonAddShowtime_Click(object sender, EventArgs e)
        {
            AddShowtimeForm addShowtimeForm = new AddShowtimeForm(this); // 'this' refers to ManageShowtimeUC
            addShowtimeForm.ShowDialog();
        }

        #endregion


    }
}
