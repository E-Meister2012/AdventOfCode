using AdventOfCodeBase;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026
{
    internal class RhythmicFactory
    {
        static bool isSecond = false;
        static List<Button> commands = [];
        static HashSet<(int num, int? depth)> possibleNumbers = [];
        public static int GetInput()
        {
            isSecond = InputGatherer.GetUserInput("Rhythmic Factory");
            Stopwatch watch = new();
            watch.Restart();
            commands = Parse(InputGatherer.GetInputs("5 - Rhythmic Factory").Dequeue());
            if (isSecond)
                PressButton(commands, null);
            else
                PressButton(commands, 3);
            watch.Stop();
            Console.WriteLine($"The program took {watch.ElapsedMilliseconds}ms");
            return possibleNumbers.Select(x => x.num).Distinct().Sum();
        }

        static void PressButton(List<Button> commands, int? leftToPress, int current = 0)
        {
            if (!possibleNumbers.Add((current, leftToPress)))
                return;
            if (leftToPress == 0)
                return;
            foreach (Button command in commands)
            {
                int next = command(current);
                if (next > 9999)
                    continue;

                PressButton(commands, leftToPress - 1, next);
            }
        }

        /// <summary>
        /// Credits to encse for this code. 
        /// https://github.com/encse/adventofcode/
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        delegate int Button(int input);
        static Button Append(int arg) => num => num * 10 + arg;
        static Button Mul(int arg) => num => num * arg;
        static Button Div(int arg) => num => num / arg;
        static Button Replace(string a, string b) => num => int.Parse(num.ToString().Replace(a, b));
        static Button Oct() => num => int.Parse(Convert.ToString(num, 8));

        static List<Button> Parse(string input)
        {
            List<Button> result = [];
            string[] parts = input.Trim('[', ']').Split("] [");

            foreach (string part in parts)
            {
                int.TryParse(Regex.Match(part, @"\d+").Value, out int arg);

                Button button = part switch
                {
                    "oct" => Oct(),
                    "bksp" => Div(10),
                    _ when part.StartsWith('/') => Div(arg),
                    _ when part.StartsWith('*') => Mul(arg),
                    _ when part.Split("->") is [string a, string b] => Replace(a, b),
                    _ => Append(arg)
                };
                result.Add(button);
            }
            return result;
        }
    }
}
