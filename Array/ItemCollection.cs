using System;
using System.Collections;
using System.Linq;

namespace Array
{
    internal class ItemCollection
    {
        private ArrayList items;

        public ItemCollection()
        {
            items = new ArrayList();
        }

        public void AddItems()
        {
            Console.Write("Enter the number of items you want to add: ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count < 0)
            {
                Console.WriteLine("Invalid number. Returning to the main menu.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Enter Item {i + 1}: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int intValue))
                {
                    items.Add(intValue);
                }
                else if (double.TryParse(input, out double doubleValue))
                {
                    items.Add(doubleValue);
                }
                else if (bool.TryParse(input, out bool boolValue))
                {
                    items.Add(boolValue);
                }
                else if (string.IsNullOrEmpty(input))
                {
                    items.Add(null);
                }
                else
                {
                    items.Add(input);
                }
            }
        }

        public void DisplayItems()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Items in the collection: (empty)");
                return;
            }

            string display = string.Join(", ", items.Cast<object>().Select(item => item == null ? "null" : item.ToString()));
            Console.WriteLine("Items in the collection: " + display);
        }
    }
}
