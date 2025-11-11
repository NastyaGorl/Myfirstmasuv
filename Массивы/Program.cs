using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Массивы
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[15];
            Random random = new Random();

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(-10, 11);
            }
            Console.WriteLine("Массив");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            int positiveCout = 0;
            int negativeCout = 0;
            int zeroCout = 0;
            int positiveSum = 0;
            int negativeSum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > 0)
                {
                    positiveCout++;
                    positiveSum = positiveSum + numbers[i];
                }
                else if (numbers[i] < 0)
                {
                    negativeCout++;
                    negativeSum = negativeSum + numbers[i];
                }
                else
                {
                    zeroCout++;
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Количество положительных чисел:{positiveCout}. Сумма положительных чисел:{positiveSum}");
            Console.WriteLine($"Количество отрицательных чисел:{negativeCout}. Сумма отрицательных чисел:{negativeSum}");
            Console.WriteLine("Количество нулей" + " " + zeroCout);
        }
    }
}
