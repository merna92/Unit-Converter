using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace Unit_Converter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Welcome To The Unit Converter");
                Console.WriteLine("Choose The Conversion Type :  ");
                Console.WriteLine("1.Length (meter <-> Kelometer)");
                Console.WriteLine("2.Weight (gram <-> Kelogram)");
                Console.WriteLine("3.Temperature (Celsius <-> Fahrenheit)");
                int choise = int.Parse(Console.ReadLine());

                double value;
                double result;
                string fromunit;
                string tounit;
                //chek options
                switch (choise)
                {
                    case 1:
                        Console.WriteLine("Enter Value :");
                        value = double.Parse(Console.ReadLine());
                        Console.WriteLine("From Unit (meter/km):");
                        fromunit = Console.ReadLine().ToLower();
                        Console.WriteLine("To Unit (meter/km)");
                        tounit = Console.ReadLine().ToLower();
                        if (fromunit == "meter" && tounit == "km")
                            result = value / 1000;
                        else if (fromunit == "km" && tounit == "meter")
                            result = value * 1000;
                        else
                        {
                            Console.WriteLine("Invalid Units ...!");
                            return;
                        }


                        Console.WriteLine($"Result :{result}");
                        Console.WriteLine("...................................................");
                        break;
                        
                    case 2:
                        Console.WriteLine("Enter Value :");
                        value = double.Parse(Console.ReadLine());
                        Console.WriteLine("From Unit (gram/kg):");
                        fromunit = Console.ReadLine().ToLower();
                        Console.WriteLine("To Unit (gram/kg)");
                        tounit = Console.ReadLine().ToLower();
                        if (fromunit == "gram" && tounit == "kg")
                            result = value / 1000;
                        else if (fromunit == "kg" && tounit == "gram")
                            result = value * 1000;
                        else
                        {
                            Console.WriteLine("Invalid Units ...!");
                            return;
                        }


                        Console.WriteLine($"Result :{result}");
                        Console.WriteLine("...................................................");
                        break;

                    case 3:
                        Console.WriteLine("Enter Value :");
                        value = double.Parse(Console.ReadLine());
                        Console.WriteLine("From Unit (c/f):");
                        fromunit = Console.ReadLine().ToLower();
                        Console.WriteLine("To Unit (c/f)");
                        tounit = Console.ReadLine().ToLower();
                        if (fromunit == "c" && tounit == "f")
                            result = (value * 9 / 5) + 32;
                        else if (fromunit == "km" && tounit == "meter")
                            result = (value - 32) * 5 / 9;
                        else
                        {
                            Console.WriteLine("Invalid Unit ...!");
                            return;
                        }


                        Console.WriteLine($"Result :{result}");
                        Console.WriteLine("...................................................");
                        break;
                    default:
                        Console.WriteLine("Invalid Choise ..!");
                        break;

                }

            }
        }
    }
}
