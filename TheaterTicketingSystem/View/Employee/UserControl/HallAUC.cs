using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Dapper;

using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;

namespace TheaterTicketingSystem.View.Employee.UserControl
{
    public partial class HallAUC : DevExpress.XtraEditors.XtraUserControl
    {
        public List<string> selectedSeatsFromHallA = new List<string>();

        public event EventHandler<string> SeatButtonClicked;
        public event EventHandler<string> SeatClicked;

        public int CurrentShowtimeID { get; set; }
        public int CurrentHallID { get; set; }

        public HallAUC()
        {
            InitializeComponent();
            this.Load += HallAUC_Load;
        }

        #region Functions

        public List<string> GetSelectedSeats()
        {
            return selectedSeatsFromHallA;
        }

        // Updated to return SeatModels with SeatID
        public List<SeatModel> GetSelectedSeatModels()
        {
            return selectedSeatsFromHallA.Select(label =>
            {
                var seat = GetSeatModelFromLabel(label, CurrentHallID);
                seat.ShowtimeID = this.CurrentShowtimeID;
                return seat;
            }).ToList();
        }

        // Get full SeatModel including SeatID from database
        private SeatModel GetSeatModelFromLabel(string seatLabel, int hallId)
        {
            using (var connection = new SqlConnection(new ConnectionString().connectionString))
            {
                string query = "SELECT SeatID FROM Seats WHERE HallID = @HallID AND SeatNumber = @SeatNumber";
                var seatId = connection.QueryFirstOrDefault<int?>(query, new { HallID = hallId, SeatNumber = seatLabel });

                if (seatId == null)
                {
                    throw new Exception($"Invalid SeatID for selected seat. Label: {seatLabel}");
                }

                return new SeatModel
                {
                    SeatID = seatId.Value,
                    SeatLabel = seatLabel
                };
            }
        }
        
        #endregion

        #region Event Handlers

        private void HallAUC_Load(object sender, EventArgs e)
        {
            // Optional setup
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button seatButton = sender as Button;
            if (seatButton != null)
            {
                string seatLabel = seatButton.Text;

                // Toggle selection
                if (selectedSeatsFromHallA.Contains(seatLabel))
                {
                    selectedSeatsFromHallA.Remove(seatLabel);
                    seatButton.BackColor = SystemColors.Control;
                }
                else
                {
                    selectedSeatsFromHallA.Add(seatLabel);
                    seatButton.BackColor = Color.Black;
                }

                SeatButtonClicked?.Invoke(this, seatLabel);
            }
        }

        #endregion
    }
}