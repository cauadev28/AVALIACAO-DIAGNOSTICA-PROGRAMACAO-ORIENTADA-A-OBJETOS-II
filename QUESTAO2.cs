using System;

class Program
{
    static void Main()
    {
        int n1, n2;

        Console.Write("digite o numero inicial: ");
        n1 = int.Parse(Console.ReadLine());

        Console.Write("digite o numero final: ");
        n2 = int.Parse(Console.ReadLine());

        if (n1 >= n2)
        {
            Console.WriteLine("o primeiro numero tem que ser menor que o segundo");
        }
        else
        {
            for (int i = n1; i <= n2; i++)
            {
                Console.WriteLine(i);
            }
        }
    }
}