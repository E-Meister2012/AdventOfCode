using AdventOfCodeBase;
using System.Diagnostics;
using System.Drawing;

namespace AdventOfCode_2025
{
    internal class Playground
    {
        static bool isSecond;
        public static long GetInput()
        {
            int neededAttempts = 0;
            int attempts = 1;
            long result = 0;
            isSecond = InputGatherer.GetUserInput("Playground");
            Queue<string> fileQueue = InputGatherer.GetInputs("8 - Playground");
            Stopwatch watch = new();
            HashSet<Point3D> points = [];
            HashSet<Point3D> usedPoints = [];
            List<HashSet<Point3D>> connections = [];
            watch.Restart();
            if(!isSecond)
            {
                while (neededAttempts == 0)
                {
                    Console.Write("How many attempts are allowed?   ");
                    _ = int.TryParse(Console.ReadLine(), out neededAttempts);
                }

            }
            while (fileQueue.Count > 0)
            {
                string[] input = fileQueue.Dequeue().Split(',');
                Point3D point = new(int.Parse(input[0]), int.Parse(input[1]),
                    int.Parse(input[2]));
                points.Add(point);
            }

            PriorityQueue<(Point3D, Point3D), double> priority = new();
            foreach (var p in points.Pairs())
                priority.Enqueue(p, p.Item1.Distance(p.Item2));
            while (priority.Count > 0)
            {
                (Point3D point1, Point3D point2) currentPoints = priority.Dequeue();
                var existingConnections = connections.Where(x => x.Contains(currentPoints.point1) || x.Contains(currentPoints.point2));
                if (!existingConnections.Any())
                {
                    HashSet<Point3D> newSet = [];
                    newSet.Add(currentPoints.point1);
                    newSet.Add(currentPoints.point2);
                    connections.Add(newSet);
                }
                if (existingConnections.Count() == 1)
                {
                    bool containsFirst = existingConnections.First().Contains(currentPoints.point1);
                    bool containsSecond = existingConnections.First().Contains(currentPoints.point2);
                    if (containsFirst && !containsSecond)
                        existingConnections.First().Add(currentPoints.point2);
                    else if (!containsFirst && containsSecond)
                        existingConnections.First().Add(currentPoints.point1);
                }
                if (existingConnections.Count() == 2)
                {
                    existingConnections.First().UnionWith(existingConnections.Last());
                    connections.Remove(existingConnections.Last());
                }
                usedPoints.Add(currentPoints.point1);
                usedPoints.Add(currentPoints.point2);
                if(usedPoints.Count == points.Count && connections.Count == 1)
                {
                    result = currentPoints.point1.x * currentPoints.point2.x;
                    break;
                }
                if (!isSecond && attempts == neededAttempts)
                {
                    connections = connections.OrderByDescending(c => c.Count()).ToList();
                    result = connections[0].Count * connections[1].Count * connections[2].Count;
                    break;
                }
                attempts++;
            }

            watch.Stop();
            Console.WriteLine($"The program took {watch.ElapsedMilliseconds}ms");
            return result;
        }

    }
    internal class Point3D(int x, int y, int z)
    {
        public int x = x;
        public int y = y;
        public int z = z;

        public double Distance(Point3D p) => Math.Sqrt(Math.Pow(p.x - x, 2) + Math.Pow(p.y - y, 2) + Math.Pow(p.z - z, 2));

    }
}

