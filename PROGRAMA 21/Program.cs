using System;
class Program
{
    static void Main()
    {
       
        int v = ContarVocales("UNIVERSIDAD");
        Console.WriteLine($"LA CANTIDAD DE VOCALES DE LA PALABRA UNIVERSIDAD ES: {v}");
        int  ContarVocales (string c)
        { 
            return c.Count(ch => "AEIOUaeiou".Contains(ch));
        }
    }
    
}