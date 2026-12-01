using AdventOfCodeBase;
using System.Diagnostics;
using System.Drawing;


namespace AdventOfCode_2025
{
    internal class MovieTheater
    {
        static bool isSecond;
        public static long GetInput()
        {
            long result = 0;
            List<Point> points = [];
            isSecond = InputGatherer.GetUserInput("Movie Theater");
            Queue<string> fileQueue = InputGatherer.GetInputs("9 - MovieTheater");
            Stopwatch watch = new();
            watch.Restart();

            while (fileQueue.Count > 0)
            {
                string[] input = fileQueue.Dequeue().Split(',');
                points.Add(new Point(int.Parse(input[0]), int.Parse(input[1])));
            }
            for(int p = 0; p < points.Count; p++)
            {
                long pointMax = 0;
                Point xPoint = new();
                for (int x = p + 1; x < points.Count; x++)
                {
                    long prevMax = pointMax;
                    pointMax = Math.Max(GetArea(points[p], points[x]), pointMax);
                    if (pointMax != prevMax)
                        xPoint = points[x];
                }
                result = Math.Max(result, pointMax);
                if (pointMax < 0)
                    Console.WriteLine("ERROR");
                if(result == pointMax)
                    Console.WriteLine(points[p] + "  " + xPoint + " = " + result);
            }

            //Implement Puzzle
            watch.Stop();
            Console.WriteLine($"The program took {watch.ElapsedMilliseconds}ms");
            return result;
        }

        static long GetArea(Point p1, Point p2)
        {
            long x = Math.Abs(p1.X - p2.X) + 1;
            long y = Math.Abs(p1.Y - p2.Y) + 1;
            if (x < 0 || y < 0)
                Console.WriteLine("ERROR");
            return x * y;
        }
    }
}
