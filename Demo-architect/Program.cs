// namespace : nom du projet 


using System.Collections;
using System.Globalization;

namespace Demo_architect
{
    // Classe : Commence par une majuscule 
    // une classe par fichier 
    internal class Program
    {
        // Program.cs : point d'entré de l'application
        static void Main(string[] args)
        {
            // FIFO 
            Queue<string> Clients = new Queue<string>();

            // Ajouter 
            Clients.Enqueue("hello");

            // Récupérer un élément ( Retire l'élément de la Queue )
            string value = Clients.Dequeue();

            // Récupérer Sans le retirer de la Queue
            string valuePeek = Clients.Peek();

           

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