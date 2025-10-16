using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using MovieLens10M.Model;
using MovieLens10M.Controller;
using MovieLens10M.View;

namespace MovieLens10M
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("--------------- MovieLens 10M Report Generator --------------");

            string basePath = Directory.GetCurrentDirectory();
            string ratingsPath = Path.Combine(basePath, "ratings.dat");
            string moviesPath = Path.Combine(basePath, "movies.dat");
            string tagsPath = Path.Combine(basePath, "tags.dat");

            Console.WriteLine("Loading data...");
            var movies = LoadMovies(moviesPath);
            var ratings = LoadRatings(ratingsPath);
            var tags = LoadTags(tagsPath);

            Console.WriteLine($"Loaded {movies.Count:N0} movies, {ratings.Count:N0} ratings, {tags.Count:N0} tags.\n");

            var controller = new ReportController(movies, ratings, tags);
            var sw = new Stopwatch();

            sw.Start();
            var reportsSingle = controller.GenerateReportsSingleThread();
            sw.Stop();
            double singleThreadTime = sw.Elapsed.TotalSeconds;
            ReportView.DisplayReportSummary("Without Threads", singleThreadTime);
            ReportView.SaveReportsToCsv(Path.Combine(basePath, "output_singlethread"), reportsSingle);

            sw.Reset();
            sw.Start();
            var reportsMulti = controller.GenerateReportsMultiThread();
            sw.Stop();
            double multiThreadTime = sw.Elapsed.TotalSeconds;
            ReportView.DisplayReportSummary("With Threads", multiThreadTime);
            ReportView.SaveReportsToCsv(Path.Combine(basePath, "output_multithread"), reportsMulti);

            Console.WriteLine("\nReports generated successfully!");
        }
        static List<Movie> LoadMovies(string path)
        {
            var list = new List<Movie>();
            foreach (var line in File.ReadLines(path))
            {
                var parts = line.Split(new[] { "::" }, StringSplitOptions.None);
                if (parts.Length < 3) continue;

                list.Add(new Movie
                {
                    Id = int.Parse(parts[0]),
                    Title = parts[1],
                    Genres = parts[2].Split('|')
                });
            }
            return list;
        }

        static List<Rating> LoadRatings(string path)
        {
            var list = new List<Rating>();
            foreach (var line in File.ReadLines(path))
            {
                var parts = line.Split(new[] { "::" }, StringSplitOptions.None);
                if (parts.Length < 3) continue;

                list.Add(new Rating
                {
                    UserId = int.Parse(parts[0]),
                    MovieId = int.Parse(parts[1]),
                    Score = double.Parse(parts[2])
                });
            }
            return list;
        }

        static List<Tag> LoadTags(string path)
        {
            var list = new List<Tag>();
            foreach (var line in File.ReadLines(path))
            {
                var parts = line.Split(new[] { "::" }, StringSplitOptions.None);
                if (parts.Length < 3) continue;

                list.Add(new Tag
                {
                    UserId = int.Parse(parts[0]),
                    MovieId = int.Parse(parts[1]),
                    TagText = parts[2]
                });
            }
            return list;
        }
    }
}