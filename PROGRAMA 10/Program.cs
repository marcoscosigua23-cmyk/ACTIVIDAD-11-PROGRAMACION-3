using System;
class Program
{
    static void Main()
    {
        ImprimirRepetidos("programacion 3", 4);
        void ImprimirRepetidos(string info, int n)
        {
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"{info} ");
            }
        }

    }
}