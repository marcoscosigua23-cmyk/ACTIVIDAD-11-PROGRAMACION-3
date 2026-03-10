using System;
class Program
{
    static void Main()
    {
       int menor= MenorDeTres(9,100,50);
            Console.WriteLine($"EL NUMERO MENOR ENTRE 9, 100 Y 50 ES: {menor}");
        int MenorDeTres(int a, int b , int c)
        {
            return Math.Min(Math.Min(a,b), c);
        }
    }
    
}