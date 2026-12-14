using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    // Corrigé : Exercice 6 - les tableaux
    internal class Exo6
    {
        // 6.1 Températures de la semaine
        public void Temperatures()
        {
            string[] jours = { "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi", "dimanche" };

            // taille fixe : un tableau ne peut pas grandir
            double[] temperatures = new double[7];

            for (int i = 0; i < jours.Length; i++)
            {
                Console.Write($"Température de {jours[i]} : ");
                double.TryParse(Console.ReadLine(), out temperatures[i]);
            }

            double somme = 0;
            int indexChaud = 0; // on retient l'INDEX, pas la valeur : il sert pour les deux tableaux
            int indexFroid = 0;

            for (int i = 0; i < temperatures.Length; i++)
            {
                somme += temperatures[i];

                if (temperatures[i] > temperatures[indexChaud]) indexChaud = i;
                if (temperatures[i] < temperatures[indexFroid]) indexFroid = i;
            }

            Console.WriteLine($"Moyenne : {somme / temperatures.Length:F1} °C");
            Console.WriteLine($"Plus chaud : {jours[indexChaud]} ({temperatures[indexChaud]} °C)");
            Console.WriteLine($"Plus froid : {jours[indexFroid]} ({temperatures[indexFroid]} °C)");
        }

        // 6.2 Inverser un tableau
        public void Inverser()
        {
            int[] nombres = { 4, 8, 15, 16, 23, 42 };
            int[] inverse = new int[nombres.Length];

            // le premier va à la fin : l'index i devient Length - 1 - i
            for (int i = 0; i < nombres.Length; i++)
            {
                inverse[nombres.Length - 1 - i] = nombres[i];
            }

            Console.WriteLine(string.Join(" ", nombres));  // 4 8 15 16 23 42
            Console.WriteLine(string.Join(" ", inverse));  // 42 23 16 15 8 4

            // -----------------------------------------------
            // Array.Reverse modifie le tableau LUI-MÊME ( il ne renvoie rien )
            // tableau = type référence : copier avec Clone pour garder l'original
            int[] copie = (int[])nombres.Clone();
            Array.Reverse(copie);
            Console.WriteLine(string.Join(" ", copie));
        }

        // 6.3 Recherche dans un tableau
        public void Recherche()
        {
            int[] valeurs = new int[20];

            for (int i = 0; i < valeurs.Length; i++)
            {
                valeurs[i] = Random.Shared.Next(1, 11);
            }

            Console.WriteLine(string.Join(" ", valeurs));

            Console.Write("Nombre à chercher : ");
            int.TryParse(Console.ReadLine(), out int cherche);

            int compteur = 0;
            string positions = "";

            for (int i = 0; i < valeurs.Length; i++)
            {
                if (valeurs[i] == cherche)
                {
                    compteur++;
                    positions += i + " ";
                }
            }

            if (compteur == 0)
            {
                Console.WriteLine($"{cherche} n'est pas présent.");
            }
            else
            {
                Console.WriteLine($"{cherche} est présent {compteur} fois, aux index : {positions}");
            }

            // -----------------------------------------------
            // valeur la plus fréquente : une fois trié, les valeurs égales sont côte à côte
            Array.Sort(valeurs);
            Console.WriteLine(string.Join(" ", valeurs));

            int plusFrequente = valeurs[0];
            int meilleurCompte = 1;
            int compteActuel = 1;

            for (int i = 1; i < valeurs.Length; i++)
            {
                if (valeurs[i] == valeurs[i - 1])
                {
                    compteActuel++;
                }
                else
                {
                    compteActuel = 1;
                }

                if (compteActuel > meilleurCompte)
                {
                    meilleurCompte = compteActuel;
                    plusFrequente = valeurs[i];
                }
            }

            Console.WriteLine($"Valeur la plus fréquente : {plusFrequente} ({meilleurCompte} fois)");
        }

        // 6.4 Analyse d'une phrase
        public void AnalysePhrase()
        {
            Console.Write("Entrez une phrase : ");
            string phrase = Console.ReadLine() ?? "";

            // une string se parcourt comme un tableau de char
            int voyelles = 0;
            foreach (char c in phrase.ToLower())
            {
                switch (c)
                {
                    case 'a':
                    case 'e':
                    case 'i':
                    case 'o':
                    case 'u':
                    case 'y':
                        voyelles++;
                        break;
                }
            }

            // RemoveEmptyEntries : ignore les espaces doublés
            string[] mots = phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine($"Voyelles : {voyelles}");
            Console.WriteLine($"Mots : {mots.Length}");

            // -----------------------------------------------
            // palindrome : on compare le début et la fin en avançant vers le milieu
            string nettoye = phrase.ToLower().Replace(" ", "");
            bool estPalindrome = true;

            for (int i = 0; i < nettoye.Length / 2; i++)
            {
                if (nettoye[i] != nettoye[nettoye.Length - 1 - i])
                {
                    estPalindrome = false;
                    break; // inutile de continuer
                }
            }

            Console.WriteLine(estPalindrome ? "C'est un palindrome" : "Ce n'est pas un palindrome");
        }

        // 6.5 Tableau à 2 dimensions
        public void Table2D()
        {
            int[,] table = new int[10, 10];

            // GetLength(0) : nombre de lignes / GetLength(1) : nombre de colonnes
            for (int i = 0; i < table.GetLength(0); i++)
            {
                for (int j = 0; j < table.GetLength(1); j++)
                {
                    table[i, j] = (i + 1) * (j + 1);
                }
            }

            int diagonale = 0;

            for (int i = 0; i < table.GetLength(0); i++)
            {
                for (int j = 0; j < table.GetLength(1); j++)
                {
                    // {valeur,4} : aligne à droite sur 4 caractères
                    Console.Write($"{table[i, j],4}");
                }
                Console.WriteLine();

                diagonale += table[i, i];
            }

            Console.WriteLine($"Somme de la diagonale : {diagonale}"); // 385
        }
    }
}
