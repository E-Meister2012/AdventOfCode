using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCodeBase
{
    public static class NiceToHave
    {
        public static Point[] directions = new Point[]
        {
                new(1,0), //East
                new(0,1), //South
                new(-1,0), //West
                new(0,-1) //North
        };

        /// <summary>
        /// Credit to David Camp(Bpendragon) for the 3 following classes
        /// https://github.com/Bpendragon
        /// </summary>
        /// <param name="m"></param>
        /// <param name="n"></param>
        /// <returns></returns>

        private static IEnumerable<int[]> Combinations(int m, int n)
        {
            int[] result = new int[m];

            Stack<int> stack = new(m);
            stack.Push(0);
            while (stack.Count > 0)
            {
                int index = stack.Count - 1;
                int value = stack.Pop();
                while (value < n)
                {
                    result[index++] = value++;
                    stack.Push(value);
                    if (index != m) continue;
                    yield return (int[])result.Clone();
                    break;
                }
            }
        }

        public static bool EqualsEnumerable<T>(IList<T> list1, IList<T> list2)
        {
            if(list1.Count != list2.Count) return false;    
            return list1.SequenceEqual(list2);
        }

        public static IEnumerable<IEnumerable<T>> Combinations<T>(this IEnumerable<T> array, int m)
        {
            if (array.Count() < m)
                throw new ArgumentException("Array length can't be less than number of selected elements");
            if (m < 1)
                throw new ArgumentException("Number of selected elements can't be less than 1");
            T[] result = new T[m];
            foreach (int[] j in Combinations(m, array.Count()))
            {
                for (int i = 0; i < m; i++)
                {
                    result[i] = array.ElementAt(j[i]);
                }
                yield return (IEnumerable<T>)result.Clone();
            }
        }

        public static IEnumerable<(T, T)> Pairs<T>(this IEnumerable<T> array)
        {
            if (array.Count() < 2)
                throw new ArgumentException("Array length can't be less than number of selected elements");
            T[] result = new T[2];
            foreach (int[] j in Combinations(2, array.Count()))
            {
                yield return (array.ElementAt(j[0]), array.ElementAt(j[1]));
            }
        }

    }
}
