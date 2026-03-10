using System ;
   class Program
{
    static void Main()
    { 
        int text = Repetir ("MATEMATICA",4);

        
        int Repetir(string texto,int veces)
        {
            for (int i = 0; i < veces; i++)
            {
               Console.WriteLine(texto);
            }
                return 0;

        }
    }
    
}