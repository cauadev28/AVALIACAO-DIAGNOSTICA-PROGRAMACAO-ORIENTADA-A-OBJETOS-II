using System;

class Program
{
    static void Main()
    {
        string[] nome = new string[5];
        double[] nota = new double[5];

        int cont = 0;
        int op = 0;

        while (op != 4)
        {
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Mostrar media");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha: ");

            op = int.Parse(Console.ReadLine());

            if (op == 1)
            {
                if (cont < 5)
                {
                    Console.Write("Nome: ");
                    nome[cont] = Console.ReadLine();

                    Console.Write("Nota: ");
                    nota[cont] = double.Parse(Console.ReadLine());

                    cont++;
                }
                else
                {
                    Console.WriteLine("Ja tem 5 alunos");
                }
            }

            else if (op == 2)
            {
                for (int i = 0; i < cont; i++)
                {
                    Console.WriteLine(nome[i] + " - " + nota[i]);
                }
            }

            else if (op == 3)
            {
                double soma = 0;

                for (int i = 0; i < cont; i++)
                {
                    soma = soma + nota[i];
                }

                if (cont > 0)
                {
                    Console.WriteLine("Media: " + (soma / cont));
                }
                else
                {
                    Console.WriteLine("nenhum aluno ainda");
                }
            }

            else if (op == 4)
            {
                Console.WriteLine("fim do programa");
            }
        }
    }
}