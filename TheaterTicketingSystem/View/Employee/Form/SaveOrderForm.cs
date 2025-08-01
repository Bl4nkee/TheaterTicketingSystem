using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;

namespace TheaterTicketingSystem.View.Employee.Form
{
    public partial class SaveOrderForm : XtraForm
    {
        private readonly List<string> selectedSeatsText; // Display only
        public int SelectedShowtimeId { get; set; }
        public List<SeatModel> SaveSelectedSeats { get; set; } // Must contain valid SeatIDs
        public decimal TotalAmount { get; set; }
        public decimal PricePerSeat { get; set; }
        public SaveOrderForm(List<string> seatLabels, List<SeatModel> seatModels, int showtimeId, decimal pricePerSeat, decimal totalAmount)
        {
            InitializeComponent();
            selectedSeatsText = seatLabels;
            SaveSelectedSeats = seatModels;
            SelectedShowtimeId = showtimeId;
            PricePerSeat = pricePerSeat;
            TotalAmount = totalAmount;

            Load += SaveOrderForm_Load;
        }

        private void SaveOrderForm_Load(object sender, EventArgs e)
        {
            labelControlSelectedSeatsOrder.Text = string.Join(", ", selectedSeatsText);
            labelControlPrice.Text = $"Price per seat: ₱{PricePerSeat:N2}";
            labelControlTotalPrice.Text = $"{TotalAmount:N2}";
            comboBoxEditBuyOrReserved.SelectedIndex = 0; // Default selection
        }

        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void simpleButtonConfirmOrder_Click(object sender, EventArgs e)
        {
            if (SaveSelectedSeats == null || SaveSelectedSeats.Count == 0)
            {
                MessageBox.Show("No seats selected.");
                return;
            }

            int statusId = comboBoxEditBuyOrReserved.SelectedIndex == 0 ? 3 : 2;

            ConnectionString cs = new ConnectionString();
            using (var connection = new SqlConnection(cs.connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int bookingId = connection.ExecuteScalar<int>(@"
                        INSERT INTO Bookings (UserID, ShowtimeID, BookingDate, TotalAmount, PaymentStatus)
                        OUTPUT INSERTED.BookingID
                        VALUES (@UserID, @ShowtimeID, GETDATE(), @TotalAmount, 'Paid')",
                            new
                            {
                                UserID = CurrentSession.UserID,
                                ShowtimeID = SelectedShowtimeId,
                                TotalAmount = TotalAmount
                            }, transaction);

                        foreach (var seat in SaveSelectedSeats)
                        {
                            if (seat.SeatID <= 0)
                            {
                                throw new Exception($"Invalid SeatID for selected seat. SeatID: {seat.SeatID}");
                            }

                            connection.Execute(@"
                            INSERT INTO BookingDetails (BookingID, SeatID, Price)
                            VALUES (@BookingID, @SeatID, @Price)",
                                new
                                {
                                    BookingID = bookingId,
                                    SeatID = seat.SeatID,
                                    Price = seat.Price
                                }, transaction);

                            connection.Execute(@"
                            UPDATE ShowtimeSeats
                            SET StatusID = @StatusID
                            WHERE ShowtimeID = @ShowtimeID AND SeatID = @SeatID",
                                new
                                {
                                    StatusID = statusId,
                                    ShowtimeID = SelectedShowtimeId,
                                    SeatID = seat.SeatID
                                }, transaction);
                        }

                        transaction.Commit();
                        MessageBox.Show("🎟 Booking successful!");
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Booking failed.\nError: {ex.Message}");
                    }
                }
            }
        }
    }
}