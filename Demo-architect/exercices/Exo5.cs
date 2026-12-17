using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    internal class Exo5
    {
        public void Exo()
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
    }
}
