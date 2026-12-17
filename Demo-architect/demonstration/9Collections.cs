using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _9Collections
    {
        public void DemoArrayList()
        {
            // collections qui utilisent des objet

            // ArrayList 
            ArrayList list = new();
            ArrayList list2 = new ArrayList();

            // ajout
            list.Add("hello");
            list.Add(12);
            list.Add(true);

            // supprimer un élément
            list.Remove("hello");

            // vider l'arraylist
            list.Clear();

            // récupérer le nombre d'éléments
            Console.WriteLine(list.Count);


            // Vérifie la présence d'une valeur
            bool inList = list.Contains("hello");

            // Ajouter plusieurs éléments
            list.AddRange(new object[] { 0, "test", false });

            // Retirer Plusieurs éléments
            //list.RemoveRange(départ , nombre d'éléments à supprimer);
            list.RemoveRange(0, 2);

            // accès avec index
            list[0] = "hello";

            // récupération 
            object o = list[0];
            string value = (string)list[0];

            // récupérer l'index d'un élément 
            int index = list.IndexOf("hello");
        }

        public void DemoHashtable()
        {
            // hashtable 

            Hashtable monDico = new Hashtable();

            // ajout avec clé et valeur
            monDico.Add(1, "test 1");

            monDico.Add("Id4356", 1234);

            // accès au valeurs par la clé
            Console.WriteLine(monDico["Id4356"]); // 1234


            // Remove
            monDico.Remove("Id4356");

            // Vider le dictionnaire
            monDico.Clear();

            // tester la présence d'une clé
            monDico.ContainsKey("Id4356");


            // tester la présence d'une valeur
            monDico.ContainsValue(1234);
        }

        public void DemoQueue()
        {
            // Queue : FIFO ( first in first out ) 

            Queue queue = new Queue();

            // -> [ , , , ] -> 

            // ajout 
            queue.Enqueue("value");


            // récupérer la prochaine valeur ( retire la valeur de la queue )
            string result = (string)queue.Dequeue();

            // Consulter sans retirer la dernière valeur
            string resultPeek = (string)queue.Peek();
        }

        public void DemoStack()
        {
            // Stack : LIFO ( last in first out )

            Stack maStack = new();

            // ajout d'un élément
            // [ , , , x ] <- 
            maStack.Push("Hello");
            maStack.Push(12);


            // récupérer le prochain élément
            // [ , , , x ] -> 
            int value = (int)maStack.Peek();

            // Récupérer la taille
            Console.WriteLine(maStack.Count);
        }
    }
}
