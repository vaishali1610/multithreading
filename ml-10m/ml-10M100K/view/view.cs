using System;
using System.Collections.Generic;
using System.IO;
using MovieLens10M.Model;

namespace MovieLens10M.View
{
    public static class ReportView
    {
        public static void DisplayReportSummary(string label, double seconds)
        {
            Console.WriteLine($"{label} completed in {seconds:F2} seconds");
        }

        public static void SaveReportsToCsv(string folder, Dictionary<string, List<(string Movie, double Avg)>> reports)
        {
            Directory.CreateDirectory(folder);

            foreach (var kv in reports)
            {
                string filePath = Path.Combine(folder, $"{kv.Key}_Top10.csv");
                using (var writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("Rank,Movie,AverageRating");
                    int rank = 1;
                    foreach (var item in kv.Value)
                    {
                        writer.WriteLine($"{rank},{item.Movie.Replace(",", " ")},{item.Avg:F2}");
                        rank++;
                    }
                }
            }
        }

        public static void SaveReportsToCsv(string folder, List<Report> reports)
        {
            Directory.CreateDirectory(folder);
            string filePath = Path.Combine(folder, "MovieReports.csv");

            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine("MovieId,Title,AverageRating,TotalRatings");
                foreach (var r in reports)
                {
                    writer.WriteLine($"{r.MovieId},\"{r.Title.Replace("\"", "\"\"")}\",{r.AverageRating:F2},{r.TotalRatings}");
                }
            }
        }
    }
}