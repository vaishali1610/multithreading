using MovieLensAnalytics.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace MovieLensAnalytics.Controller
{
    public class ReportController
    {
        private readonly List<Movie> Movies;
        private readonly List<Rating> Ratings;
        private const int ChunkSize = 10000;

        public ReportController(List<Movie> movies, List<Rating> ratings)
        {
            Movies = movies;
            Ratings = ratings;
        }

        public void GenerateReportsWithoutThreads(string folderPath)
        {
            Directory.CreateDirectory(folderPath);

            GenerateTop10Overall(Path.Combine(folderPath, "Top10Movies.csv"));
            GenerateTop10ByGenre("Action", Path.Combine(folderPath, "Top10Action.csv"));
            GenerateTop10ByGenre("Drama", Path.Combine(folderPath, "Top10Drama.csv"));
            GenerateTop10ByGenre("Comedy", Path.Combine(folderPath, "Top10Comedy.csv"));
            GenerateTop10ByGenre("Fantasy", Path.Combine(folderPath, "Top10Fantasy.csv"));
        }

        public void GenerateReportsWithThreads(string folderPath)
        {
            Directory.CreateDirectory(folderPath);

            var ratingChunks = new List<List<Rating>>();
            for (int i = 0; i < Ratings.Count; i += ChunkSize)
                ratingChunks.Add(Ratings.Skip(i).Take(ChunkSize).ToList());

            var threads = new List<Thread>
            {
                new Thread(() => GenerateTop10OverallThreaded(ratingChunks, Path.Combine(folderPath, "Top10Movies.csv"))),
                new Thread(() => GenerateTop10ByGenreThreaded(ratingChunks, "Action", Path.Combine(folderPath, "Top10Action.csv"))),
                new Thread(() => GenerateTop10ByGenreThreaded(ratingChunks, "Drama", Path.Combine(folderPath, "Top10Drama.csv"))),
                new Thread(() => GenerateTop10ByGenreThreaded(ratingChunks, "Comedy", Path.Combine(folderPath, "Top10Comedy.csv"))),
                new Thread(() => GenerateTop10ByGenreThreaded(ratingChunks, "Fantasy", Path.Combine(folderPath, "Top10Fantasy.csv")))
            };

            foreach (var t in threads) t.Start();
            foreach (var t in threads) t.Join();
        }

        private void GenerateTop10Overall(string path)
        {
            var top10 = Ratings.GroupBy(r => r.MovieId)
                               .Select(g => new { MovieId = g.Key, Avg = g.Average(r => r.Score) })
                               .OrderByDescending(x => x.Avg)
                               .Take(10)
                               .Select(x => $"{Movies.First(m => m.MovieId == x.MovieId).Title},{x.Avg:F2}");

            File.WriteAllLines(path, top10.ToArray());
        }

        private void GenerateTop10ByGenre(string genre, string path)
        {
            var genreMovies = Movies.Where(m => m.Genres.Contains(genre)).Select(m => m.MovieId).ToHashSet();

            var top10 = Ratings.Where(r => genreMovies.Contains(r.MovieId))
                               .GroupBy(r => r.MovieId)
                               .Select(g => new { MovieId = g.Key, Avg = g.Average(r => r.Score) })
                               .OrderByDescending(x => x.Avg)
                               .Take(10)
                               .Select(x => $"{Movies.First(m => m.MovieId == x.MovieId).Title},{x.Avg:F2}");

            File.WriteAllLines(path, top10.ToArray());
        }

        // -------------------- THREADED HELPERS --------------------
        private void GenerateTop10OverallThreaded(List<List<Rating>> chunks, string path)
        {
            var partialResults = new List<(int MovieId, double Avg)>();
            foreach (var chunk in chunks)
                partialResults.AddRange(chunk.GroupBy(r => r.MovieId)
                                            .Select(g => (g.Key, g.Average(r => r.Score))));

            var finalTop10 = partialResults.GroupBy(x => x.MovieId)
                                           .Select(g => (g.Key, g.Average(x => x.Avg)))
                                           .OrderByDescending(x => x.Item2)
                                           .Take(10)
                                           .Select(x => $"{Movies.First(m => m.MovieId == x.Key).Title},{x.Item2:F2}");

            File.WriteAllLines(path, finalTop10.ToArray());
        }

        private void GenerateTop10ByGenreThreaded(List<List<Rating>> chunks, string genre, string path)
        {
            var genreMovies = Movies.Where(m => m.Genres.Contains(genre)).Select(m => m.MovieId).ToHashSet();
            var partialResults = new List<(int MovieId, double Avg)>();

            foreach (var chunk in chunks)
                partialResults.AddRange(chunk.Where(r => genreMovies.Contains(r.MovieId))
                                            .GroupBy(r => r.MovieId)
                                            .Select(g => (g.Key, g.Average(r => r.Score))));

            var finalTop10 = partialResults.GroupBy(x => x.MovieId)
                                           .Select(g => (g.Key, g.Average(x => x.Avg)))
                                           .OrderByDescending(x => x.Item2)
                                           .Take(10)
                                           .Select(x => $"{Movies.First(m => m.MovieId == x.Key).Title},{x.Item2:F2}");

            File.WriteAllLines(path, finalTop10.ToArray());
        }
    }
}