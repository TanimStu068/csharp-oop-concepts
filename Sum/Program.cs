using System;

class Program
{
    static void SwapAndSum(ref int a, ref int b, out int sum)
    {
        int tmp = a;
        a = b;
        b = tmp;

        sum = a + b;
    }

    static void Main()
    {
        int num1 = 10, num2 = 20;
        int total;

        Console.WriteLine("Before swapping: num1 = {0}, num2 = {1}", num1, num2);

        SwapAndSum(ref num1, ref num2, out total);

        Console.WriteLine("Afer Swapping: num1 = {0}, num2 = {1}", num1, num2);
        Console.WriteLine("Sum of numbers: {0}", total);
    }
}