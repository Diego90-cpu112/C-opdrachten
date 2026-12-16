using System;

namespace EersteConsoleApp.Opdrachten
{
    internal class Opdracht_3
    {
        public void Start()
        {
            Console.WriteLine("Wat voor weer is het?");
            string weer = Console.ReadLine();

            if (weer == "zonnig")
            {
                Console.WriteLine("Hoeveel graden is het?");
                string graden = Console.ReadLine();

                if (graden == "19" || graden == "20" || graden == "21" || graden == "22")
                {
                    Console.WriteLine("Het is lekker weer! Het strand is waarschijnlijk erg druk vandaag");
                }
                else if (graden == "18" || graden == "17" || graden == "16" || graden == "15")
                {
                    Console.WriteLine("ook al is het niet zo warm. Het zou alsnog leuk kunnen zijn op het strand.");
                }

                else
                {
                    Console.WriteLine("dit is geen nummer ");
                }

            }

            if (weer == "regenachtig")
            {
                Console.WriteLine("Het is niet zo lekker weer vandaag. Maar dat maakt niet uit. Hoeveel graden is het?");
                string graden = Console.ReadLine();

                if (graden == "14" || graden == "13" || graden == "12" || graden == "11")
                {
                    Console.WriteLine("je kan beter een jas aan doen, het is best koud.");
                }

                else if (graden == "15" || graden == "16" || graden == "17" || graden == "18")
                {
                    Console.WriteLine("Het is lekker weer vandaag. ook al regent het kan je alsnog lekker van de zon genieten.");
                }
                else
                {
                    Console.WriteLine("dit is geen nummer ");
                }


            }

            if (weer == "bewolkt")
            {
                Console.WriteLine("Het is best bewolkt. de zon is niet te zien. Hoeveel graden is het?");
                string graden = Console.ReadLine();

                if (graden == "14" || graden == "13" || graden == "12" || graden == "11")
                {
                    Console.WriteLine("het is een groote kans dat het best koud kan zijn. hou een jas of vest bij je");
                }
                else if (graden == "15" || graden == "16" || graden == "17" || graden == "18")
                {
                    Console.WriteLine("je kan lekker zonder jas aan en lekker wandelen.");
                }
                else
                {
                    Console.WriteLine("dit is geen nummer ");
                }
            }
        }
    }
}