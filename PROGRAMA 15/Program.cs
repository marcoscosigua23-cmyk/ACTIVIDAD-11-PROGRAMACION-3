using System;
class Program
{
    static void Main()
    {
        
        int par = EsPar(4);
        if (par == 0)
        {
            Console.WriteLine("EL NUMERO ES PAR");
        }
        else
        {
            Console.WriteLine("EL NUMERO ES IMPAR");
        }

        int EsPar (int a)
        {
            return a % 2;
        }

    }
}