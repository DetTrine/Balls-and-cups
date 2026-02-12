namespace Balls_and_cups
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Random random = new Random();
            int compChoice = random.Next(1, 3);

            Console.WriteLine("FIND THE BALL FIDO, 1, 2 or 3?");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("#1");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("#2");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("#3");

            Console.ResetColor();

            string choice = Console.ReadLine();


            int value = 4; 
            switch (choice)
            {
                case "1":
                    value = 1;
                    break;

                case "2":
                    value = 2;
                    break;

                case "3":
                    value = 3;
                    break;

                default:
                    Console.WriteLine("Ugyldigt svar");
                    break;

            }


            if (compChoice == value)
            {
                Console.WriteLine("Fucks sake, you win");
            }
            else
            {
                Console.WriteLine("Nope, you loose");
            }   }
    }
}
