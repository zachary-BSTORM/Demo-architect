using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    internal class Exo5
    {
        public void ExoMemoryGame()
        {
            bool lose = false;
            List<string> words = new();
            string newWord = "";

            while (!lose)
            {

                while (newWord.Length < 1 || newWord.Trim() == "")
                {
                    Console.Write($"Entrez un nouveau mot : ");
                    newWord = Console.ReadLine();
                }
                words.Add(newWord);
                newWord = "";

                foreach (string word in words)
                {
                    Console.WriteLine("Entrez les mots dans l'ordre et un par un !");

                    string input = Console.ReadLine();

                    if (input != word)
                    {
                        lose = true;
                        continue;
                    }

                }
            }
        }

        public void ExoListeCourse()
        {
            /*
             # Exercice List<T> – Liste de courses

                - L'utilisateur gère sa liste de courses à l'aide d'un menu : 
                - 1 Ajouter, 2 Supprimer, 3 Afficher, 4 Quitter
                - Console.Clear() : pour vider la console 

                Boucle principale du menu ( condition d'arrêt : choix 4 )
                Boucle pour vérifier que l'article fait au moins 1 caractère
             */

            bool stopApp = false;
            bool inputCorrect = false;
            string choice = "";
            List<string> courses = new List<string>();


            while (!stopApp)
            {
                Console.Clear();
                // menu utilisateur
                Console.WriteLine("1 - Ajouter");
                Console.WriteLine("2 - Supprimer");
                Console.WriteLine("3 - Afficher");
                Console.WriteLine("4 - Quitter");
                Console.WriteLine();

                // récupération du choix utilisateur
                while (!inputCorrect)
                {
                    choice = Console.ReadLine();

                    if (int.TryParse(choice, out int choiceInt) && choiceInt > 0 && choiceInt < 5)
                    {
                        inputCorrect = true;
                    }
                }
                inputCorrect = false;

                // action lié au choix utilisateur
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Ajout d'un élément ");
                        string newItem = Console.ReadLine();
                        courses.Add(newItem);
                        break;

                    case "2":
                        Console.WriteLine("Supprimer un élément");
                        Console.WriteLine("Entrez le nom de l'élément à supprimer ");

                        string valueToDelete = Console.ReadLine();

                        if (courses.Contains(valueToDelete))
                        {
                            courses.Remove(valueToDelete);
                        }
                        else
                        {
                            Console.WriteLine("Aucun élément de correspond");
                            Console.ReadLine();
                        }

                        break;


                    case "3":
                        foreach (string item in courses)
                        {
                            Console.WriteLine(item);
                        }
                        Console.ReadLine();
                        break;

                    case "4":
                        stopApp = true;

                        Console.WriteLine("Merci au revoir");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}
