using MovieLensOLAP.Controllers;
using System;
using System.Diagnostics;

namespace MovieLensOLAP
{
    class Program
    {
        static void Main()
        {

            string datasetPath = @"C:\Users\vaishali.balasubrama\Downloads\ml-100k\ml-100k";
            var controller = new MovieLensController(datasetPath);

            controller.LoadData();

            var sw = Stopwatch.StartNew();
            controller.GenerateReports(false);
            sw.Stop();
            Console.WriteLine($"\n Time without threads: {sw.ElapsedMilliseconds} ms\n");

            sw.Restart();
            controller.GenerateReports(true);
            sw.Stop();
            Console.WriteLine($"\n Time with threads: {sw.ElapsedMilliseconds} ms\n");
        }
    }
}
