// Write a program in C# Sharp to find the +ve numbers from a list of numbers using where conditions in LINQ Query.
//Input: { 2, -1, 3, -3, 10, -200}
//Expected output: { 2, 3, 10}

using System;
using System.Linq;
using System.Collections.Generic;

namespace PositiveNumbersLINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            // Input list
            List<int> numbers = new List<int> { 2, -1, 3, -3, 10, -200 };

            // LINQ query to get positive numbers
            var positiveNumbers = from num in numbers
                                  where num > 0
                                  select num;

            // Display result
            Console.WriteLine("Positive numbers are: { " + string.Join(", ", positiveNumbers) + " }");

            Console.ReadLine();
        }
    }
}

