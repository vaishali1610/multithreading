namespace MovieLensAnalytics.Model
{
    public class Rating
    {
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public double Score { get; set; }
    }
 
        public class Movie
        {
            public int MovieId { get; set; }
            public string Title { get; set; }
            public string[] Genres { get; set; }
        }
    
}