using System;
namespace OOP1
{
    public class Round
    {
        int maxGuesses;
        public int CurrentGuess { get; set; }

        //Computed properties
        //Hur: Vi har skapat egenskaper (IsRunning och LastGuess) som utför en beräkning. Dem har inte ett backing field utan returnerar direkt ett värde, istället för att ställa in ett lagrat värde, vilket gör dem dynamiska.
        //Varför: Vi har gjort detta för vi vill räkna ut ett värde genom att använda andra mer fundamentala värden (CurrentGuess och maxGuess) som baseras på interna tillstånd i klassen. Detta gör även att vår kod blir mer läsbar eftersom vi inte behöver skapa nya metoder för att beräkna dessa värden. Dessa beräkningar kan då också av utomstående kod behandlas som en egenskap, vilket minskar avnändandet av metoder i klassen och ger bättre inkapsling eftesom värdet sätts direkt och inte genom flera led (eg. metoder) för att sätta värdet.
        public bool IsRunning => CurrentGuess < maxGuesses;

        public bool LastGuess => CurrentGuess == maxGuesses - 1;

        public Round()
        {
            CurrentGuess = 0;
            maxGuesses = 10;
        }
    }
}
