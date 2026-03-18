using System;

class Program
{
    static void Main()
    {
        int[] arr = { 2, 7, 11, 15 };
        int hedef = 9;

        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[i] + arr[j] == hedef)
                {
                    Console.WriteLine("Indexler: " + i + " ve " + j);
                }
            }
        }
    }
}
