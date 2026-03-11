
using System;

class Program
{
    static void Main()
    {
        int op = 0;

        while (op != 5)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1 - Somar dois numeros");
            Console.WriteLine("2 - Subtrair dois numeros");
            Console.WriteLine("3 - Multiplicar dois numeros");
            Console.WriteLine("4 - Dividir dois numeros");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha uma opçao: ");

            op = int.Parse(Console.ReadLine());

            double n1, n2;

            switch (op)
            {
                case 1:
                    Console.Write("digite o primeiro numero: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("digite o segundo numero: ");
                    n2 = double.Parse(Console.ReadLine());

                    Console.WriteLine("Resultado: " + (n1 + n2));
                    break;

                case 2:
                    Console.Write("digite o primeiro numero: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("digite o segundo numero: ");
                    n2 = double.Parse(Console.ReadLine());

                    Console.WriteLine("resultado: " + (n1 - n2));
                    break;

                case 3:
                    Console.Write("digite o primeiro numero: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("digite o segundo numero: ");
                    n2 = double.Parse(Console.ReadLine());

                    Console.WriteLine("Resultado: " + (n1 * n2));
                    break;

                case 4:
                    Console.Write("digite o primeiro numero: ");
                    n1 = double.Parse(Console.ReadLine());

                    Console.Write("digite o segundo numero: ");
                    n2 = double.Parse(Console.ReadLine());

                    Console.WriteLine("Resultado: " + (n1 / n2));
                    break;

                case 5:
                    Console.WriteLine("saindo");
                    break;

                default:
                    Console.WriteLine("opçao invalida");
                    break;
            }

            Console.WriteLine();
        }
    }
}