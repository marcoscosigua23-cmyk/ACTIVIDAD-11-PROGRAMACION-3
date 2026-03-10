using System;
using System.Diagnostics.CodeAnalysis;
class program
{
    static void Main()
    {
        
        Console.WriteLine("Ingrese un numero: ");
        int n = int.Parse(Console.ReadLine());
        //Console.WriteLine($"La suma de los numeros anteriores a {n} es: {suma}");
        int resp= Sumar(n);
            int Sumar ( int n)
        {
           
            int suma = 0;
            for (int i = 0; i < n; i++)
            {
               suma  += i;
            }
            return suma;
        }
        

    }
}
