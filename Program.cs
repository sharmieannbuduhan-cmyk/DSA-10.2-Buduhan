
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] names1 = new string[]
        {
            "mahesh", "sabnis", "manish", "sharma", "saket", "karnik"
        };

        string[] Names2 = new string[]
        {
            "suprotim", "agarwal", "vikram", "pendse", "mahesh", "mitkari"
        };

        HashSet<string> setN1 = new HashSet<string>(names1);
        HashSet<string> setN2 = new HashSet<string>(Names2);

        Console.WriteLine("Data in First HashSet");
        foreach (var n in setN1)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine("------------------------------");

        Console.WriteLine("Data in Second HashSet");
        foreach (var n in setN2)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine("------------------------------");

        HashSet<string> union = new HashSet<string>(setN1);
        union.UnionWith(setN2);
        Console.WriteLine("UNION:");
        foreach (var n in union)
            Console.WriteLine(n);
        Console.WriteLine("Number of Items: " + union.Count);

        Console.WriteLine("------------------------------");

        HashSet<string> intersection = new HashSet<string>(setN1);
        intersection.IntersectWith(setN2);
        Console.WriteLine("INTERSECTION:");
        foreach (var n in intersection)
            Console.WriteLine(n);
        Console.WriteLine("Number of Items: " + intersection.Count);

        Console.WriteLine("------------------------------");

        HashSet<string> difference = new HashSet<string>(setN1);
        difference.ExceptWith(setN2);
        Console.WriteLine("DIFFERENCE:");
        foreach (var n in difference)
            Console.WriteLine(n);
        Console.WriteLine("Number of Items: " + difference.Count);

        Console.WriteLine("------------------------------");

        HashSet<string> symmetric = new HashSet<string>(setN1);
        symmetric.SymmetricExceptWith(setN2);
        Console.WriteLine("SYMMETRIC DIFFERENCE:");
        foreach (var n in symmetric)
            Console.WriteLine(n);
        Console.WriteLine("Number of Items: " + symmetric.Count);

        Console.ReadKey();
    }
}

