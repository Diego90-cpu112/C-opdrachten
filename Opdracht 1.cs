using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EersteConsoleApp.Opdrachten
{
    internal class Opdracht_1
    {
        public void Start()
        {
            Console.WriteLine("Typ je naam:");
            string naam = Console.ReadLine();
        
            Console.WriteLine("Typ je leeftijd");
            string leeftijd = Console.ReadLine();
        
            Console.WriteLine("Hallo " + naam + " je bent " + leeftijd  + " jaar oud");
        }


        
      
    }
}
