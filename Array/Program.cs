using OrderSystem;
using System;

namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OrderManager orderManager = new OrderManager();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===============================");
                Console.WriteLine("          MAIN MENU            ");
                Console.WriteLine("===============================");
                Console.WriteLine("1. Order Management");
                Console.WriteLine("2. Coffee Shop");
                Console.WriteLine("3. Item Collection");
                Console.WriteLine("4. ArrayList Operations Demo");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        RunOrderMenu(orderManager);
                        break;
                    case "2":
                        RunCoffeeShopDemo();
                        break;
                    case "3":
                        RunItemCollectionDemo();
                        break;
                    case "4":
                        new ArrayListOperations().Run();
                        break;
                    case "5":
                        Console.WriteLine("Exit Program...");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private static void RunOrderMenu(OrderManager orderManager)
        {
            bool back = false;

            while (!back)
            {
                Console.WriteLine("\n===============================");
                Console.WriteLine("          ORDER MENU           ");
                Console.WriteLine("===============================");
                Console.WriteLine("1. Add Order");
                Console.WriteLine("2. Remove Order");
                Console.WriteLine("3. View Orders");
                Console.WriteLine("4. Back to Main Menu");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Enter your order name: ");
                        orderManager.AddOrder(Console.ReadLine());
                        break;

                    case "2":
                        Console.Write("Enter the order name to remove: ");
                        orderManager.RemoveOrder(Console.ReadLine());
                        break;

                    case "3":
                        orderManager.DisplayOrder();
                        break;

                    case "4":
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private static void RunCoffeeShopDemo()
        {
            Console.WriteLine("\n--- Coffee Shop ---");
            CoffeeShope coffeeShope = new CoffeeShope();
            coffeeShope.AddCoffees();
            coffeeShope.DisplayCoffees();
        }

        private static void RunItemCollectionDemo()
        {
            Console.WriteLine("\n--- Item Collection ---");
            ItemCollection collection = new ItemCollection();
            collection.AddItems();
            collection.DisplayItems();
        }
    }
}
