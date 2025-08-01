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
using Dapper;
using System.Data.SqlClient;
using TheaterTicketingSystem.GlobalSettings;
using TheaterTicketingSystem.Models;
using DevExpress.CodeParser;

namespace TheaterTicketingSystem.View.Admin.UserControl
{
    public partial class SeatsUC : DevExpress.XtraEditors.XtraUserControl
    {
        public SeatsUC()
        {
            InitializeComponent();
            this.Load += SeatsUC_Load;
        }

        private void SeatsUC_Load(object sender, EventArgs e)
        {
            LoadSeats();
        }

        private void LoadSeats()
        {
            try
            {
                using (var conn = new SqlConnection(new ConnectionString().connectionString))
                {
                    string query = @"
                                    SELECT
                                    s.SeatID,
                                    h.HallName,
                                    s.SeatNumber,
                                    s.IsActive
                                    FROM Seats s
                                    INNER JOIN Halls h ON s.HallID = h.HallID";

                    List<Seat> seats = conn.Query<Seat>(query).ToList();

                    gridControlSeats.DataSource = seats;
                    gridViewSeats.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Failed to load seats: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridControlSeats_Click(object sender, EventArgs e)
        {

        }
    }
}
