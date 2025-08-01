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
using System.Data.SqlClient;
using TheaterTicketingSystem.GlobalSettings;
using DevExpress.CodeParser;
using TheaterTicketingSystem.Models;
using TheaterTicketingSystem.View.Employee.Form;
using TheaterTicketingSystem.Forms;
using DevExpress.PivotGrid.Criteria;
using Dapper;
using TheaterTicketingSystem.View.Admin.UserControl;
using System.Globalization;
using System.IO;

namespace TheaterTicketingSystem.View.Employee.UserControl
{
    public partial class TicketBookingUC : DevExpress.XtraEditors.XtraUserControl
    {
        private List<Movie> movieList = new List<Movie>();
        private int selectedShowtimeId;

        private List<string> selectedSeats = new List<string>(); // tracks the seat labels the user clicked in HallAUC (e.g., "A1", "A2").
        private List<SeatModel> SaveSelectedSeats = new List<SeatModel>(); // this is a fully detailed model list of selected seats, including price, showtime ID, etc.

        private bool bookTicketIsActive = false;
        private bool isBookingMode = false; // Flag to track booking mode



        // TODO: ang movie nga dli active kay di ipakita 
        public TicketBookingUC()
        {
            InitializeComponent();
            LoadHalls();
            LoadMovies();

            simpleButtonBookTicket.Enabled = false;
            simpleButtonBookTicket.Appearance.BackColor = Color.FromArgb(51, 51, 51);
            simpleButtonBookTicket.Appearance.Options.UseBackColor = true;
        }

        private void TicketBookingUC_Load(object sender, EventArgs e)
        {

        }

        #region Functions
        private void LoadHalls()
        {
            ConnectionString cs = new ConnectionString();
            using (SqlConnection conn = new SqlConnection(cs.connectionString))
            {
                string query = "SELECT HallID, HallName FROM Halls";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    comboBoxEditSelectHall.Properties.Items.Clear();

                    while (reader.Read())
                    {
                        var hall = new Hall
                        {
                            HallID = Convert.ToInt32(reader["HallID"]),
                            HallName = reader["HallName"].ToString()
                        };
                        comboBoxEditSelectHall.Properties.Items.Add(hall);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Error loading halls: " + ex.Message);
                }
            }
        }

        private void LoadShowtimesForHallAndMovie(int movieId)
        {
            string hallName = comboBoxEditSelectHall.Text;

            if (string.IsNullOrEmpty(hallName))
                return;

            ConnectionString cs = new ConnectionString();
            using (SqlConnection conn = new SqlConnection(cs.connectionString))
            {
                string query = @"
            SELECT s.ShowtimeDate, s.StartTime
            FROM Showtimes s
            INNER JOIN Halls h ON s.HallID = h.HallID
            WHERE s.MovieID = @MovieID AND h.HallName = @HallName
            ORDER BY s.ShowtimeDate, s.StartTime";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MovieID", movieId);
                cmd.Parameters.AddWithValue("@HallName", hallName);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    comboBoxEditShowTime.Properties.Items.Clear();

                    while (reader.Read())
                    {
                        DateTime date = Convert.ToDateTime(reader["ShowtimeDate"]);
                        TimeSpan time = (TimeSpan)reader["StartTime"];

                        DateTime fullShowtime = date + time;
                        string formatted = fullShowtime.ToString("MMMM d, yyyy - h:mm tt");
                        comboBoxEditShowTime.Properties.Items.Add(formatted);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Error loading showtimes: " + ex.Message);
                }
            }
        }

