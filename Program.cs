using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cwieczenia_kolokwium1
{
    public class Cwiczenie
    {
        static void Main(string[] args)
        {
            int[] nums = { 77, 467, 9128, 12, 3, 4, 76, 239, 9999 };
            Console.Write("Wszystkie liczby: ");
            foreach (int num in nums)
            {
                Console.Write(num + " ");
            }

            Console.WriteLine();
            Console.WriteLine();

            int wynik = FindNumbers(nums);
            Console.WriteLine("Liczby z parzystą liczbą cyfr: " + wynik);
        }
        static int FindNumbers(int[] nums)
        {
            int count = 0;

            foreach (int num in nums)
            {
                if (num.ToString().Length % 2 == 0)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
