using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;

namespace TheaterTicketingSystem.Models
{
    public class Movie
    {
        public int MovieID { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public string DurationText => $"{Duration} minutes";
        public string Language { get; set; }
        public string PosterPath { get; set; }
        public string BannerPath { get; set; }
        public bool IsActive { get; set; }
        public string AgeRating { get; set; }

        public override string ToString()
        {
            return Title;
        }

        // New property that converts PosterPath to Image
        public Image PosterImage => File.Exists(PosterPath) ? Image.FromFile(PosterPath) : null;
        public Image BannerImage => File.Exists(BannerPath) ? Image.FromFile(BannerPath) : null;

    }
}
