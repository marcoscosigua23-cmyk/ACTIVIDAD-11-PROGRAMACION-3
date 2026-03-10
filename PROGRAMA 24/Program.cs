using System ;
class program
{
    static void Main()
    {
        int factorial = 1;
        Console.WriteLine("Ingrese un numero: ");
        int n = int.Parse(Console.ReadLine());
        
        int resp= Sumar(n);
            int Sumar ( int n)
        {
           
            
            for (int i = 1; i <=n; i++)
            {
               factorial *= i;

            }
            Console.WriteLine($"El factorial de {n} es: {factorial}");
            return factorial;
        }
        
    }
}