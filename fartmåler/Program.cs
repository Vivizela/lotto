namespace fartmåler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 8; i++)
            {
                Random random = new Random();
                int randomNumber = random.Next(1, 36);
                if (i < 7)
                {
                    Console.Write(randomNumber + " ");
                }
                
                if (i == 7)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(randomNumber);
                }
                Thread.Sleep(2000);
            }

        }
        
    }
}
