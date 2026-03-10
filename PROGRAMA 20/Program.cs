using System;
class Program
{
    static void Main()
    { 
        int tex=ContarLetras ("PROGRAMACION");
        Console.WriteLine($"LA CANTIDAD DE LETRAS DE LA PALABRA PROGRAMACION ES: {tex}");
        int ContarLetras(string texto)
        {
            return texto.Length;
        }
    }
    
}