using System;
namespace OOP1
{
    public class Guessing: IBehaviour
    {
        public virtual string MakeMove()
        {
            Console.Write("Ask a question: ");
            return Console.ReadLine();
        }
    }
}
