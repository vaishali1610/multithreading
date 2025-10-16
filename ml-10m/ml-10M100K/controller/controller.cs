using MovieLens10M.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MovieLens10M.Controller
{
    public class ReportController
    {
        private readonly List<Movie> _movies;
        private readonly List<Rating> _ratings;
        private readonly List<Tag> _tags;

        public ReportController(List<Movie> movies, List<Rating> ratings, List<Tag> tags)
        {
            _movies = movies;
            _ratings = ratings;
            _tags = tags;
        }
        public Dictionary<string, List<(string Movie, double Avg)>> GenerateReportsSingleThread()
        {
            Console.WriteLine(".Single thread execution:");

            var reports = new Dictionary<string, List<(string, double)>>();

            reports["Top10Overall"] = GetTop10Overall();
            reports["Top10Action"] = GetTop10ByGenre("Action");
            reports["Top10Drama"] = GetTop10ByGenre("Drama");
            reports["Top10Comedy"] = GetTop10ByGenre("Comedy");
            reports["Top10Tagged"] = GetTop10MostTagged();

            return reports;
        }
        public Dictionary<string, List<(string Movie, double Avg)>> GenerateReportsMultiThread()
        {
            Console.WriteLine("Multi Threading");

            var reports = new Dictionary<string, List<(string, double)>>();

            var tasks = new Dictionary<string, Task<List<(string, double)>>>()
            {
                ["Top10Overall"] = Task.Run(() => GetTop10Overall()),
                ["Top10Action"] = Task.Run(() => GetTop10ByGenre("Action")),
                ["Top10Drama"] = Task.Run(() => GetTop10ByGenre("Drama")),
                ["Top10Comedy"] = Task.Run(() => GetTop10ByGenre("Comedy")),
                ["Top10Tagged"] = Task.Run(() => GetTop10MostTagged())
            };

            Task.WaitAll(tasks.Values.ToArray());

            foreach (var kv in tasks)
                reports[kv.Key] = kv.Value.Result;

            return reports;
        }

        private List<(string, double)> GetTop10Overall()
        {
            return _ratings
                .GroupBy(r => r.MovieId)
                .Select(g => new
                {
                    MovieId = g.Key,
                    Avg = g.Average(r => r.Score),
                    Count = g.Count()
                })
                .Where(x => x.Count >= 100)
                .OrderByDescending(x => x.Avg)
                .Take(10)
                .Select(x => (_movies.FirstOrDefault(m => m.Id == x.MovieId)?.Title ?? "Unknown", x.Avg))
                .ToList();
        }

        private List<(string, double)> GetTop10ByGenre(string genre)
        {
            var moviesInGenre = _movies
                .Where(m => m.Genres.Contains(genre))
                .Select(m => m.Id)
                .ToHashSet();

            return _ratings
                .Where(r => moviesInGenre.Contains(r.MovieId))
                .GroupBy(r => r.MovieId)
                .Select(g => new
                {
                    MovieId = g.Key,
                    Avg = g.Average(r => r.Score),
                    Count = g.Count()
                })
                .Where(x => x.Count >= 50)
                .OrderByDescending(x => x.Avg)
                .Take(10)
                .Select(x => (_movies.FirstOrDefault(m => m.Id == x.MovieId)?.Title ?? "Unknown", x.Avg))
                .ToList();
        }

        private List<(string, double)> GetTop10MostTagged()
        {
            return _tags
                .GroupBy(t => t.MovieId)
                .Select(g => new
                {
                    MovieId = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .Select(x => (_movies.FirstOrDefault(m => m.Id == x.MovieId)?.Title ?? "Unknown", (double)x.Count))
                .ToList();
        }
    }
}