using System;

class program
{

    static void Main()
    {
        //1 

        //int[,] numbers =
        //{
        //    { 1, 2, 3,
        //    },
        //    { 4, 5, 6,
        //    }

        //};
        //for (int i = 0; i < numbers.GetLength(0); i++)
        //{
        //    for (int j = 0; j < numbers.GetLength(1); j++)
        //    {
        //        Console.Write(numbers[i, j] + " ");
        //    }
        //    Console.WriteLine();
        //}

        //2

        //int[,] numbers =
        //{
        //    {10, 20 },
        //    {30, 40 } 
        //};
        //int sum = 0;

        //for (int i = 0; i < numbers.GetLength(0); i++)
        //{
        //    for (int j = 0; j < numbers.GetLength(1); j++) 
        //    { sum += numbers[i, j]; }
        //}
        //Console.WriteLine($"Jami: {sum}");


        //3

        //int[,] numbers =
        //{
        //    {15, 7, 20 },
        //    {40, 12, 8 }
        //};

        //int max = numbers[0, 0];

        //for (int i = 0; i < numbers.GetLength(0); i++)
        //{
        //    for (int j = 0; j < numbers.GetLength(1); j++)
        //    {
        //        if (numbers[i,j] > max)
        //        {
        //            max = numbers[i,j];
        //        }
        //    }
        //}
        //Console.WriteLine($"Max Elements: {max}");

        int[,] numbers =
        {
            {2, 5, 8 },
            {7, 10, 3 }
        };
        int count = 0;

        for (int i = 0; i < numbers.GetLength(0); i++)
        {
            for (int j = 0; j < numbers.GetLength(1); j++)
            {
                if (numbers[i, j]% 2== 0)
                {
                    count++;
                }
            }
        }
        Console.WriteLine($"Luwi ricxvebis raodenoba: {count}");
    }
    
}