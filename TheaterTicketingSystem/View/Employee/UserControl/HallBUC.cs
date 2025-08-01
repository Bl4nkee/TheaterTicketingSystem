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

namespace TheaterTicketingSystem.View.Employee.UserControl
{
    public partial class HallBUC : DevExpress.XtraEditors.XtraUserControl
    {
        private List<string> selectedSeats = new List<string>(); // List to track selected seats
        public HallBUC()
        {
            InitializeComponent();
        }

        #region functions
        private decimal CalculateTotalPrice()
        {
            decimal pricePerSeat = 10.00m; // Example price per seat
            return selectedSeats.Count * pricePerSeat;
        }
        #endregion

        #region event handlers
        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button seatButton = sender as Button;
            string seatNumber = seatButton.Text; // Assuming the button text is the seat number

            if (seatButton.BackColor == Color.FromArgb(0, 191, 99)) // Green = Available
            {
                // Toggle selection
                if (selectedSeats.Contains(seatNumber))
                {
                    selectedSeats.Remove(seatNumber);
                    seatButton.BackColor = Color.FromArgb(0, 191, 99); // Change back to available color
                }
                else
                {
                    selectedSeats.Add(seatNumber);
                    seatButton.BackColor = Color.FromArgb(255, 222, 89); // Change to selected color (yellow)
                }
            }
        }

        #endregion
    }
}
