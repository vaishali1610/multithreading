using System;

namespace MovieLensAnalytics.View
{
    public static class ConsoleView
    {
        public static void ShowHeader(string text)
        {
            Console.WriteLine(new string('=', text.Length));
            Console.WriteLine(text);
            Console.WriteLine(new string('=', text.Length));
        }

        public static void ShowTime(string task, TimeSpan duration)
        {
            Console.WriteLine($"{task} completed in {duration.TotalSeconds:F2} seconds.\n");
        }
    }
}