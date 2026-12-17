using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _10CollectionsGeneriques
    {
        public void DemoList() {
            // List < Type > nom = new()
            // taille variable

            List<string> messages = new();


            // Ajouter un élément ( à la fin )
            messages.Add("hello");

            // Ajouter plusieurs éléments
            messages.AddRange(new[] { "john", "jane" });

            // Accès par index 
            Console.WriteLine(messages[0]);

            // modification par index
            messages[0] = "new value";

            // insertion à une position spécifique ( déplace les autres éléments ) 
            messages.Insert(0, "Start");

            // Suppression
            messages.Remove("new value");

            // Suppression à une position
            messages.RemoveAt(0);

            // vérifier la présence d'une valeur
            bool inMessages = messages.Contains("Start");

            // Récupérer l'index d'un élément ( -1 si la valeur n'est pas trouvé )
            int index = messages.IndexOf("Start");


            // tri
            messages.Sort();

            // Inverser la liste
            messages.Reverse();

        }
        
        public void ExempleList()
        {
            List<int> moyenne = new List<int>();
            bool again = true;
            int newScore = 0;

            while (again)
            {

                Console.WriteLine("Entrez un score ");
                while (!int.TryParse(Console.ReadLine(), out newScore)) ;

                moyenne.Add(newScore);


                Console.WriteLine("Voulez vous ajouter une autre note ? y - n");
                string response = Console.ReadLine();

                again = response == "n" ? false : true;
            }

            double moyenneTotale = 0;
            foreach (int item in moyenne)
            {
                moyenneTotale += item;
            }

            Console.WriteLine($"La note moyenne est = {moyenneTotale / moyenne.Count}");
        }
        
        public void DemoDictionnary() { }
        public void DemoQueue() { }
        public void DemoStack() { }
    }
}
