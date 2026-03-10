using System;
class program
{
    static void Main()
    {
        Console.WriteLine("Ingrese un numero: ");
        int n = int.Parse(Console.ReadLine());

        primo(n);

        int primo(int n)
        {
            int cont = 0;
            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                {
                    cont++;
                }
            }
            if (cont == 2)
            {
                Console.WriteLine($"El numero {n} es primo");
            }
            else
            {
                Console.WriteLine($"El numero {n} no es primo");
            }
            return cont;
        }

    }
}