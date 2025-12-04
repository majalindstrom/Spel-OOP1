using System;
namespace OOP1
{
    public class Game
    {
        //Objektkomposition
        //Hur: Vi skapar fält som innehåller typer av en annan klass, game has-a Player, vi skapar sedan instanser av Player innuti vår Game-klass på rad 22.
        //Varför: vi har komponerat Player för att vi ska ha möjlighet att ändra dess data under körningstiden (eg. dess namn) och för att låta Player ha metoder och egenskaper som är oberoende av Game-klassen, och för att Plyers livscykel ska vara oberoende av Game-klassen (eg. att player finns kvar vid varje runda).
        Player player1;
        Player player2;
        PlayAgain playAgain;

        public Game()
        {
            changeBackgroundColor();
            WelcomeMessage welcomeMessage = new WelcomeMessage();

            Console.Write("Player 1 write your name: ");
            string player1Name = Console.ReadLine();
            if(player1Name == "")
            {
                player1 = new Player(new Choosing());
            }
            else
            {
                player1 = new Player(player1Name, new Choosing());
            }

            Console.Write("Player 2 write your name: ");
            string player2Name = Console.ReadLine();
            if (player2Name == "")
            {
                player2 = new Player(new Guessing());
            }
            else
            {
                player2 = new Player(player2Name, new Guessing());
            }
            playAgain = new PlayAgain();
            Console.Clear();
        }

        public void StartGame()
        {
            do
            {
                Round round = new Round();

                CorrectPerson secretPerson = new CorrectPerson(player1);
                Console.Clear();

                Console.WriteLine("Let's play " + player1.Name + " and " + player2.Name);

                Console.WriteLine($"Now {player2.Name} have to figure out who the person is\n");
                while (round.IsRunning)
                {
                    string guess = player2.MakeMove();
                    round.CurrentGuess++;

                    if (secretPerson.CheckIfCorrect(guess))
                    {
                        Console.Clear();
                        changeBackgroundColor(true);
                        Console.WriteLine("You were correct! The person was " + secretPerson.SecretPerson);
                        player2.IncreaseScore();
                        break;
                    }
                    else
                    {
                        player1.MakeMove();
                    }

                    if (round.LastGuess)
                    {
                        Console.WriteLine();
                        changeBackgroundColor(false);
                        player2.WarnLastGuess();
                        guess = player2.MakeMove();
                        round.CurrentGuess++;
                        Console.Clear();

                        if (secretPerson.CheckIfCorrect(guess))
                        {
                            changeBackgroundColor(true);
                            Console.WriteLine("You were correct! The person was " + secretPerson.SecretPerson);
                            player2.IncreaseScore();
                        }
                        else
                        {
                            changeBackgroundColor(false);
                            Console.WriteLine("You were NOT correct! The person was " + secretPerson.SecretPerson);
                            player1.IncreaseScore();
                        }

                        player2.ResetBehavior();

                    }
                    Console.WriteLine();
                }
                player1.PrintScore();
                player2.PrintScore();

                changeBackgroundColor();
                swapRoles(); // Byter roller mellan player1 och player2
            } while (playAgain.StartNewGame());
        }
        void swapRoles()
        {
            string tempName = player2.Name;
            player2.SetName(player1.Name);
            player1.SetName(tempName);

            int tempScore = player2.Score;
            player2.SetScore(player1.Score);
            player1.SetScore(tempScore);
        }

        //Overloadning av instansmetoder
        //Hur: Vi har skapat två metoder som har samma namn (ChangeBackgroundColor()), men har olika in-parametrar (en har ingen, och en har en bool)
        //Varför: Vi har gjort detta för att dem utför liknande uppgifter (dvs. byta bakgrundsfärgen i konsolen), den parameterlösa metoden ger oss en default färg, medan den andra ändras baserat på vilken parameter den får
        void changeBackgroundColor()
        {
            //change color to the default color
            Console.BackgroundColor = ConsoleColor.DarkBlue;
        }
        void changeBackgroundColor(bool win)
        {
            //Change color depending on if we win or lose
            if (win)
            {
                Console.BackgroundColor = ConsoleColor.DarkGreen;
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.DarkRed;
            }

        }
    }
}
