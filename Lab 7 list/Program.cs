

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_7_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> products = new List<string>();
            Console.WriteLine("Enter 5 product names:");
           
            for (int i = 0; i < 5; i++) 
                products.Add(Console.ReadLine());

            Console.Write("Enter search keyword: ");
            string keyword = Console.ReadLine().ToLower();

            List<string> matches = products.FindAll(p => p.ToLower().Contains(keyword));
            if (matches.Count > 0)
            {
                Console.WriteLine("Matching Products:");
                foreach (var match in matches) 
                    Console.WriteLine(match);
            }
            else 
                Console.WriteLine("No products found.");
        }
    }
    }

