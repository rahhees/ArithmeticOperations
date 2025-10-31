using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArithmeticOperations
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the First Number");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the Second Number");
            int num2 = Convert.ToInt32(Console.ReadLine());

            int sum = num1 + num2;
            int diff = num1 - num2;
            int mult = num1 * num2;
            double div = num1/num2;

            Console.WriteLine("Results");
            Console.WriteLine($"Addition:{sum}");
            Console.WriteLine($"Subtraction:{diff}");
            Console.WriteLine($"Multiplication:{mult}");
            Console.WriteLine($"Division:{div}");




        }
    }
}
