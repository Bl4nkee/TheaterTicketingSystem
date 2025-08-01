using DevExpress.XtraEditors;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using Dapper;
using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;
using TheaterTicketingSystem.View.Admin.UserControl;

namespace TheaterTicketingSystem.View.Admin.Forms
{
    public partial class EditShowtime : DevExpress.XtraEditors.XtraForm
    {
        private Showtime _showtime;
        private ManageShowtimeUC _parent;
        public EditShowtime(Showtime showtime, ManageShowtimeUC parent)
        {
            InitializeComponent();
            _showtime = showtime;
            _parent = parent;

            this.Load += EditShowtime_Load;
        }

        private void EditShowtime_Load(object sender, EventArgs e)
        {
            // load data into UI
            comboBoxEditMovie.Text = _showtime.MovieID.ToString();
            comboBoxEditHall.Text = _showtime.HallID.ToString();
            dateEditShowtimeDate.EditValue = _showtime.ShowtimeDate;
            timeEditStartTime.EditValue = DateTime.Today + _showtime.StartTime;
            spinEditPrice.Text = _showtime.Price.ToString("0.00");
        }

        private void simpleButtonConfirmSave_Click(object sender, EventArgs e)
        {
            try
            {
                // validate & get updated values
                int movieId = int.Parse(comboBoxEditMovie.Text.Trim());
                int hallId = int.Parse(comboBoxEditHall.Text.Trim());
                DateTime showDate = dateEditShowtimeDate.DateTime.Date;
                TimeSpan startTime = ((DateTime)timeEditStartTime.EditValue).TimeOfDay;
                decimal price = decimal.Parse(spinEditPrice.Text.Trim());

                ConnectionString cs = new ConnectionString();
                using (var conn = new SqlConnection(cs.connectionString))
                {
                    string updateQuery = @"
                                        UPDATE Showtimes
                                        SET MovieID = @MovieID,
                                            HallID = @HallID,
                                            ShowtimeDate = @ShowtimeDate,
                                            StartTime = @StartTime,
                                            Price = @Price
                                        WHERE ShowtimeID = @ShowtimeID";

                    conn.Execute(updateQuery, new
                    {
                        MovieID = movieId,
                        HallID = hallId,
                        ShowtimeDate = showDate,
                        StartTime = startTime,
                        Price = price,
                        ShowtimeID = _showtime.ShowtimeID
                    });
                }

                XtraMessageBox.Show("Showtime updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _parent.ReloadShowtimes(); // refresh grid in ManageShowtimeUC
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Failed to update showtime: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}