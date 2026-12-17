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
        public void DemoDictionnary() { }
        public void DemoQueue() { }
        public void DemoStack() { }
    }
}
