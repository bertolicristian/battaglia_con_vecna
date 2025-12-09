namespace battaglia_con_vecna
{
    internal class Program
    {   
        static int lancioDado()
        {
            Random rnd = new Random();
            int lancio = rnd.Next(1,4);
            return lancio;

        }

        static void vita (ref int vita, int danno)
        {
            vita = vita - danno;

            if (vita<=0) 
            {
                Console.WriteLine("sei morto.");
            
            }

            else
            {
                Console.WriteLine("hai subito " + danno + " danni. vita rimanente: " + vita);
            }

            return;

        }

        static void stamina (ref int stamina)
        {
            Console.WriteLine("stamina rimanente " + stamina);

        }

        static void cibo(int casella, ref int[] quantita)
        {
            
            for (int i = 0; i < quantita.Length; i++)
            {
                if (casella == 1 || casella == 4 || casella == 8 || casella == 11 || casella== 19)
                {
                    quantita[i]++;
                }
            }

            Console.WriteLine("cibo nell' inventario: " + quantita);
        }
        static void Main(string[] args)
        {
            
        }
    }
}
