using System;

class program
{
        static int GetLenght(string name)
        {
            return name.Length;
        }
    

    static void Main()
    {

        //1 

        //Console.Write("Enter Number: ");
        //int number = int.Parse(Console.ReadLine());

        //string result = number % 2 == 0 ? "luwia" : "kentia";

        //Console.WriteLine(result);

        //2

        //Console.Write("Enter Name: ");
        //string name = Console.ReadLine();

        //int length = GetLenght(name);

        //Console.WriteLine($"Symbols: {length}"); 

        //3

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.WriteLine($"Upper: {name.ToUpper()}");
        Console.WriteLine($"Lower: {name.ToLower()}");
        Console.WriteLine($"Symbols: {name.Length}");
        Console.WriteLine($"Contains a: {name.ToLower().Contains("a")}");

    }



}