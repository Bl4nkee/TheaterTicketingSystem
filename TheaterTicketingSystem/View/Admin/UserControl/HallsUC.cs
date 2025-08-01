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
using TheaterTicketingSystem.Models;
using TheaterTicketingSystem.GlobalSettings;
using System.Data.SqlClient;

namespace TheaterTicketingSystem.View.Admin.UserControl
{
    public partial class HallsUC : DevExpress.XtraEditors.XtraUserControl
    {
        public HallsUC()
        {
            InitializeComponent();
            this.Load += HallsUC_Load;
        }

        private void HallsUC_Load(object sender, EventArgs e)
        {
            LoadHalls();
        }

        private void LoadHalls()
        {
            try
            {
                using (var conn = new SqlConnection(new ConnectionString().connectionString))
                {
                    string query = @"SELECT HallID, HallName, Capacity, IsActive FROM Halls";
                    List<Hall> halls = conn.Query<Hall>(query).AsList();
                    gridControlHalls.DataSource = halls;
                    gridViewHalls.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load halls: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
