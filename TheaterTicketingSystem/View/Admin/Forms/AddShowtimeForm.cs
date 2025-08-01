using Dapper;
using DevExpress.CodeParser;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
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
using TheaterTicketingSystem.View.Admin.UserControl;

namespace TheaterTicketingSystem.View.Admin.Forms
{
    public partial class AddShowtimeForm : DevExpress.XtraEditors.XtraForm
    {

        private ManageShowtimeUC _parentUC;

        public AddShowtimeForm()
        {
            InitializeComponent();
            this.Load += AddShowtimeForm_Load;
        }

        #region Funtions
        private void AddShowtimeForm_Load(object sender, EventArgs e)
        {
            floatingLabel();
            LoadMovies();
            LoadHalls();
        }

        public AddShowtimeForm(ManageShowtimeUC parentUC)
        {
            InitializeComponent();
            _parentUC = parentUC;
            this.Load += AddShowtimeForm_Load;
        }

        private void floatingLabel()
        {
            comboBoxEditMovie.EditValue = null;
            comboBoxEditHall.EditValue = null;
            dateEditShowtimeDate.EditValue = null;
            timeEditStartTime.EditValue = null;
            spinEditPrice.EditValue = null;

            comboBoxEditMovie.SetPlaceholder("Title");
            comboBoxEditHall.SetPlaceholder("Hall");
            dateEditShowtimeDate.SetPlaceholder("Showtime Date");
            timeEditStartTime.SetPlaceholder("Start Time");
            spinEditPrice.SetPlaceholder("Price");
        }
        private void LoadMovies()
        {
            using (var conn = new SqlConnection(new ConnectionString().connectionString))
            {
                var movies = conn.Query<Movie>("SELECT MovieID, Title FROM Movies WHERE IsActive = 1").ToList();
                comboBoxEditMovie.Properties.Items.Clear();
                foreach (var movie in movies)
                {
                    comboBoxEditMovie.Properties.Items.Add(new ComboBoxItem { Text = movie.Title, Value = movie.MovieID });
                }
            }
        }

        private void LoadHalls()
        {
            using (var conn = new SqlConnection(new ConnectionString().connectionString))
            {
                var halls = conn.Query<Hall>("SELECT HallID, HallName FROM Halls").ToList();
                comboBoxEditHall.Properties.Items.Clear();
                foreach (var hall in halls)
                {
                    comboBoxEditHall.Properties.Items.Add(new ComboBoxItem { Text = hall.HallName, Value = hall.HallID });
                }
            }
        }
        #endregion

        #region Event Handlers
        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void simpleButtonConfirmSave_Click(object sender, EventArgs e)
        {
            // TODO: ang time kay di mu load ig after ma add
            if (comboBoxEditMovie.SelectedItem is ComboBoxItem selectedMovie &&
                comboBoxEditHall.SelectedItem is ComboBoxItem selectedHall &&
                dateEditShowtimeDate.DateTime != null &&
                timeEditStartTime.Time != null)
            {
                int movieId = selectedMovie.Value;
                int hallId = selectedHall.Value;
                DateTime showtimeDate = dateEditShowtimeDate.DateTime.Date;
                TimeSpan startTime = timeEditStartTime.Time.TimeOfDay;
                decimal price = Convert.ToDecimal(spinEditPrice.Text);

                var newShowtime = new Showtime
                {
                    MovieID = movieId,
                    HallID = hallId,
                    ShowtimeDate = showtimeDate,
                    StartTime = startTime,
                    Price = price
                };

                using (var conn = new SqlConnection(new ConnectionString().connectionString))
                {
                    string query = @"INSERT INTO Showtimes (MovieID, HallID, ShowtimeDate, StartTime, Price)
                         VALUES (@MovieID, @HallID, @ShowtimeDate, @StartTime, @Price)";
                    conn.Execute(query, newShowtime);
                }

                _parentUC?.ReloadShowtimes();

                XtraMessageBox.Show("Showtime added successfully!");
                this.Close();
            }
            else
            {
                XtraMessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        

        public class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }
            public override string ToString() => Text;
        }
    }
}