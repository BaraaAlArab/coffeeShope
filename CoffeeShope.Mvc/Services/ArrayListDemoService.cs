using System.Collections;
using CoffeeShope.Mvc.ViewModels;

namespace CoffeeShope.Mvc.Services;

/// <summary>
/// Produces the same ArrayList demonstration that the console app prints,
/// formatted for the web page.
/// </summary>
public class ArrayListDemoService
{
    public ArrayListDemoViewModel Run()
    {
        var model = new ArrayListDemoViewModel
        {
            Intro = "This page shows the same non-generic ArrayList operations demonstrated by the console application: AddRange, InsertRange, Insert, Remove, RemoveAt and RemoveRange. ArrayList stores objects, so it can hold mixed types such as ints, doubles and strings."
        };

        // 1. AddRange
        var arlist = new ArrayList() { 100, "Baraa", "KIA", 5.2 };
        var arlist2 = new ArrayList() { 200, "Toyota", 52 };
        arlist.AddRange(arlist2);
        arlist2.AddRange(arlist);

        model.Sections.Add(new ArrayListDemoSection
        {
            Title = "AddRange",
            Description = "Adds the elements of another collection to the end of the ArrayList.",
            Lines = new List<string>
            {
                "arlist  = 100, Baraa, KIA, 5.2",
                "arlist2 = 200, Toyota, 52",
                "arlist.AddRange(arlist2)  ->  " + Join(arlist),
                "arlist2.AddRange(arlist)  ->  " + Join(arlist2)
            }
        });

        // 2. InsertRange / Insert / indexing
        var arr = new ArrayList() { 1, "TurkishCoffee", 3, 4.5 };
        var arr1 = new ArrayList() { 0, "ArabicCoffee", 4, 5.5 };
        int firstElement = (int)arr[0]!;
        string secondElement = (string)arr[1]!;
        arr1.InsertRange(2, arr);
        arr.Insert(1, "icedCoffee");

        model.Sections.Add(new ArrayListDemoSection
        {
            Title = "InsertRange / Insert",
            Description = "InsertRange inserts a whole collection at a given index; Insert adds a single element at a given index.",
            Lines = new List<string>
            {
                "arr  = 1, TurkishCoffee, 3, 4.5",
                "arr1 = 0, ArabicCoffee, 4, 5.5",
                "arr1.InsertRange(2, arr)  ->  " + Join(arr1),
                "arr.Insert(1, \"icedCoffee\")  ->  " + Join(arr),
                "Indexed reads: arr[0] = " + firstElement + " (int), arr[1] = " + secondElement + " (string)"
            }
        });

        // 3. Remove / RemoveAt / RemoveRange
        var arr3 = new ArrayList() { 100, "Soha", 300, "Ah", 4.5, 300 };
        string before = Join(arr3);
        arr3.Remove("Soha");
        string afterRemove = Join(arr3);
        arr3.RemoveAt(2);
        string afterRemoveAt = Join(arr3);
        arr3.RemoveRange(0, 2);
        string afterRemoveRange = Join(arr3);

        model.Sections.Add(new ArrayListDemoSection
        {
            Title = "Remove / RemoveAt / RemoveRange",
            Description = "Remove deletes by value, RemoveAt deletes by index, and RemoveRange deletes a range of indexes.",
            Lines = new List<string>
            {
                "Initial                     ->  " + before,
                "Remove(\"Soha\")              ->  " + afterRemove,
                "RemoveAt(2)                 ->  " + afterRemoveAt,
                "RemoveRange(0, 2)           ->  " + afterRemoveRange
            }
        });

        return model;
    }

    private static string Join(ArrayList list)
    {
        if (list.Count == 0)
        {
            return "(empty)";
        }

        var parts = new List<string>();
        foreach (var item in list)
        {
            parts.Add(item == null ? "null" : item.ToString() ?? string.Empty);
        }

        return string.Join(", ", parts);
    }
}
