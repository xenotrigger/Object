using System;
using static System.Console;

namespace Object
{
    class Program
    {
        static void Main()
        {
            Vacation trip = new Vacation();
            trip.Where();
        }

        class Vacation
        {
            
            public string? Destination { get; set; }

            public void Where()
            {
                WriteLine("Where will you go on your next vacation?");
                
                Destination = ReadLine();   
                
                WriteLine($"Nice, I would like to go to {Destination} as well!");
            }
        }
    }
}
