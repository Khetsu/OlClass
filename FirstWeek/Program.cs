using System;

class Program
{
    static void Main()
    {
        //1

        //Console.Write("Enter Your Name: ");
        //var name = Console.ReadLine();

        //Console.Write("Enter Your Surname: ");
        //var surname = Console.ReadLine();

        //Console.Write("Enter Your Age: ");
        //var age = Console.ReadLine();

        //Console.Write("Enter Your Height: ");
        //var height = double.Parse(Console.ReadLine());

        //Console.WriteLine($"Name: {name}");
        //Console.WriteLine($"Surname: {surname}");
        //Console.WriteLine($"Age: {age}");
        //Console.WriteLine($"Height: {height}");


        //2
        //Console.Write("Enter First Number: ");
        //double num1 = double.Parse(Console.ReadLine());

        //Console.Write("Enter Second Number: ");
        //double num2= double.Parse(Console.ReadLine());

        //Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
        //Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
        //Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
        //Console.WriteLine($"{num1} / {num2} = {num1 / num2}");

        //3

        Console.Write("Enter Name: ");
        var name = Console.ReadLine();

        Console.Write("Enter Age: ");
        var age = int.Parse(Console.ReadLine());

        Console.Write("Enter Score: ");
        var score = int.Parse(Console.ReadLine());

        var status = score >= 51 ? "Passed" : "Failed";

        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Next Year Age: {age + 1} ");
        Console.WriteLine($"Score {score}");
        Console.WriteLine($"Status: {status}");


    }
}