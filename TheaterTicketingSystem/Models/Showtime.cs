using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheaterTicketingSystem.Models
{
    public class Showtime
    {
        public int ShowtimeID { get; set; }
        public int MovieID { get; set; }
        public string MovieTitle { get; set; } // para ni sa grid
        public int HallID { get; set; }
        public string HallName { get; set; } // para ni sa grid
        public DateTime ShowtimeDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public decimal Price { get; set; }
        public string FormattedStartTime => DateTime.Today.Add(StartTime).ToString("h:mm tt"); // para ni sa grid
    }
}
