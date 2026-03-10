using System;
class Program
{
    static void Main()
    { 
       int may= Mayor(9,100);
            Console.WriteLine($"EL NUMERO MAYOR ENTRE 9 Y 100 ES: {may}");
        int Mayor (int a, int b)
        {
            return a>b?a:b;
        }
    }
    
}