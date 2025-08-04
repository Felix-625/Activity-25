using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acivity_25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sum = 0;
            string input;

            while (true)
            {
                Console.Write("Enter a number or enter 'stop' to stop: ");
                input = Console.ReadLine();

                // Check if user enter stop
                if (input.Equals("stop", StringComparison.OrdinalIgnoreCase))
                {
                    break; // Exit the loop
                }

                // Try to convert input to an integer
                bool isNumber = int.TryParse(input, out int number);

                if (isNumber)
                {
                    sum += number; // Add valid number to sum
                }

            }

            Console.WriteLine("Sum of allnumbers: " + sum);
        }
    }
}
