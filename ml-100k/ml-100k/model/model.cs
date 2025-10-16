using System;
using System.Collections.Generic;

namespace MovieLensOLAP.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";
    }

    public class User
    {
        public int UserId { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; } = "";
    }

    public class Rating
    {
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public int Score { get; set; }
    }
}
