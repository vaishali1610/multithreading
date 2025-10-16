using MovieLensAnalytics.Model;
using MovieLensAnalytics.Controller;
using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Diagnostics;

var movies = File.ReadAllLines("movies.csv").Skip(1)
    .Select(line => line.Split(','))
    .Select(parts => new Movie
    {
        MovieId = int.Parse(parts[0]),
        Title = parts[1],
        Genres = parts[2].Split('|')
    }).ToList();

var ratings = File.ReadAllLines("ratings.csv").Skip(1)
    .Select(line => line.Split(','))
    .Select(parts => new Rating
    {
        UserId = int.Parse(parts[0]),
        MovieId = int.Parse(parts[1]),
        Score = double.Parse(parts[2], CultureInfo.InvariantCulture)
    }).ToList();

var controller = new ReportController(movies, ratings);

Console.WriteLine("Without threads...");
var sw1 = Stopwatch.StartNew();
controller.GenerateReportsWithoutThreads("Reports_WithoutThreads");
sw1.Stop();
Console.WriteLine($"Time without threads: {sw1.Elapsed.TotalSeconds:F2} seconds");

Console.WriteLine("With threads...");
var sw2 = Stopwatch.StartNew();
controller.GenerateReportsWithThreads("Reports_WithThreads");
sw2.Stop();
Console.WriteLine($"Time with threads: {sw2.Elapsed.TotalSeconds:F2} seconds");

Console.WriteLine("All reports generated successfully!");