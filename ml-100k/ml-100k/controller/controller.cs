using MovieLensOLAP.Models;
using MovieLensOLAP.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MovieLensOLAP.Controllers
{
    public class MovieLensController
    {
        private List<Movie> movies = new();
        private List<User> users = new();
        private List<Rating> ratings = new();
        private readonly string datasetPath;
        private readonly string reportPath = "Reports";
        private readonly MovieLensView view = new();

        private readonly string[] genreNames = new string[]
        {
            "Unknown","Action","Adventure","Animation","Children's","Comedy","Crime","Documentary","Drama",
            "Fantasy","Film-Noir","Horror","Musical","Mystery","Romance","Sci-Fi","Thriller","War","Western"
        };

        public MovieLensController(string datasetPath)
        {
            this.datasetPath = datasetPath;
            Directory.CreateDirectory(reportPath);
        }

        public void LoadData()
        {
            view.ShowMessage("Loading data...");

            movies = File.ReadAllLines(Path.Combine(datasetPath, "u.item"))
                .Select(line =>
                {
                    var parts = line.Split('|');
                    var genres = new List<string>();
                    for (int i = 5; i < parts.Length; i++)
                    {
                        if (parts[i] == "1") genres.Add(genreNames[i - 5]);
                    }
                    return new Movie
                    {
                        MovieId = int.Parse(parts[0]),
                        Title = parts[1],
                        Genre = string.Join("|", genres)
                    };
                }).ToList();

            users = File.ReadAllLines(Path.Combine(datasetPath, "u.user"))
                .Select(line =>
                {
                    var parts = line.Split('|');
                    return new User
                    {
                        UserId = int.Parse(parts[0]),
                        Age = int.Parse(parts[1]),
                        Gender = parts[2]
                    };
                }).ToList();

            ratings = File.ReadAllLines(Path.Combine(datasetPath, "u.data"))
                .Select(line =>
                {
                    var parts = line.Split('\t');
                    return new Rating
                    {
                        UserId = int.Parse(parts[0]),
                        MovieId = int.Parse(parts[1]),
                        Score = int.Parse(parts[2])
                    };
                }).ToList();

            view.ShowMessage($"Loaded {movies.Count} movies, {users.Count} users, {ratings.Count} ratings.\n");
        }

        public void GenerateReports(bool useThreads)
        {
            string suffix = useThreads ? "_WithThreads" : "_NoThreads";

            var reports = new (string Name, Func<IEnumerable<Rating>, IEnumerable<int>> Query)[]
            {
                ("Top10_All", r => TopMovies(r)),
                ("Top10_Male", r => TopMoviesByGender(r, "M")),
                ("Top10_Female", r => TopMoviesByGender(r, "F")),
                ("Top10_Action", r => TopMoviesByGenre(r, "Action")),
                ("Top10_Drama", r => TopMoviesByGenre(r, "Drama")),
                ("Top10_Comedy", r => TopMoviesByGenre(r, "Comedy")),
                ("Top10_Fantasy", r => TopMoviesByGenre(r, "Fantasy")),
                ("Top10_Age_Under18", r => TopMoviesByAge(r, 0, 18)),
                ("Top10_Age_18_30", r => TopMoviesByAge(r, 18, 30)),
                ("Top10_Age_Above30", r => TopMoviesByAge(r, 30, 200))
            };

            if (useThreads)
            {
                Parallel.ForEach(reports, report =>
                {
                    var result = report.Query(ratings);
                    SaveReport(report.Name + suffix, result);
                });
            }
            else
            {
                foreach (var report in reports)
                {
                    var result = report.Query(ratings);
                    SaveReport(report.Name + suffix, result);
                }
            }

            view.ShowMessage($"\nAll reports generated ({(useThreads ? "With Threads" : "Without Threads")})");
        }

        private void SaveReport(string fileName, IEnumerable<int> movieIds)
        {
            var filePath = Path.Combine(reportPath, $"{fileName}.csv");
            var lines = movieIds
                .Select((id, i) => $"{i + 1},{movies.FirstOrDefault(m => m.MovieId == id)?.Title ?? "Unknown"}")
                .Prepend("Rank,Movie Title");
            File.WriteAllLines(filePath, lines);
            view.ShowMessage($"Saved: {filePath}");
        }

        private IEnumerable<int> TopMovies(IEnumerable<Rating> data) =>
            data.GroupBy(r => r.MovieId)
                .OrderByDescending(g => g.Average(r => r.Score))
                .Take(10)
                .Select(g => g.Key);

        private IEnumerable<int> TopMoviesByGender(IEnumerable<Rating> data, string gender) =>
            data.Where(r => users.FirstOrDefault(u => u.UserId == r.UserId)?.Gender == gender)
                .GroupBy(r => r.MovieId)
                .OrderByDescending(g => g.Average(r => r.Score))
                .Take(10)
                .Select(g => g.Key);

        private IEnumerable<int> TopMoviesByGenre(IEnumerable<Rating> data, string genre) =>
            data.Where(r => movies.FirstOrDefault(m => m.MovieId == r.MovieId)?.Genre.Split('|').Contains(genre) == true)
                .GroupBy(r => r.MovieId)
                .OrderByDescending(g => g.Average(r => r.Score))
                .Take(10)
                .Select(g => g.Key);

        private IEnumerable<int> TopMoviesByAge(IEnumerable<Rating> data, int min, int max) =>
            data.Where(r =>
            {
                var age = users.FirstOrDefault(u => u.UserId == r.UserId)?.Age ?? 0;
                return age >= min && age < max;
            })
            .GroupBy(r => r.MovieId)
            .OrderByDescending(g => g.Average(r => r.Score))
            .Take(10)
            .Select(g => g.Key);
    }
}
