using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheaterTicketingSystem.Models
{
    public class SeatModel
    {
        public int SeatID { get; set; }
        public string SeatLabel { get; set; } 
        public decimal Price { get; set; }    
        public int ShowtimeID { get; set; }
    }
}
