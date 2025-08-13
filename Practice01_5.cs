using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Enter: A (Area), P (Perimeter), X (Exit)");
        string choice = Console.ReadLine();

        if (choice != "X")
        {
            Console.Write("Enter radius: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            switch (choice)
            {
                case "A":
                    double area = 3.1416 * radius * radius;
                    Console.WriteLine("Area of the circle: " + area);
                    break;
                case "P":
                    double perimeter = 2 * 3.1416 * radius;
                    Console.WriteLine("Perimeter of the circle: " + perimeter);
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Exiting program...");
        }
    }
}