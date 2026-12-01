using AdventOfCodeBase;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode_2025
{
    internal class Factory
    {
        static bool isSecond;
        public static long GetInput()
        {
            long result = 0;
            isSecond = InputGatherer.GetUserInput("Factory");
            Queue<string> fileQueue = InputGatherer.GetInputs("10 - Factory");
            List<int> buttons = [];
            Stopwatch watch = new();
            int output = 0;
            watch.Restart();
            while (fileQueue.Count > 0)
            {
                buttons.Clear();
                string[] input = fileQueue.Dequeue().Split(' ');
                int[] joltages = new int[input[0].Length - 2];
                output = GetBinary(input[0].Substring(1, input[0].Length - 2));
                for (int i = 1; i < input.Length - 1; i++)
                {
                    int adder = 0;
                    for (int j = 1; j < input[i].Length - 1; j += 2)
                        adder += (int)Math.Pow(2, input[0].Length - 3 - (input[i][j] - '0'));
                    buttons.Add(adder);
                }
                joltages = [.. input[^1][1..^1].Split(',').Select(int.Parse)];

                if (!isSecond)
                    result += SolveFirst(output, buttons);
                else
                    result += SolveSecond(joltages, buttons);
            }

            //Implement Puzzle
            watch.Stop();
            Console.WriteLine($"The program took {watch.ElapsedMilliseconds}ms");
            return result;
        }

        static long SolveFirst(int output, List<int> buttons)
        {
            Dictionary<int, long> cache = [];
            Queue<(int currentLights, long presses)> queue = new();
            queue.Enqueue((0, 0));
            while (queue.Count > 0)
            {
                (int currentLights, long presses) = queue.Dequeue();
                if (cache.ContainsKey(currentLights))
                    continue;
                cache[currentLights] = presses;
                if (currentLights == output)
                    return presses;
                foreach (int i in buttons)
                    queue.Enqueue((currentLights ^ i, presses + 1));

            }
            return 0;
        }

        static long SolveSecond(int[] joltages, List<int> buttons)
        {
            Dictionary<int[], long> cache = [];
            Queue<(int[] currentJoltage, long presses)> queue = new();
            queue.Enqueue((EmptyArray(joltages.Length), 0));
            while (queue.Count > 0)
            {
                (int[] currentJoltage, long presses) = queue.Dequeue();
                if (cache.ContainsKey(currentJoltage) || IsAbove(currentJoltage, joltages))
                    continue;
                cache[currentJoltage] = presses;
                if (NiceToHave.EqualsEnumerable<int>(currentJoltage, joltages))
                    return presses;
                foreach (int i in buttons)
                    queue.Enqueue((GetNewJoltages([.. currentJoltage], i), presses + 1));
            }
            return 0;
        }

        public static int[] GetNewJoltages(int[] current, int button)
        {
            string binary = Convert.ToString(button, 2).PadLeft(current.Length, '0');
            for(int i = 0; i < current.Length; i++)
            {
                current[i] += binary[i] - '0';
            }
            return current;
        }

        static bool IsAbove(int[] current, int[] joltages)
        {
            for (int i = 0; i < current.Length; i++)
            {
                if (current[i] >  joltages[i])
                    return true;
            }
            return false;
        }


        static int[] EmptyArray(int i) => [.. Enumerable.Repeat(0, i)];

        static int GetBinary(string input)
        {
            int result = 0;
            for (int i = 1; i <= input.Length; i++)
                result += input[input.Length - i] == '#' ? (int)Math.Pow(2, i - 1) : 0;
            return result;
        }
    }
}
