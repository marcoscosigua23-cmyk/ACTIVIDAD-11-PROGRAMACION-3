using System;
class Program
{
    static void Main()
    { 
       int mul= EsMultiplo (8,4);
         if (mul == 0)
            {
                Console.WriteLine("EL PRIMER NUMERO ES MULTIPLO DEL SEGUNDO");
        }
        else       {
                Console.WriteLine("EL PRIMER NUMERO NO ES MULTIPLO DEL SEGUNDO");
        }

        int EsMultiplo(int a, int b)
            {
                return a % b;
            }
    }
    
}