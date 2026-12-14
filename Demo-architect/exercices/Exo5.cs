using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    // Corrigé : Exercice 5 - les boucles
    internal class Exo5
    {
        // 5.1 Table de multiplication
        public void TableMultiplication()
        {
            int nombre;
            bool estValide;

            // do...while : on demande AU MOINS une fois, puis on recommence tant que c'est invalide
            do
            {
                Console.Write("Entrez un nombre : ");
                estValide = int.TryParse(Console.ReadLine(), out nombre);

                if (!estValide)
                {
                    Console.WriteLine("Ce n'est pas un entier valide !");
                }
            } while (!estValide);

            // for : on connaît le nombre de tours à l'avance
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{nombre} x {i} = {nombre * i}");
            }
        }

        // 5.2 FizzBuzz
        public void FizzBuzz()
        {
            for (int i = 1; i <= 100; i++)
            {
                // le cas le plus précis ( 3 ET 5 ) doit être testé EN PREMIER
                if (i % 3 == 0 && i % 5 == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (i % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (i % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }

            // -----------------------------------------------
            // version avec un switch expression sur un tuple
            for (int i = 1; i <= 15; i++)
            {
                string resultat = (i % 3, i % 5) switch
                {
                    (0, 0) => "FizzBuzz",
                    (0, _) => "Fizz",
                    (_, 0) => "Buzz",
                    _ => i.ToString()
                };
                Console.WriteLine(resultat);
            }
        }

        // 5.3 Statistiques de notes
        public void StatistiquesNotes()
        {
            int nombreDeNotes = 0;
            double somme = 0;
            double min = double.MaxValue; // valeur de départ : n'importe quelle note sera plus petite
            double max = double.MinValue; // valeur de départ : n'importe quelle note sera plus grande

            // while (true) : boucle infinie, on sort avec break
            while (true)
            {
                Console.Write("Entrez une note ( ou fin ) : ");
                string saisie = Console.ReadLine() ?? "";

                if (saisie.ToLower() == "fin")
                {
                    break; // sort de la boucle
                }

                if (!double.TryParse(saisie, out double note) || note < 0 || note > 20)
                {
                    Console.WriteLine("Note invalide, ignorée.");
                    continue; // passe directement au tour suivant
                }

                nombreDeNotes++;
                somme += note;

                if (note < min) min = note;
                if (note > max) max = note;
            }

            if (nombreDeNotes == 0)
            {
                Console.WriteLine("Aucune note");
                return;
            }

            double moyenne = somme / nombreDeNotes;

            Console.WriteLine($"Nombre de notes : {nombreDeNotes}");
            Console.WriteLine($"Somme : {somme}");
            Console.WriteLine($"Moyenne : {moyenne:F2}");
            Console.WriteLine($"Min : {min} - Max : {max}");
        }

        // 5.4 Le nombre mystère, version 2
        public void NombreMystere()
        {
            string rejouer;

            do
            {
                int mystere = Random.Shared.Next(1, 101); // de 1 à 100 ( 101 non compris )
                const int ESSAIS_MAX = 7;
                bool trouve = false;
                int essai = 0;

                Console.WriteLine("Trouvez le nombre entre 1 et 100 !");

                // la boucle s'arrête si on a trouvé OU si on n'a plus d'essais
                while (!trouve && essai < ESSAIS_MAX)
                {
                    Console.Write($"Essai {essai + 1}/{ESSAIS_MAX} : ");

                    if (!int.TryParse(Console.ReadLine(), out int proposition))
                    {
                        Console.WriteLine("Entrez un nombre !");
                        continue; // un essai invalide n'est pas compté
                    }

                    essai++;

                    switch (proposition)
                    {
                        case int n when n < 1 || n > 100:
                            Console.WriteLine("Entre 1 et 100 !");
                            break;

                        case int n when n < mystere:
                            Console.WriteLine("C'est plus !");
                            break;

                        case int n when n > mystere:
                            Console.WriteLine("C'est moins !");
                            break;

                        default:
                            trouve = true;
                            break;
                    }
                }

                if (trouve)
                {
                    Console.WriteLine($"Bravo ! Trouvé en {essai} essai(s).");
                }
                else
                {
                    Console.WriteLine($"Perdu ! Le nombre était {mystere}.");
                }

                Console.Write("Rejouer ? (o/n) : ");
                rejouer = (Console.ReadLine() ?? "").ToLower();

            } while (rejouer == "o");
        }

        // 5.5 Pyramide d'étoiles
        public void Pyramide()
        {
            Console.Write("Hauteur : ");
            int.TryParse(Console.ReadLine(), out int hauteur);

            // boucles imbriquées : la boucle extérieure = les lignes, la boucle intérieure = les colonnes
            for (int ligne = 1; ligne <= hauteur; ligne++)
            {
                for (int etoile = 1; etoile <= ligne; etoile++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            // -----------------------------------------------
            // bonus : pyramide centrée
            // ligne n : (hauteur - n) espaces puis (2n - 1) étoiles
            for (int ligne = 1; ligne <= hauteur; ligne++)
            {
                Console.Write(new string(' ', hauteur - ligne));
                Console.WriteLine(new string('*', 2 * ligne - 1));
            }
        }
    }
}
