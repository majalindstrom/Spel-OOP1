using System;

namespace OOP1
{
    class MainClass
    {
        public static void Main(string[] args)
        {
            //Elin Häggman och Maja Lindström 
            int games = 1;
            while (games < 15)
            {
                Game game = new Game();
                game.StartGame();
                games++;
            }
        }
    }
}