using System;
namespace OOP1
{
    public class Player
    {
        //Beroendeinjektion
        //Hur: Vi har skapat ett fält av typen IBehaviour inom klassen Player, som sätts genom konstruktor-injektion (på rad 20 och 29) för att garantera att objektet tilldelas ett behaviour, samt en metod-injektion (på rad 36) som kan ändra beroendet på objektet. Vi har skiljt på konstruktion och användning. I vår Player-klass ahr vi deklarerat vilket typ av objekt vi behöver och de klasser som skapr en Player bestämmer vilket objekt som tilldelas
        //Varför: För att låta Player-klassen ta emot IBehaviour som ett beroende istället för att direkt skapa en instans av det i konstruktorn. Detta för att Player inte ska vara beroende av vilken instans behavior är av IBehaviour (alltså genom att inte skapa ett nytt objekt, utan snarare tilldela det externt från klassen--> det är inte Players ansvar att skapa ett värde av Guesser, Chooser eller MessageGuess till IBehaviuor), och för att kunna förändras vid körtid
        public IBehaviour behaviour { get; private set; }

        //Inkapsling
        //Hur: Vi har gett Name åtkomstmodifieraren public, men att den är private set
        //Varför: Detta för att vi vill inte att värdet ska kunna ändras utifrån, utan endast inom denna klass och därmed kan vi inom klassen sätta de villkor som vi vill ska gälla för att man ska kunna sätta värdet på den. Vi har gjort get public för att vi ska kunna hämta värdet på Name utifrån och därmed endast exponerat den egenskap som behövs
        public string Name { get; private set; }
        public int Score { get; private set; }

        //Överlagring av konstruktorer
        //Hur: Vi har skapat två konstruktorer, varav en tar emot två parametrar (string och IBehaviour) och den andra endast en parameter(IBehaviour)
        //Varför: Vi gjorde detta för att se till att man inte kan skapa en Player utan att ge den ett IBehaviour, men att Player fortfarande tillåter oss att skapa en Player utan att man angivit ett namn och då ger den ett default namn istället, som sätts av vår överlagrade konstruktor
        public Player(string name, IBehaviour behaviour)
        {
            Name = name;
            this.behaviour = behaviour;
        }

        //Konstruktor-kedjning
        //Hur: Denna konstruktor anropar på vår andra konstruktor via "this"-nyckelordet(eftersom konstruktorn är i samma klass) och skickar parametrar som matchar signaturen hos konstruktorn som ska köras (string och IBehaviour). När vi inte får in en string som input, skickas det en default string (som är tänkt att vara ett default namn)
        //Varför: Vi har kedjat dessa konstruktorer för att kunna återanvända kod mellan våra konstruktorer, istället för att ha samma implementation i båda. Samt för att se till att Name alltid garanteras att få ett värde tilldelat till sig. Vi har eliminerat duplicering av kod och säkerställt att nödvändig initiering alltid sker
        public Player(IBehaviour behaviour) : this("PlayerNoName", behaviour){ }

        public string MakeMove()
        {
            return behaviour.MakeMove();
        }

        public void WarnLastGuess()
        {
            //Subtypspolymorfism
            //Hur: Vi har använt ett specifikt objekt ev en klass (MesssageGuess) som implementerar gränssnittet (IBehaviour) där ett objekt av gränssnittet förväntas (Upcasting)
            //Varför: för att vi vill kunna använda undertyperna (Guessing, Choosing och MessageGuess) där en klass som implementerar gränssnittet IBehaviour förväntas genom hela spelat. Detta utan att objektets specifika typ skulle påverka objektets användning. Run-time typen avgör sedan vilken implementation som faktiskt körs utifrån om metoden existerar i vårt gränssnitt (som är vår compile-time typ). Detta gör att vi får en mer återanvändbar kod.
            behaviour = new MessageGuess("WARNING! Last question now you have to guess");
        }

        public void IncreaseScore()
        {
            Score++;
        }

        public void PrintScore()
        {
            Console.WriteLine(Name + " has won " + Score + " times");
        }

        public void SetName(string name)
        {
            this.Name = name;
        }
        public void SetScore(int score)
        {
            this.Score = score;
        }
        public void ResetBehavior()
        {
            behaviour = new Guessing();
        }
    }
}
