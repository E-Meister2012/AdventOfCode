using AdventOfCodeBase;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AdventOfCode2026
{
    internal class FulminatingFarmland
    {
        static bool isSecond = false;
        static int previousNode = 1, currentNode;
        static Queue<string> fileQueue = [];
        static int result = 1;
        public static int GetInput()
        {
            isSecond = InputGatherer.GetUserInput("Fulminating Farmland");
            fileQueue = InputGatherer.GetInputs("2 - FulminatingFarmland");

            Stopwatch watch = new();
            watch.Restart();
            if (!isSecond)
                Solve();
            else
                result = fileQueue.Dequeue().Length * 6 - 5;
            watch.Stop();
            Console.WriteLine($"The program took {watch.ElapsedMilliseconds}ms");
            return result;
        }

        static void Solve()
        {
            result = 0;
            while (fileQueue.Count > 0)
            {
                Queue<int> checkpoints = new([.. fileQueue.Dequeue().Select(c => GetLocations(c))]);
                while (checkpoints.Count > 0)
                {
                    currentNode = checkpoints.Dequeue();
                    if (currentNode == previousNode)
                        result += 6;
                    else
                    {
                        int diff = currentNode - previousNode;
                        result += diff > 0 ? diff : diff + 6;
                        previousNode = currentNode;
                    }
                }
            }
        }
        static int GetLocations(char c) => c switch
        {
            'r' => 1,
            'o' => 2,
            'y' => 3,
            'g' => 4,
            'b' => 5,
            'v' => 6,
            _ => 0
        };
    }
}
