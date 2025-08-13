using Day_01_G03; // Assuming this is the namespace for your ListGenerator
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment_Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Calling the methods here to show the results
            Question1();
            Question2();
            Question3();

            // To keep the console window open
            Console.ReadKey();
        }

        #region Question 1: Find all products that are out of stock.
        static void Question1()
        {
            Console.WriteLine("--- Question 1: Out of stock products ---");
            // I'll use a simple query to get products where UnitsInStock is 0.
            var outOfStockProducts = from p in ListGenerator.ProductsList
                                     where p.UnitsInStock == 0
                                     select p;

            // Now, just loop and print them.
            foreach (var product in outOfStockProducts)
            {
                Console.WriteLine(product);
            }
            Console.WriteLine("\n");
        }
        #endregion

        #region Question 2: Find all products that are in stock and cost more than 3.00 per unit.
        static void Question2()
        {
            Console.WriteLine("--- Question 2: In stock & cost > 3.00 ---");
            // This needs two conditions in the where clause.
            var expensiveInStockProducts = from p in ListGenerator.ProductsList
                                           where p.UnitsInStock > 0 && p.UnitPrice > 3.00M
                                           select p;

            foreach (var product in expensiveInStockProducts)
            {
                Console.WriteLine(product);
            }
            Console.WriteLine("\n");
        }
        #endregion

        #region Question 3: Returns digits whose name is shorter than their value.
        static void Question3()
        {
            Console.WriteLine("--- Question 3: Digit names shorter than their value ---");
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            // This overload of 'Where' gives us the index, which is the digit's value.
            // So I can compare the string length to its index.
            var shortDigitNames = Arr.Where((digit, index) => digit.Length < index);

            foreach (var digit in shortDigitNames)
            {
                Console.WriteLine($"The word '{digit}' is shorter than its value.");
            }
            Console.WriteLine("\n");
        }
        #endregion
    }
}

