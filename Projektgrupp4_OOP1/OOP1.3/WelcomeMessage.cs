using System;
namespace OOP1
{
    public class WelcomeMessage
    {
        public WelcomeMessage()
        {
            Console.WriteLine("Hello and welcome to the game 'Who am I?'");
            Console.WriteLine("If you want the rules, press 'i' otherwise press any button");

            if (Console.ReadLine() == "i")
            {
                new Rules();
            }
        }
    }
}
