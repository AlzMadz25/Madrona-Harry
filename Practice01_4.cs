using System;

class Program
{
    static void Main()
    {
        int score = 48;

        string result = (score >= 50) ? "Passed" : "Failed";
        Console.WriteLine(result);
    }
}