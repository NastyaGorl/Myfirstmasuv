using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Домашняя_работа_массивы
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[20];
            Random random = new Random();
            for (int i = 0; i < numbers.Length; i++)
            { 
               numbers[i] = random.Next(1, 101);
            }
            Console.WriteLine("Массив: ");
            for (int i = 0; i < numbers.Length; i++) 
            { 
                Console.WriteLine(numbers[i] + " ");
            }
            int min = numbers[0];
            int max = numbers[0];
            int max2 = numbers[0];
            int minIndex = 0;
            int maxIndex = 0;
            int kol = 0;
            for (int i = 0; i < numbers.Length; i++) 
            {
                if (numbers[i] <= min)
                {
                    min = numbers[i];
                    minIndex = i;
                }
                else if (numbers[i] > max) 
                { 
                    max = numbers[i];
                    maxIndex = i;
                }
                if (numbers[i] > max2 && numbers[i] != max) 
                {
                    max2 = numbers[i];
                }
            }
            for (int i = 0; i < numbers.Length; i++) 
            {
                for (int s = 0; s < numbers.Length; s++) 
                {
                    if (numbers[s] == numbers[i] && s != i) 
                    {
                        kol++;
                    }
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Максимальное значение: {max}, индекс максимального значения: {maxIndex +1}");
            Console.WriteLine($"Минимальное значение: {min}, индекс минимального значения: {minIndex +1}");
            Console.WriteLine($"Второе по величине число: {max2}");
            if (kol == 0)
            {
                Console.WriteLine($"В массиве нет дубликатов");
            }
            else
                Console.WriteLine($"В массиве есть дубликаты");
        }
    }
}
