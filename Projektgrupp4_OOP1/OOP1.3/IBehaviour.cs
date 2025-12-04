using System;
namespace OOP1
{
    //Interface
    //Hur: Vi har skapat ett gränssnitt som innehåller en metod som måste implementeras av alla klasser som implementerar gränssnittet(Guessing, Choosing)
    //Varför: Vi har skapat gränssnittet för att säkerställa att alla klasser som implementerar gränssnittet också ger en implementation av MakeMove(). Detta ger oss också subtypspolymorfism eftersom det innebär att vi kan deklarera en variabel av gränssnittstypen (IBehaviour) och sedan tilldela den en instans av alla klasser som implmenterar gränssnittet(Guessing och Choosing).
    public interface IBehaviour
    {
        string MakeMove();
    }
}
