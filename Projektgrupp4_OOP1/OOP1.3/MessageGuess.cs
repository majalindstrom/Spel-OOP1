using System;
namespace OOP1
{
    //Arv av klasser
    //Hur: MessageGuess ärver av klassen Guessing, genom att deklarera det på rad 7
    //Varför: Detta för att kunna ärva metoden MakeMove() och det gör vi genom att kalla på den via nyckelordet "base". Detta gör att vi kan specialisera metoden utifrån subklassens (MessageGuess) krav och dessutom få kodåteranvändning eftersom vi också anropar metoden i superklassen (Guessing). Vi får även subtypspolimorfism eftersom vi kan skapa ett objekt av superklassen (Guessing) och sedan substituera den med subklassen (MessageGuess).
    public class MessageGuess: Guessing 
    {
        string message;

        public MessageGuess(string input)
        {
            message = input;
        }

        public override string MakeMove()
        {
            Console.WriteLine(message);
            return base.MakeMove();
        }
    }
}
