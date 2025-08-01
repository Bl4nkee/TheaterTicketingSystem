using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheaterTicketingSystem.Models
{
    public class LogViewModel
    {
        public DateTime Timestamp { get; set; }
        public string Action { get; set; }
        public string Username { get; set; }
        public string Description { get; set; }
    }
}
