using AdventOfCodeBase;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace AdventOfCode2026
{
    internal class FoggyForrest
    {
        static bool isSecond = false;
        static Queue<string> fileQueue = [];
        static int length, width;
        readonly static HashSet<Point> trees = [];
        static HashSet<(Point, Point, Point, Point)> completedSquares = [];

        public static int GetInput()
        {
            isSecond = InputGatherer.GetUserInput("Foggy Forrest");
            fileQueue = InputGatherer.GetInputs("3 - FoggyForrest");
            length = fileQueue.Count;
            width = fileQueue.Peek().Length;
            Stopwatch watch = new();
            watch.Restart();
            while (fileQueue.Count > 0)
            {
                string input = fileQueue.Dequeue();
                for (int x = 0; x < width; x++)
                {
                    if (input[x] == '#')
                        trees.Add(new Point(x, length - fileQueue.Count - 1));
                }
            }
            Solve();
            watch.Stop();
            Console.WriteLine($"The program took {watch.ElapsedMilliseconds}ms");
            return completedSquares.Count();
        }

        static void Solve()
        {
            foreach (Point tree in trees)
            {
                foreach (Point pair in trees)
                {
                    if (pair.X < tree.X || pair.Y < tree.Y || pair == tree) continue;
                    if (pair.X != tree.X && pair.Y != tree.Y && !isSecond) continue;
                    Point distance = new(pair.X - tree.X, pair.Y - tree.Y);

                    Point point1 = new(tree.X - distance.Y, tree.Y + distance.X);
                    Point point2 = new(pair.X - distance.Y, pair.Y + distance.X);
                    
                    if (trees.Contains(point1) && trees.Contains(point2))
                    {
                        Point[] corners = [.. new[] { tree, pair, point1, point2 }
                            .OrderBy(p => p.X)
                            .ThenBy(p => p.Y)];
                        completedSquares.Add((corners[0], corners[1], corners[2], corners[3]));
                    }
                }
            }

        }
    }
}
