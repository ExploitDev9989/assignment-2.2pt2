using System;

namespace Office_assignment
{
    class Assignmentwo
    {
        static void Main()
        {
            Console.WriteLine("Select an option:");
            Console.WriteLine("1. Add 2 integers");
            Console.WriteLine("2. Add 3 decimals");
            Console.WriteLine("3. Multiply 2 floats");
            Console.WriteLine("4. Multiply 3 floats");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Enter first int: ");
                    int i1 = int.Parse(Console.ReadLine());

                    Console.Write("Enter second int: ");
                    int i2 = int.Parse(Console.ReadLine());

                    Console.WriteLine("Result: " + Maths.Add(i1, i2));
                    break;

                case "2":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("Enter first decimal: ");
                    decimal d1 = decimal.Parse(Console.ReadLine());

                    Console.Write("Enter second decimal: ");
                    decimal d2 = decimal.Parse(Console.ReadLine());

                    Console.Write("Enter third decimal: ");
                    decimal d3 = decimal.Parse(Console.ReadLine());

                    Console.WriteLine("Result: " + Maths.Add(d1, d2, d3));
                    break;

                case "3":
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.Write("Enter first float: ");
                    float f1 = float.Parse(Console.ReadLine());

                    Console.Write("Enter second float: ");
                    float f2 = float.Parse(Console.ReadLine());

                    Console.WriteLine("Result: " + Maths.Multiply(f1, f2));
                    break;

                case "4":
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write("Enter first float: ");
                    float f3 = float.Parse(Console.ReadLine());

                    Console.Write("Enter second float: ");
                    float f4 = float.Parse(Console.ReadLine());

                    Console.Write("Enter third float: ");
                    float f5 = float.Parse(Console.ReadLine());

                    Console.WriteLine("Result: " + Maths.Multiply(f3, f4, f5));
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid selection");
                    break;
            }

            Console.ReadKey();
        }
    }
}