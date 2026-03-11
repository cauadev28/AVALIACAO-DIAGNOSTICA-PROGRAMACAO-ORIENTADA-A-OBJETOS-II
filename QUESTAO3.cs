using System;

class Program
{
    static void Main()
    {
        int[] nums = new int[10];
        int maior;

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Digite um numero: ");
            nums[i] = int.Parse(Console.ReadLine());
        }

        maior = nums[0];

        for (int i = 1; i < 10; i++)
        {
            if (nums[i] > maior)
            {
                maior = nums[i];
            }
        }

        Console.WriteLine("Maior numero foi: " + maior);
    }
}