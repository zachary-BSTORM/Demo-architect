using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    // Corrigé : Exercice 7 - les listes génériques
    internal class Exo7
    {
        // 7.1 Liste de courses
        public void ListeDeCourses()
        {
            // List<T> : comme un tableau, mais sa taille change toute seule
            List<string> courses = new List<string>();
            string choix;

            do
            {
                Console.WriteLine();
                Console.WriteLine("1. Ajouter  2. Supprimer  3. Afficher  4. Vider  0. Quitter");
                Console.Write("Choix : ");
                choix = Console.ReadLine() ?? "";

                switch (choix)
                {
                    case "1":
                        Console.Write("Article : ");
                        string article = (Console.ReadLine() ?? "").Trim();

                        if (article == "")
                        {
                            Console.WriteLine("Article vide !");
                        }
                        // bonus : on compare en minuscules pour ignorer les majuscules
                        else if (courses.Contains(article.ToLower()))
                        {
                            Console.WriteLine("Déjà dans la liste !");
                        }
                        else
                        {
                            courses.Add(article.ToLower());
                        }
                        break;

                    case "2":
                        Console.Write("Article à supprimer : ");
                        string aSupprimer = (Console.ReadLine() ?? "").Trim().ToLower();

                        // Remove renvoie true si l'élément a été trouvé et supprimé
                        if (!courses.Remove(aSupprimer))
                        {
                            Console.WriteLine("Cet article n'existe pas.");
                        }
                        break;

                    case "3":
                        for (int i = 0; i < courses.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {courses[i]}");
                        }
                        Console.WriteLine($"{courses.Count} article(s)");
                        break;

                    case "4":
                        courses.Clear();
                        Console.WriteLine("Liste vidée.");
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Choix inconnu.");
                        break;
                }
            } while (choix != "0");
        }

        // 7.2 Liste de nombres
        public void ListeDeNombres()
        {
            List<int> nombres = new List<int>();

            while (true)
            {
                Console.Write("Nombre ( 0 pour arrêter ) : ");
                if (!int.TryParse(Console.ReadLine(), out int n)) continue;
                if (n == 0) break;
                nombres.Add(n);
            }

            Console.WriteLine($"Liste : {string.Join(", ", nombres)}");

            // les pairs
            Console.Write("Pairs : ");
            foreach (int n in nombres)
            {
                if (n % 2 == 0) Console.Write(n + " ");
            }
            Console.WriteLine();

            // somme, min, max sans LINQ
            if (nombres.Count > 0)
            {
                int somme = 0;
                int min = nombres[0]; // on part du premier élément
                int max = nombres[0];

                foreach (int n in nombres)
                {
                    somme += n;
                    if (n < min) min = n;
                    if (n > max) max = n;
                }

                Console.WriteLine($"Somme : {somme} - Min : {min} - Max : {max}");
            }

            // -----------------------------------------------
            // supprimer les négatifs
            // ⚠ foreach + Remove = InvalidOperationException ( la collection change pendant le parcours )
            // solution 1 : boucle for À L'ENVERS ( supprimer ne décale pas les index qu'il reste à lire )
            for (int i = nombres.Count - 1; i >= 0; i--)
            {
                if (nombres[i] < 0)
                {
                    nombres.RemoveAt(i);
                }
            }

            // solution 2 : RemoveAll avec une condition ( lambda )
            // nombres.RemoveAll(n => n < 0);

            nombres.Sort();
            Console.WriteLine($"Sans négatifs, triée : {string.Join(", ", nombres)}");
        }

        // 7.3 Classement
        public void Classement()
        {
            // initialisation directe avec des valeurs
            List<string> prenoms = new List<string> { "Alice", "Bruno", "Chloé", "David" };

            // Insert(index, valeur) : 2e position = index 1
            prenoms.Insert(1, "Aline");

            Console.WriteLine($"Position de Chloé : {prenoms.IndexOf("Chloé")}"); // 3 ( -1 si absent )

            // dernier élément : index Count - 1
            prenoms.RemoveAt(prenoms.Count - 1);

            prenoms.Sort();
            Console.WriteLine(string.Join(", ", prenoms)); // Alice, Aline, Bruno, Chloé

            string[] tableau = prenoms.ToArray();
            Console.WriteLine($"Taille du tableau : {tableau.Length}"); // Length pour un tableau, Count pour une liste
        }

        // 7.4 Bonus : file d'attente et pile
        public void Boulangerie()
        {
            // Queue : FIFO ( premier entré, premier sorti )
            Queue<string> file = new Queue<string>();

            // Stack : LIFO ( dernier entré, premier sorti )
            Stack<string> historique = new Stack<string>();

            while (true)
            {
                Console.Write("> ");
                string commande = (Console.ReadLine() ?? "").Trim();

                if (commande == "quitter") break;

                if (commande.StartsWith("arrive "))
                {
                    string nom = commande.Substring(7); // après "arrive "
                    file.Enqueue(nom);
                    historique.Push($"arrive {nom}");
                    Console.WriteLine($"{nom} fait la file ({file.Count} client(s))");
                }
                else if (commande == "servir")
                {
                    if (file.Count == 0)
                    {
                        Console.WriteLine("Personne à servir.");
                        continue;
                    }
                    string servi = file.Dequeue();
                    historique.Push($"servi {servi}");
                    Console.WriteLine($"{servi} est servi.");
                }
                else if (commande == "prochain")
                {
                    // Peek : regarde sans retirer
                    Console.WriteLine(file.Count > 0 ? $"Prochain : {file.Peek()}" : "File vide.");
                }
                else if (commande == "annuler")
                {
                    if (historique.Count == 0)
                    {
                        Console.WriteLine("Rien à annuler.");
                        continue;
                    }
                    // Pop : retire la DERNIÈRE action
                    Console.WriteLine($"Action annulée : {historique.Pop()}");
                    // ( version simple : on affiche l'action annulée sans modifier la file )
                }
                else
                {
                    Console.WriteLine("Commandes : arrive <nom>, servir, prochain, annuler, quitter");
                }
            }
        }
    }
}
