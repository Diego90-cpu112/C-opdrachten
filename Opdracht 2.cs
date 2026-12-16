using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EersteConsoleApp.Opdrachten
{
    internal class Opdracht_2
    {
        public void Start()
        {

            Console.WriteLine("je zit vast met een moordernaar in je huis, je bent nu in de woonkamer. Je kan naar de keuken, badkamer of slaapkamer, de moordenaar hoort alles. Welke kamer wil je naartoe?");
            string antwoord = Console.ReadLine();
            if (antwoord == "keuken")
            {

                Console.WriteLine("Je verstopt je in de keuken achter de koelkast, maar na een tijdje hoor je de moordenaar naar de keuken komen en je hebt hella honger, als je niet eet ga je dood. Ga je eten: ja of nee?");
                string antwoord2 = Console.ReadLine();
                if (antwoord2 == "ja")
                {
                    Console.WriteLine("je pakt eten, maar de moordenaar is recht achter je en maakt je dood.");
                    Console.WriteLine("Game over");
                }
                else if (antwoord2 == "nee")
                {
                    Console.WriteLine("je blijft hongerig zitten en sterft van de honger.");
                    Console.WriteLine("Game over");
                }
            }

            else if (antwoord == "slaapkamer")
            {
                Console.WriteLine("Je rent naar de slaapkamer en je ziet twee dingen: een kast waar een sleutel ik kan zitten zodat je weg kan of een bed waar je kan verstoppen. de moordenaar heeft je gehoord dus maak snel een keuze Checken of verstoppen.");
                string antwoord3 = Console.ReadLine();
                if (antwoord3 == "checken")
                {
                    Console.WriteLine("je opent de kast en je ziet de sleutel voor de deur, nu moet je alleen nog naar de woonkamer en de voordeur openen, maar er is een kans dat de moordenaar daar zit te wachten. je kan ook naar de schuur");
                    string antwoord4 = Console.ReadLine();
                    if(antwoord4 == "voordeur")
                    {
                        Console.WriteLine("je opent de voordeur en je rent naar buiten. je hebt gewonnen.");
                    }
                    else if(antwoord4 == "schuur")
                    {
                        Console.WriteLine("je rent naar de schuur en je ziet de moordenaar en hij vermoord je. je hebt verloren");
                    }
                }

                else if(antwoord3 == "verstoppen")
                {
                    Console.WriteLine("je verstopt je onder het bed, maar de moordenaar komt binnen en hij ziet je en vermoord je. je hebt verloren");
                }

            }


            else if(antwoord == "badkamer")
            {
                Console.WriteLine("je rent naar de badkamer en je ziet een raam waar je uit kan springen, maar er is een kans dat de moordenaar daar staat te wachten. ga je springen of niet?");
                string antwoord5 = Console.ReadLine();

                if (antwoord5 == "springen")
                {
                    Console.WriteLine("je springt uit het raam en je breekt je been, maar je bent wel ontsnapt. Je hebt gewonnen");
                }
                else if (antwoord5 == "niet springen")
                {
                    Console.WriteLine("je blijft in de badkamer en de moordenaar komt binnen en maakt je dood. Game over");
                }
            }

            else if (antwoord == "terugvechten")
            {
                Console.WriteLine("je vecht met de moordenaar en je maakt hem dood, je hebt gewonnen");
            }

        }
    }
}

