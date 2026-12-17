using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _8Tableaux
    {
        public void Demo()
        {
            // tableaux : démarre à (0) se termine à  (taille - 1)
            // le tableaux est à taille fixe
            int[] notes = new int[5];

            string[] noms = { "bob", "John" };

            int[] prices = new int[] { 1, 2, 3, };


            // accéder à une valeur
            Console.WriteLine(notes[0]);

            // affecter une valeur
            notes[0] = 1;

            // accéder à la taille du tableau
            Console.WriteLine(notes.Length);


            Console.WriteLine();

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Entrez une {i + 1} valeur");

                int valueNote = -1;

                while (!int.TryParse(Console.ReadLine(), out valueNote)) ;

                notes[i] = valueNote;
            }


            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"La {i + 1} note : {notes[i]}");
            }

            Console.WriteLine();

            // copier une partie du tableau
            int[] copieNote = notes[1..3];

            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine($"La {i + 1} note : {copieNote[i]}");
            }

            Console.WriteLine();

            // Parcourir tout le tableau
            foreach (int item in notes)
            {
                Console.WriteLine(item);
            }
        }

        public void DemoMatrice()
        {
            // déclarations d'un tableau à plusieurs dimensions 
            string[,] plateau = new string[15, 15];

            // affecter une valeur 
            plateau[0, 0] = "1";

            // récupérer une valeur
            Console.WriteLine(plateau[0, 0]);

            // parcourir le tableau pour affecter des valeurs par défaut
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 15; j++)
                {
                    plateau[i, j] = "0";
                }
            }

            // affichage du plateau
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 15; j++)
                {
                    Console.Write(plateau[i, j]);
                }
                Console.WriteLine();
            }

            // mettre en pause la console
            Console.ReadLine();

            // vider la console
            Console.Clear();
        }
    }
}
