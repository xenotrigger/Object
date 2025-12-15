using System;
using static System.Console;

namespace Object
{
    class Program
    {
        static void Main()
        {
        Vacation.Where();
        }
        class Vacation
        {
            public static void Where()
            {
                WriteLine("Where will you go on your next vaction?");
                string? Destination = ReadLine();
                WriteLine($"Nice, I would like to go to {Destination} as well!");
            }
        }
    }
}