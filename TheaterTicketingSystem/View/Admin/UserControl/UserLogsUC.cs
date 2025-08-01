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

namespace TheaterTicketingSystem.View.Admin.UserControl
{
    public partial class UserLogsUC : DevExpress.XtraEditors.XtraUserControl
    {
        public UserLogsUC()
        {
            InitializeComponent();
            this.Load += UserLogsUC_Load;
        }

        private void UserLogsUC_Load(object sender, EventArgs e)
        {
            LoadLogs();
        }

        private void LoadLogs()
        {
            try
            {
                using (var conn = new SqlConnection(new ConnectionString().connectionString))
                {
                    string query = @"
                    SELECT 
                        l.Timestamp,
                        l.Action,
                        u.Username,
                        CONCAT(l.Action, ' by ', u.Username) AS Description
                    FROM UserLogs l
                    INNER JOIN Users u ON l.UserID = u.UserID
                    ORDER BY l.Timestamp DESC";

                    var logs = conn.Query<LogViewModel>(query).ToList();

                    gridControlLogs.DataSource = logs;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Failed to load logs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
