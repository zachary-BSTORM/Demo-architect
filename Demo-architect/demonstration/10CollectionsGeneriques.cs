using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _10CollectionsGeneriques
    {
        public void DemoList()
        {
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

        public void DemoDictionnary()
        {
            // Dictionnaires : Key Value

            Dictionary<string, int> myDict = new();

            // Ajout
            myDict.Add("First", 150);

            // Accès au dictionnaire
            Console.WriteLine(myDict["First"]);

            // Modification
            myDict["First"] = 400;
            myDict["First"] += 400;

            // Supprimer un élément
            myDict.Remove("First");


            // Si on essaie d'accéder à une clé qui n'existe pas un déclenche une :  KeyNotFoundException
            //Console.WriteLine(myDict["pas Présent"]);


            // Récupération de valeur ou valeur par défaut
            Console.WriteLine(myDict.GetValueOrDefault("Pas Présent", -1));

            // Vérifier la présence d'une valeur
            if (myDict.TryGetValue("Pas Présent", out int value))
            {
                Console.WriteLine(value);
            }

            // Parcourir les Dictionnaires

            Dictionary<string, int> notes = new();

            // Clé et valeur
            foreach (KeyValuePair<string, int> item in notes)
            {
                Console.WriteLine(item.Key);
                Console.WriteLine(item.Value);
            }

            // Clés
            foreach (string key in notes.Keys)
            {
                Console.WriteLine(key);
            }

            // Valeurs
            foreach (int v in notes.Values)
            {
                Console.WriteLine(v);
            }
        }

        public void DemoQueue() {

            // FIFO 
            Queue<string> Clients = new Queue<string>();

            // Ajouter 
            Clients.Enqueue("hello");

            // Récupérer un élément ( Retire l'élément de la Queue )
            string value = Clients.Dequeue();

            // Récupérer Sans le retirer de la Queue
            string valuePeek = Clients.Peek();
        }
        
        public void DemoStack() {

            // LIFO
            Stack<string> Pile = new Stack<string>();

            // Ajouter une valeur en haut de la pile
            Pile.Push("assiette");

            // Récupérer le dernier élément à avoir été ajouté  ( retire l'élément de la Stack )
            string last = Pile.Pop();


            // Récupère la valeur sans la retirer de la stack
            string lastPeek = Pile.Peek();
        }
    }
}
