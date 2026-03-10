using System;
class Program
{
    static void Main()
    { 
        int Pos=Positivo (9);
            if (Pos == 0)
            {
                Console.WriteLine("EL NUMERO ES NEGATIVO");
            }
            else
            {
                Console.WriteLine("EL NUMERO ES POSITIVO");
        }
        int Positivo(int n)
        {
           return n>0?1:0;
        }
    }
    
}