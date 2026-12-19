using System;
using System.Collections;

namespace Array
{
    internal class ArrayListOperations
    {
        public void Run()
        {
            Console.WriteLine("\n--- Coffee Shop ---");
            CoffeeShope coffeeShope = new CoffeeShope();
            coffeeShope.AddCoffees();
            coffeeShope.DisplayCoffees();

            Console.WriteLine("\n--- Item Collection ---");
            ItemCollection collection = new ItemCollection();
            collection.AddItems();
            collection.DisplayItems();

            Console.WriteLine("\n--- ArrayList: AddRange ---");
            var arlist = new ArrayList() { 100, "Baraa", "KIA", 5.2 };
            var arlist2 = new ArrayList() { 200, "Toyota", 52 };
            arlist.AddRange(arlist2);
            arlist2.AddRange(arlist);
            Console.Write("ArrayList elements are: ");
            for (int i = 0; i < arlist.Count; i++)
            {
                Console.Write(arlist[i] + "   ");
            }
            Console.WriteLine();

            Console.WriteLine("\n--- ArrayList: InsertRange / Insert ---");
            var arr = new ArrayList() { 1, "TurkishCoffee", 3, 4.5 };
            var arr1 = new ArrayList() { 0, "ArabicCoffee", 4, 5.5 };
            int firstElement = (int)arr[0];
            string secondElement = (string)arr[1];
            arr1.InsertRange(2, arr);
            arr.Insert(1, "icedCoffee");
            Console.WriteLine("arr1:");
            foreach (var item in arr1)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("arr:");
            foreach (var item in arr)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Indexed elements: " + firstElement + " " + secondElement);

            Console.WriteLine("\n--- ArrayList: Remove / RemoveAt / RemoveRange ---");
            var arr3 = new ArrayList();
            arr3.Add(100);
            arr3.Add("Soha");
            arr3.Add(300);
            arr3.Add("Ah");
            arr3.Add(4.5);
            arr3.Add(300);
            Console.WriteLine("Before: " + string.Join(", ", arr3.ToArray()));
            arr3.Remove("Soha");
            arr3.RemoveAt(2);
            arr3.RemoveRange(0, 2);
            Console.WriteLine("After removing 'Soha', index 2, and the first two elements: " + string.Join(", ", arr3.ToArray()));
        }
    }
}
