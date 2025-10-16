namespace MovieLens10M.Model
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string[] Genres { get; set; }
    }
    public class Rating
    {
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public double Score { get; set; }
    }
    public class Report
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public double AverageRating { get; set; }
        public int TotalRatings { get; set; }
    }
    public class Tag
    {
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public string TagText { get; set; }
    }
}