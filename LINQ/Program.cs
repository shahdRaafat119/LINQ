using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace LINQ
{
   
    public class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
          
            List<Product> ProductList = new List<Product>
            {
                new Product { Name = "Tea", Category = "Beverages", UnitPrice = 2.06m, UnitsInStock = 16 },
                new Product { Name = "Coffee", Category = "Beverages", UnitPrice = 5.56m, UnitsInStock = 0 },
                new Product { Name = "Laptop", Category = "Electronics", UnitPrice = 1508.80m, UnitsInStock = 5 },
                new Product { Name = "Mouse", Category = "Electronics", UnitPrice = 25.60m, UnitsInStock = 2 },
                new Product { Name = "Sugar", Category = "Condiments", UnitPrice = 1.50m, UnitsInStock = 26 }
            };

            
            Console.WriteLine("=== LINQ - Restriction Operators ===");

            Console.WriteLine("\n1. Products out of stock:");
            var outOfStockProducts = ProductList.Where(p => p.UnitsInStock == 0);
            foreach (var p in outOfStockProducts)
            {
                Console.WriteLine($"- {p.Name}");
            }

            Console.WriteLine("\n2. Products in stock and cost > 3.00:");
            var inStockAndExpensive = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
            foreach (var p in inStockAndExpensive)
            {
                Console.WriteLine($"- {p.Name} (Price: {p.UnitPrice})");
            }

         
            Console.WriteLine("\n3. Digits whose name is shorter than their value:");
            String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var shortDigits = Arr.Where((digit, index) => digit.Length < index);
            foreach (var d in shortDigits)
            {
                Console.WriteLine($"- {d}");
            }

            Console.WriteLine("\n\n=== LINQ - Element Operators ===");

            Console.WriteLine("\n1. First Product out of Stock:");
            var firstOutOfStock = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(firstOutOfStock != null ? $"- {firstOutOfStock.Name}" : "- None found");

          
            Console.WriteLine("\n2. First product whose Price > 1000:");
            var expensiveProduct = ProductList.FirstOrDefault(p => p.UnitPrice > 1000m);
            Console.WriteLine(expensiveProduct != null ? $"- {expensiveProduct.Name}" : "null");

          
            Console.WriteLine("\n3. Second number greater than 5:");
            int[] numArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondNumberGreaterThanFive = numArr.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine($"- {secondNumberGreaterThanFive}");


            Console.WriteLine("\n\n=== LINQ - Quantifiers ===");

           
            Console.WriteLine("\n1. Do any words contain 'ei'?");
            
            string[] dictionaryWords = { "receive", "deceive", "hello", "world" };
           
            bool containsEi = dictionaryWords.Any(word => word.Contains("ei"));
            Console.WriteLine($"- Answer: {containsEi}");
            Console.WriteLine("\n2. Categories with at least one product out of stock:");
            var categoriesWithOutOfStock = ProductList
                .GroupBy(p => p.Category)
                .Where(group => group.Any(p => p.UnitsInStock == 0));

            foreach (var group in categoriesWithOutOfStock)
            {
                Console.WriteLine($"- Category: {group.Key}");
                foreach (var p in group)
                {
                    Console.WriteLine($"   * {p.Name} (Stock: {p.UnitsInStock})");
                }
            }
            Console.WriteLine("\n3. Categories with all products in stock:");
            var categoriesWithAllInStock = ProductList
                .GroupBy(p => p.Category)
                .Where(group => group.All(p => p.UnitsInStock > 0));

            foreach (var group in categoriesWithAllInStock)
            {
                Console.WriteLine($"- Category: {group.Key}");
                foreach (var p in group)
                {
                    Console.WriteLine($"   * {p.Name} (Stock: {p.UnitsInStock})");
                }
            }
        }
    }
}