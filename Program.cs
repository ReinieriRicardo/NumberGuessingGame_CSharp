namespace NumberGuessingGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int userInput;
            Random random = new Random();
            int randomNumber = random.Next(1, 11);
            bool playAgain = true;

            Console.WriteLine("Bienvenido al juego de adivinar un número");
            Console.WriteLine("se generará un número del 1 al 10");
            Console.WriteLine("Si adivinas el número ganas!");

            while (playAgain)
            {
                Console.WriteLine("por favor introduce tu número:");
                userInput = Convert.ToInt32(Console.ReadLine());

                

                if(userInput == randomNumber)
                {
                    Console.WriteLine("Felicidades, has adivinado el número!");
                    playAgain = false;
                }
                else if(userInput < randomNumber)
                {
                    Console.WriteLine("El número es mayor al que has introducido");
                }
                else
                {
                    Console.WriteLine("El número es menor al que has introducido");
                }
            }
            Console.WriteLine("Gracias por jugar!");
        }
    }
}
