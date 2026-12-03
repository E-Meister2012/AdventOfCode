using AdventOfCodeBase;
using System.Diagnostics;

namespace AdventOfCode2026
{
    internal class DustyShed
    {
        static bool isSecond = false;
        static readonly Dictionary<int, int> idCounts = [];
        static Queue<string> fileQueue = [];
        static int result = 1;
        public static int GetInput()
        {
            isSecond = InputGatherer.GetUserInput("Dusty Shed");
            fileQueue = InputGatherer.GetInputs("1 - DustyShed");
            Stopwatch watch = new();
            watch.Restart();
            Solve();
            watch.Stop();
            Console.WriteLine($"The program took {watch.ElapsedMilliseconds}ms");
            return result;
        }

        static void Solve()
        {
            while (fileQueue.Count > 0)
            {
                int id = int.Parse(fileQueue.Dequeue());

                idCounts[id] = idCounts.GetValueOrDefault(id) + 1;
            }

            var orderedIds = idCounts.OrderByDescending(x => x.Value);

            var validIds = isSecond ? orderedIds.TakeLast(3) : orderedIds.Take(3);

            foreach (var id in validIds)
                result *= id.Key;
        }

    }
}
