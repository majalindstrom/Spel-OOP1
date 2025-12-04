using System;
namespace OOP1
{
    public class PlayAgain
    {
        public bool StartNewGame()
        {
            Console.WriteLine("\nDo you want to play again? ('yes' or 'no')");
            string answer = Console.ReadLine().ToLower();
            Console.Clear();
            switch (answer)
            {
                case "yes":
                    return true;
                case "no":
                    Console.WriteLine("Thank you for playing!");
                    Console.ReadLine();
                    Console.Clear();
                    return false;
                default:
                    Console.WriteLine("You have to write yes or no!");
                    return StartNewGame();
            }
        }
    }
}
