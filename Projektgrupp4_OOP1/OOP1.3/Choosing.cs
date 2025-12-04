using System;
namespace OOP1
{
    public class Choosing: IBehaviour 
    {
        string answerWord
        {
            set
            {
                if (value.ToLower() == "ja" || value.ToLower() == "nej" || value.ToLower() == "yes" || value.ToLower() == "no")
                {

                }
                else
                {
                    Console.WriteLine("Please answer 'yes', 'no', 'ja' or 'nej'");
                    MakeMove();
                }
            }
        }
        public string MakeMove()
        {
            Console.Write("Answer the question: ");
            this.answerWord = Console.ReadLine();

            return "";
        }
    }
}
