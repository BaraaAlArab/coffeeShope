using System;
using System.Collections.Generic;

namespace Array
{
    internal class CoffeeShope
    {
        private List<string> coffeeTypes;

        public CoffeeShope()
        {
            coffeeTypes = new List<string>();
        }

        public void AddCoffees()
        {
            Console.Write("Enter the number of coffee types you want to add: ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count < 0)
            {
                Console.WriteLine("Invalid number. Returning to the main menu.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Enter Coffee Type {i + 1}: ");
                string coffee = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(coffee))
                {
                    coffeeTypes.Add(coffee.Trim());
                }
                else
                {
                    Console.WriteLine("Coffee type cannot be empty. Skipped.");
                }
            }
        }

        public void DisplayCoffees()
        {
            if (coffeeTypes.Count == 0)
            {
                Console.WriteLine("No coffee types added yet.");
                return;
            }

            Console.WriteLine("Different types of coffee: " + string.Join(", ", coffeeTypes));
        }
    }
}
