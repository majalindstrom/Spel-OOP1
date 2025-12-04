using System;
namespace OOP1
{
    public class CorrectPerson
    {
        string person;

        public string SecretPerson
        {
            get => person;
            set
            {
                if (value.Length < 3 || checkIfDigit(value))
                {
                    Console.WriteLine("This is not a person, try again");
                    SecretPerson = Console.ReadLine();
                }
                else
                {
                    person = value;
                }
            }
        }

        public CorrectPerson(Player player)
        {
            Console.WriteLine("Hide the computer!");
            Console.Write($"{player.Name} choose who you want to be: ");
            SecretPerson = Console.ReadLine();
        }

        bool checkIfDigit(string input)
        {
            foreach (char i in input)
            {
                if (char.IsDigit(i))
                {
                    return true;
                }
            }
            return false;
        }

        public bool CheckIfCorrect(string guess)
        {
            bool correctAnswer = true;
            //Kolla om ena delen av ordet är rätt? (förnamn/efternamn)

            guess = guess.Replace("?", "");

            string[] splitGuess = guess.Split(' ');
            string[] splitInputWord = person.Split(' ');

            foreach (string guesses in splitGuess)
            {
                if (guesses.ToLower() == splitInputWord[0].ToLower() || guess.ToLower() == person.ToLower())
                {
                    correctAnswer = true;
                }
                else
                {
                    correctAnswer = false;
                }
            }
            return correctAnswer;
        }
    }
}
