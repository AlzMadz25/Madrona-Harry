using System;

class Program
{
    static void Main()
    {
        int age = 40;
        double income = 80000;

        if (age >= 25)
        {
            if (age <= 35)
            {
                if (income > 50000)
                {
                    Console.WriteLine("Young Professional");
                }
                else
                {
                    Console.WriteLine("Other");
                }
            }
        }

        else if (age >= 36)
        {
            if (age <= 55)
            {
                if (income > 70000)
                {
                    Console.WriteLine("Middle-Aged Professional");
                }
                else
                {
                    Console.WriteLine("Other");
                }
            }
        }

        else if (age >= 56)
        {
            if (income < 30000)
            {
                Console.WriteLine("Senior Citizen");
            }
            else
            {
                Console.WriteLine("Other");
            }
        }

        else
        {
            Console.WriteLine("Other");
        }
    }
}