        private async void LoadMovies()
        {
            ConnectionString cs = new ConnectionString();
            using (SqlConnection conn = new SqlConnection(cs.connectionString))
            {
                string query = "SELECT MovieID, Title, Genre FROM Movies WHERE IsActive = 1";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    await conn.OpenAsync();
                    SqlDataReader reader = await cmd.ExecuteReaderAsync();

                    comboBoxEditSelectMovie.Properties.Items.Clear();
                    movieList.Clear();

                    while (await reader.ReadAsync())
                    {
                        Movie movie = new Movie
                        {
                            MovieID = (int)reader["MovieID"],
                            Title = reader["Title"].ToString(),
                            Genre = reader["Genre"].ToString()
                        };

                        movieList.Add(movie);
                        comboBoxEditSelectMovie.Properties.Items.Add(movie.Title);
                    }

                    await reader.CloseAsync();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Error loading movies: " + ex.Message);
                }
            }
        }

        private void LoadShowtimes(int movieId)
        {
            ConnectionString cs = new ConnectionString();
            using (SqlConnection conn = new SqlConnection(cs.connectionString))
            {
                string query = @"
                    SELECT ShowtimeDate, StartTime
                    FROM Showtimes
                    WHERE MovieID = @MovieID
                    ORDER BY ShowtimeDate, StartTime";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MovieID", movieId);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    comboBoxEditShowTime.Properties.Items.Clear();

                    while (reader.Read())
                    {
                        DateTime date = Convert.ToDateTime(reader["ShowtimeDate"]);
                        TimeSpan time = (TimeSpan)reader["StartTime"];

                        DateTime fullShowtime = date + time;

                        string formatted = fullShowtime.ToString("MMMM d, yyyy - h:mm tt");
                        comboBoxEditShowTime.Properties.Items.Add(formatted);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Error loading showtimes: " + ex.Message);
                }
            }
        }
        private void CheckIfReadyToBook(System.Windows.Forms.UserControl hallUC)
        {
            // icheck if tanan combox kay na nay gi select
            bool allSelected =
            !string.IsNullOrWhiteSpace(comboBoxEditSelectMovie.Text) &&
            !string.IsNullOrWhiteSpace(comboBoxEditShowTime.Text) &&
            !string.IsNullOrWhiteSpace(comboBoxEditSelectHall.Text);


            if (allSelected)
            {
                simpleButtonBookTicket.Enabled = true;
                simpleButtonBookTicket.Appearance.BackColor = Color.FromArgb(0, 191, 99); // green

                if (hallUC != null)
                {
                    int showtimeId = GetSelectedShowtimeID();
                    string hallName = comboBoxEditSelectHall.Text.Trim();
                    UpdateSeatColors(showtimeId, hallUC, hallName);
                }
            }
            else
            {
                simpleButtonBookTicket.Enabled = false;
                simpleButtonBookTicket.Appearance.BackColor = Color.Gray;
            }
        }

        private void CheckIfReadyToBook()
        {
            // overload method in para di mag error ang uban
            var hallUC = panelHall.Controls.OfType<System.Windows.Forms.UserControl>().FirstOrDefault();
            CheckIfReadyToBook(hallUC);
        }

        private int GetSelectedShowtimeID()
        {
            // TODO: Study
            try
            {
                string movieTitle = comboBoxEditSelectMovie.Text;
                string showtimeText = comboBoxEditShowTime.Text; // e.g., "June 25, 2025 - 5:00 PM"
                string hallName = comboBoxEditSelectHall.Text;

                // try to parse the showtime string into a DateTime object
                // expected format: "June 27, 2025 - 7:30 PM"
                if (!DateTime.TryParseExact(showtimeText, "MMMM d, yyyy - h:mm tt",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime parsedDateTime))
                {
                    // if parsing fails, show an error message and return -1
                    XtraMessageBox.Show("Invalid showtime format.");
                    return -1;
                }

                int showtimeId = -1; // default value if not found

                ConnectionString cs = new ConnectionString();
                using (SqlConnection conn = new SqlConnection(cs.connectionString))
                {
                    // query to find the matching ShowtimeID
                    string query = @"
                                    SELECT s.ShowtimeID
                                    FROM Showtimes s
                                    INNER JOIN Movies m ON s.MovieID = m.MovieID
                                    INNER JOIN Halls h ON s.HallID = h.HallID
                                    WHERE m.Title = @Title AND h.HallName = @HallName
                                    AND s.ShowtimeDate = @Date AND s.StartTime = @Time";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Title", movieTitle);                // movie title from UI
                    cmd.Parameters.AddWithValue("@HallName", hallName);              // hall name from UI
                    cmd.Parameters.AddWithValue("@Date", parsedDateTime.Date);       // just the date part
                    cmd.Parameters.AddWithValue("@Time", parsedDateTime.TimeOfDay);  // just the time part

                    conn.Open();

                    object result = cmd.ExecuteScalar(); // get a single value (ShowtimeID)

                    // if a matching ShowtimeID is found, convert it to int
                    if (result != null)
                        showtimeId = Convert.ToInt32(result);
                }

                return showtimeId; // return the found ShowtimeID
            }
            catch (Exception ex)
            {
                // handle any unexpected errors and show the message
                XtraMessageBox.Show("Error getting ShowtimeID: " + ex.Message);
                return -1;
            }
        }

        private void UpdateSeatColors(int showtimeId, System.Windows.Forms.UserControl hallUC, string selectedHallName)
        {
            ConnectionString cs = new ConnectionString();

            using (SqlConnection conn = new SqlConnection(cs.connectionString))
            {
                string query = @"
                                SELECT s.SeatNumber, ss.StatusID
                                FROM Seats s
                                LEFT JOIN ShowtimeSeats ss ON s.SeatID = ss.SeatID AND ss.ShowtimeID = @ShowtimeID
                                WHERE s.HallID = (SELECT HallID FROM Halls WHERE HallName = @HallName)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ShowtimeID", showtimeId);
                cmd.Parameters.AddWithValue("@HallName", selectedHallName);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    // TODO: study
                    while (reader.Read())
                    {
                        string seatNumber = reader["SeatNumber"].ToString();
                        int statusId = reader["StatusID"] != DBNull.Value ? Convert.ToInt32(reader["StatusID"]) : 1;
                        var buttonName = "buttonSeat" + seatNumber;
                        var seatButton = hallUC.Controls.Find(buttonName, true).FirstOrDefault() as Button;

                        if (seatButton != null)
                        {
                            switch (statusId)
                            {
                                case 1:
                                    seatButton.BackColor = Color.FromArgb(0, 191, 99);
                                    seatButton.Enabled = true;
                                    break;
                                case 2:
                                    seatButton.Enabled = !bookTicketIsActive;
                                    seatButton.BackColor = bookTicketIsActive ? Color.FromArgb(37, 37, 37) : Color.FromArgb(255, 222, 89);
                                    break;
                                case 3:
                                    seatButton.Enabled = !bookTicketIsActive;
                                    seatButton.BackColor = bookTicketIsActive ? Color.FromArgb(37, 37, 37) : Color.FromArgb(255, 49, 49);
                                    break;
                            }
                        }
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Error updating seat colors: " + ex.Message);
                }
            }
        }

        private void bookTicketFocus()
        {
            simpleButtonBookTicket.Text = "SAVE";
            comboBoxEditSelectHall.Enabled = false;
            comboBoxEditShowTime.Enabled = false;
            comboBoxEditSelectMovie.Enabled = false;
            buttonActivityLog.Enabled = false;
            buttonShowtimeOverview.Enabled = false;
            buttonSignOut.Enabled = false;
            buttonTicketBooking.Enabled = false;
        }

        private void bookTicketFocusCancel()
        {
            simpleButtonBookTicket.Text = "BOOK TICKET";
            comboBoxEditSelectHall.Enabled = true;
            comboBoxEditShowTime.Enabled = true;
            comboBoxEditSelectMovie.Enabled = true;
            buttonActivityLog.Enabled = true;
            buttonShowtimeOverview.Enabled = true;
            buttonSignOut.Enabled = true;
            buttonTicketBooking.Enabled = true;
        }

        // TODO: study GetTicketPrice, HallUC_SeatButtonClicked, SetSeatButtonColor, GetSeatModelsFromLabels, OnSeatButtonClicked
        private decimal GetTicketPrice()
        {
            string selectedHall = comboBoxEditSelectHall.SelectedItem?.ToString();
            string selectedMovie = comboBoxEditSelectMovie.SelectedItem?.ToString();
            string selectedShowtime = comboBoxEditShowTime.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedHall) || string.IsNullOrEmpty(selectedMovie) || string.IsNullOrEmpty(selectedShowtime))
                return 0m;

            ConnectionString cs = new ConnectionString();
            using (var connection = new SqlConnection(cs.connectionString))
            {
                // Example: selectedShowtime = "July 31, 2025 - 12:00 AM"
                DateTime parsedDateTime = DateTime.ParseExact(selectedShowtime, "MMMM dd, yyyy - h:mm tt", CultureInfo.InvariantCulture);
                TimeSpan startTime = parsedDateTime.TimeOfDay;

                string query = @"
                            SELECT s.Price
                            FROM Showtimes s
                            INNER JOIN Movies m ON s.MovieID = m.MovieID
                            INNER JOIN Halls h ON s.HallID = h.HallID
                            WHERE h.HallName = @HallName AND m.Title = @MovieTitle AND s.StartTime = @StartTime";

                return connection.QueryFirstOrDefault<decimal>(query, new
                {
                    HallName = selectedHall,
                    MovieTitle = selectedMovie,
                    StartTime = startTime
                });
            }
        }

        private void HallUC_SeatButtonClicked(object sender, string seatLabel)
        {
            if (!bookTicketIsActive)
            {
                XtraMessageBox.Show("Please activate booking first.");
                return;
            }

            // Use your logic to check if seat is already selected or booked
            if (selectedSeats.Contains(seatLabel))
            {
                selectedSeats.Remove(seatLabel);
                // Optionally update the button color
                SetSeatButtonColor(seatLabel, Color.White);
            }
            else
            {
                selectedSeats.Add(seatLabel);
                SetSeatButtonColor(seatLabel, Color.LightGreen);
            }
        }
        
        private void SetSeatButtonColor(string seatLabel, Color color)
        {
            var hallControl = panelHall.Controls[0]; // Assuming only one hall loaded
            var button = hallControl.Controls.Find(seatLabel, true).FirstOrDefault() as Button;
            if (button != null)
            {
                button.BackColor = color;
            }
        }

        private List<SeatModel> GetSeatModelsFromLabels(List<string> seatLabels, int showtimeId, decimal pricePerSeat)
        {
            var seatModels = new List<SeatModel>();

            using (var connection = new SqlConnection(new ConnectionString().connectionString))
            {
                connection.Open();

                foreach (var label in seatLabels)
                {
                    var seat = connection.QueryFirstOrDefault<SeatModel>(@"
                SELECT s.SeatID, s.SeatNumber
                FROM Seats s
                INNER JOIN ShowtimeSeats ss ON s.SeatID = ss.SeatID
                WHERE s.SeatNumber = @Label AND ss.ShowtimeID = @ShowtimeID",
                        new { Label = label, ShowtimeID = showtimeId });

                    if (seat != null)
                    {
                        seat.Price = pricePerSeat;
                        seatModels.Add(seat);
                    }
                }
            }

            return seatModels;
        }

        private void OnSeatButtonClicked(object sender, string seatLabel)
        {
            if (!selectedSeats.Contains(seatLabel))
            {
                selectedSeats.Add(seatLabel);
            }
            else
            {
                selectedSeats.Remove(seatLabel); // Toggle off
            }

            // Optional: show for debugging
            MessageBox.Show("Selected seats: " + string.Join(", ", selectedSeats));
        }

        #endregion


        #region EventHandlers
        private void comboBoxEditSelectHall_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelControlSelectHall.Visible = false;
            comboBoxEditSelectMovie.SelectedIndex = -1; // Reset movie and showtime
            comboBoxEditShowTime.SelectedIndex = -1; 
            comboBoxEditShowTime.Properties.Items.Clear(); // clear previous items

            labelControlSelectMovie.Visible = true;
            labelControlShowTime.Visible = true;

            labelControlMovieTitle.Text = "";
            labelControlMovieGenre.Text = "";

            string selectedHall = comboBoxEditSelectHall.SelectedItem?.ToString();
            panelHall.Controls.Clear();

            if (selectedHall == "Hall A")
            {
                HallAUC hallAUC = new HallAUC();
                hallAUC.Dock = DockStyle.Fill;
                panelHall.Controls.Add(hallAUC);
                hallAUC.SeatButtonClicked += OnSeatButtonClicked;
                CheckIfReadyToBook(hallAUC);
            }
            else if (selectedHall == "Hall B")
            {
                HallBUC hallBUC = new HallBUC();
                hallBUC.Dock = DockStyle.Fill;
                panelHall.Controls.Add(hallBUC);
                CheckIfReadyToBook(hallBUC);
            }
        }

        private void comboBoxEditSelectMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelControlSelectMovie.Visible = false;
            comboBoxEditShowTime.SelectedIndex = -1; 
            comboBoxEditShowTime.Properties.Items.Clear(); 

            labelControlShowTime.Visible = true;

            labelControlMovieTitle.Text = "";
            labelControlMovieGenre.Text = "";

            string selectedTitle = comboBoxEditSelectMovie.SelectedItem?.ToString();

            if (!string.IsNullOrWhiteSpace(selectedTitle))
            {
                Movie selectedMovie = movieList.FirstOrDefault(m => m.Title == selectedTitle);

                if (selectedMovie != null)
                {
                    labelControlMovieTitle.Text = selectedMovie.Title;
                    labelControlMovieGenre.Text = selectedMovie.Genre;

                    // Load Poster Image
                    string posterFullPath = Path.Combine(Application.StartupPath, "Posters", selectedMovie.PosterPath ?? "");
                    if (File.Exists(posterFullPath))
                    {
                        pictureEditMainPoster.Image = Image.FromFile(posterFullPath);
                    }
                    else
                    {
                        pictureEditMainPoster.Image = null;
                        MessageBox.Show($"Poster not found: {posterFullPath}");
                    }

                    // Load showtimes
                    LoadShowtimesForHallAndMovie(selectedMovie.MovieID);
                }
            }

            CheckIfReadyToBook();
        }

        private void comboBoxEditShowTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelControlShowTime.Visible = false;
            CheckIfReadyToBook();
        }


        // TODO: STUDY 1. i optimize pud
        //private void simpleButtonBookTicket_Click(object sender, EventArgs e)
        //{
        //    bookTicketIsActive = true;
        //    simpleButtonCancel.Enabled = true;
        //    simpleButtonCancel.Appearance.BackColor = Color.FromArgb(255, 49, 49); // Red

        //    string selectedHall = comboBoxEditSelectHall.SelectedItem?.ToString();

        //    if (selectedHall == "Hall A")
        //    {
        //        HallAUC hallUC = panelHall.Controls.OfType<HallAUC>().FirstOrDefault();
        //        int showtimeId = GetSelectedShowtimeID();
        //        string hallName = comboBoxEditSelectHall.Text.Trim();
        //        UpdateSeatColors(showtimeId, hallUC, hallName);
        //        decimal ticketPrice = GetTicketPrice();
        //    }
        //    else if (selectedHall == "Hall B")
        //    {
        //        HallBUC hallUC = panelHall.Controls.OfType<HallBUC>().FirstOrDefault();
        //        int showtimeId = GetSelectedShowtimeID();
        //        string hallName = comboBoxEditSelectHall.Text.Trim();
        //        UpdateSeatColors(showtimeId, hallUC, hallName);
        //        decimal ticketPrice = GetTicketPrice();
        //    }
        //    bookTicketFocus();
        //}

        //private void simpleButtonBookTicket_Click(object sender, EventArgs e)
        //{
        //    if (!bookTicketIsActive)
        //    {
        //        // Activate booking mode
        //        bookTicketIsActive = true;
        //        selectedSeats.Clear();
        //        simpleButtonCancel.Enabled = true;
        //        simpleButtonCancel.Appearance.BackColor = Color.FromArgb(255, 49, 49);

        //        // Update seats display
        //        string selectedHall = comboBoxEditSelectHall.SelectedItem?.ToString();

        //        if (selectedHall == "Hall A")
        //        {
        //            HallAUC hallUC = panelHall.Controls.OfType<HallAUC>().FirstOrDefault();
        //            int showtimeId = GetSelectedShowtimeID();
        //            string hallName = selectedHall;
        //            UpdateSeatColors(showtimeId, hallUC, hallName);
        //        }
        //        else if (selectedHall == "Hall B")
        //        {
        //            HallBUC hallUC = panelHall.Controls.OfType<HallBUC>().FirstOrDefault();
        //            int showtimeId = GetSelectedShowtimeID();
        //            string hallName = selectedHall;
        //            UpdateSeatColors(showtimeId, hallUC, hallName);
        //        }

        //        bookTicketFocus();
        //    }
        //    else
        //    {
        //        // deactivate and open SaveOrderForm
        //        bookTicketIsActive = false;

        //        if (selectedSeats.Count == 0)
        //        {
        //            MessageBox.Show("Please select at least one seat.");
        //            return;
        //        }

        //        decimal price = GetTicketPrice();
        //        decimal total = price * selectedSeats.Count;

        //        // get current showtime ID
        //        int selectedShowtimeId = GetSelectedShowtimeID();

        //        // saving (show SaveOrderForm)
        //        // convert seat labels to SeatModel list before passing
        //        SaveSelectedSeats = GetSeatModelsFromLabels(selectedSeats, selectedShowtimeId, price);
        //        MessageBox.Show("DEBUG: SeatModels count: " + SaveSelectedSeats.Count); // This must NOT be 0

        //        HallAUC hallAUC = panelHall.Controls.OfType<HallAUC>().FirstOrDefault();
        //        if (hallAUC != null)
        //        {
        //              // Now retrieve the selected seats
        //            List<string> selectedSeatsFromHall = hallAUC.GetSelectedSeats();

        //            // Use this list as needed — save to DB, pass to another form, etc.
        //            if (selectedSeatsFromHall.Count == 0)
        //            {
        //                XtraMessageBox.Show("Please select at least one seat.");
        //                return;
        //            }
        //            //selectedSeatsFromHallA


        //            // Show the form
        //            var saveOrderForm = new SaveOrderForm(selectedSeats, price, total);
        //            saveOrderForm.SelectedShowtimeId = selectedShowtimeId;
        //            saveOrderForm.SaveSelectedSeats = //i want to pass it here hallAUC.selectedSeatsFromHallA;
        //            saveOrderForm.TotalAmount = total;
        //            saveOrderForm.ShowDialog();
        //        }


        //    }
        //}

        //private void simpleButtonBookTicket_Click(object sender, EventArgs e)
        //{
        //    if (!bookTicketIsActive)
        //    {
        //        // Activate booking mode
        //        bookTicketIsActive = true;
        //        selectedSeats.Clear();
        //        simpleButtonCancel.Enabled = true;
        //        simpleButtonCancel.Appearance.BackColor = Color.FromArgb(255, 49, 49);

        //        // Update seats display
        //        string selectedHall = comboBoxEditSelectHall.SelectedItem?.ToString();

        //        if (selectedHall == "Hall A")
        //        {
        //            HallAUC hallUC = panelHall.Controls.OfType<HallAUC>().FirstOrDefault();
        //            int showtimeId = GetSelectedShowtimeID();
        //            string hallName = selectedHall;
        //            UpdateSeatColors(showtimeId, hallUC, hallName);
        //        }
        //        else if (selectedHall == "Hall B")
        //        {
        //            HallBUC hallUC = panelHall.Controls.OfType<HallBUC>().FirstOrDefault();
        //            int showtimeId = GetSelectedShowtimeID();
        //            string hallName = selectedHall;
        //            UpdateSeatColors(showtimeId, hallUC, hallName);
        //        }

        //        bookTicketFocus();
        //    }
        //    else
        //    {
        //        // deactivate and open SaveOrderForm
        //        bookTicketIsActive = false;

        //        if (selectedSeats.Count == 0)
        //        {
        //            MessageBox.Show("Please select at least one seat.");
        //            return;
        //        }

        //        decimal price = GetTicketPrice();
        //        decimal total = price * selectedSeats.Count;

        //        // get current showtime ID
        //        int selectedShowtimeId = GetSelectedShowtimeID();

        //        // Convert seat labels to SeatModel list before passing
        //        SaveSelectedSeats = GetSeatModelsFromLabels(selectedSeats, selectedShowtimeId, price);
        //        MessageBox.Show("DEBUG: SeatModels count: " + SaveSelectedSeats.Count); // This must NOT be 0

        //        HallAUC hallAUC = panelHall.Controls.OfType<HallAUC>().FirstOrDefault();
        //        if (hallAUC != null)
        //        {
        //            // Retrieve the selected seats from HallAUC
        //            List<string> selectedSeatsFromHall = hallAUC.GetSelectedSeats();

        //            // Validate selection
        //            if (selectedSeatsFromHall.Count == 0)
        //            {
        //                XtraMessageBox.Show("Please select at least one seat.");
        //                return;
        //            }

        //            // Convert hallAUC seat labels to SeatModel list
        //            List<SeatModel> seatModelsFromHall = GetSeatModelsFromLabels(selectedSeatsFromHall, selectedShowtimeId, price);

        //            // Show the form
        //            var saveOrderForm = new SaveOrderForm(selectedSeatsFromHall, price, total);
        //            saveOrderForm.SelectedShowtimeId = selectedShowtimeId;
        //            saveOrderForm.SaveSelectedSeats = seatModelsFromHall;
        //            saveOrderForm.TotalAmount = total;
        //            MessageBox.Show("DEBUG: seatModelsFromHall count: " + seatModelsFromHall.Count);
        //            saveOrderForm.ShowDialog();
        //        }
        //    }
        //}

        /**/
        private void simpleButtonBookTicket_Click(object sender, EventArgs e)
        {
            if (!bookTicketIsActive)
            {
                // Activate booking mode
                bookTicketIsActive = true;
                selectedSeats.Clear();
                simpleButtonCancel.Enabled = true;
                simpleButtonCancel.Appearance.BackColor = Color.FromArgb(255, 49, 49);

                string selectedHall = comboBoxEditSelectHall.SelectedItem?.ToString();

                if (selectedHall == "Hall A")
                {
                    HallAUC hallUC = panelHall.Controls.OfType<HallAUC>().FirstOrDefault();
                    int showtimeId = GetSelectedShowtimeID();
                    string hallName = selectedHall;
                    UpdateSeatColors(showtimeId, hallUC, hallName);
                }
                else if (selectedHall == "Hall B")
                {
                    HallBUC hallUC = panelHall.Controls.OfType<HallBUC>().FirstOrDefault();
                    int showtimeId = GetSelectedShowtimeID();
                    string hallName = selectedHall;
                    UpdateSeatColors(showtimeId, hallUC, hallName);
                }

                bookTicketFocus();
            }
            else
            {
                // Deactivate booking mode
                bookTicketIsActive = false;

                string selectedHall = comboBoxEditSelectHall.SelectedItem?.ToString();
                int selectedShowtimeId = GetSelectedShowtimeID();
                decimal pricePerSeat = GetTicketPrice();

                if (selectedHall == "Hall A")
                {
                    HallAUC hallAUC = panelHall.Controls.OfType<HallAUC>().FirstOrDefault();
                    if (hallAUC != null)
                    {
                        List<string> selectedSeatLabels = hallAUC.GetSelectedSeats();
                        if (selectedSeatLabels.Count == 0)
                        {
                            XtraMessageBox.Show("Please select at least one seat.");
                            return;
                        }

                        List<SeatModel> seatModels = hallAUC.GetSelectedSeatModels();
                        SaveSelectedSeats = seatModels;

                        decimal totalAmount = pricePerSeat * selectedSeatLabels.Count;

                        new SaveOrderForm(
                            selectedSeatLabels,
                            seatModels,
                            selectedShowtimeId,
                            pricePerSeat,
                            totalAmount
                        ).ShowDialog();
                    }
                }
                //else if (selectedHall == "Hall B")
                //{
                //    HallBUC hallBUC = panelHall.Controls.OfType<HallBUC>().FirstOrDefault();
                //    if (hallBUC != null)
                //    {
                //        List<string> selectedSeatLabels = hallBUC.GetSelectedSeats();
                //        if (selectedSeatLabels.Count == 0)
                //        {
                //            XtraMessageBox.Show("Please select at least one seat.");
                //            return;
                //        }

                //        List<SeatModel> seatModels = hallBUC.GetSelectedSeatModels();
                //        SaveSelectedSeats = seatModels;

                //        decimal totalAmount = pricePerSeat * selectedSeatLabels.Count;

                //        new SaveOrderForm(
                //            selectedSeatLabels,
                //            seatModels,
                //            selectedShowtimeId,
                //            pricePerSeat,
                //            totalAmount
                //        ).ShowDialog();
                //    }
                //}
            }
        }

        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            bookTicketIsActive = false;
            CheckIfReadyToBook();

            bookTicketFocusCancel();

            // ma disable sya ig imong icancel
            simpleButtonCancel.Enabled = false;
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