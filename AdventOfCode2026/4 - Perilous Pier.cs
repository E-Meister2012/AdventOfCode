using AdventOfCodeBase;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Text;

namespace AdventOfCode2026
{
    internal class PerilousPier
    {
        static bool isSecond = false;
        static Queue<string> fileQueue = [];
        static int result = 0;
        public static int GetInput()
        {
            isSecond = InputGatherer.GetUserInput("Perilous Pier");
            fileQueue = InputGatherer.GetInputs("4 - Perilous Pier");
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
                string current = "";
                if (isSecond)
                {
                    while (fileQueue.Count > 0)
                        current += fileQueue.Dequeue();
                }
                else
                    current = fileQueue.Dequeue();
                if (current.Length == 1)
                {
                    result++;
                    continue;
                }
                for (int length = 1; length <= current.Length; length++)
                {
                    char[] tester = new char[length];
                    for(int i = 0; i < tester.Length; i++)
                        tester[i] = '_';

                    bool isValid = true;
                    for (int i = 0; i < tester.Length; i++)
                    {
                        int counter = i;
                        while (counter < current.Length)
                        {
                            if (current[counter] == '?')
                            {
                                counter += tester.Length;
                                continue;
                            }
                            if (tester[i] == '_')
                            {
                                tester[i] = current[counter];
                                counter += tester.Length;
                                continue;
                            }
                            if (tester[i] != current[counter])
                            {
                                isValid = false;
                                break;
                            }
                            counter += tester.Length;
                        }
                        if (!isValid)
                            break;
                    }
                    if (isValid || length == current.Length)
                    {
                        result += length;
                        break;
                    }
                }
                    
            }
        }

    }
}
