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

namespace TheaterTicketingSystem.View.Admin.UserControl
{
    public partial class ManageHallsAndSeatsUC : DevExpress.XtraEditors.XtraUserControl
    {
        public ManageHallsAndSeatsUC()
        {
            InitializeComponent();
            comboBoxEditSelectHallOrSeats.SelectedIndexChanged += comboBoxEditSelectHallOrSeats_SelectedIndexChanged;
            comboBoxEditSelectHallOrSeats.SelectedIndex = 0;
        }

        private void comboBoxEditSelectHallOrSeats_SelectedIndexChanged(object sender, EventArgs e)
        {
            labelControlSelectHallOrSeats.Visible = false;
            string selected = comboBoxEditSelectHallOrSeats.Text;

            panelForUC.Controls.Clear();

            System.Windows.Forms.UserControl newUC = null;

            if (selected == "Halls")
            {
                newUC = new HallsUC();
            }
            else if (selected == "Seats")
            {
                newUC = new SeatsUC();
            }

            if (newUC != null)
            {
                newUC.Dock = DockStyle.Fill;
                panelForUC.Controls.Add(newUC);
            }
        }
    }
}
