using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    // Corrigé : Exercice 8 - les dictionnaires
    internal class Exo8
    {
        // 8.1 Annuaire
        public void Annuaire()
        {
            // Dictionary<clé, valeur> : on retrouve une valeur grâce à sa clé ( clé unique )
            Dictionary<string, string> annuaire = new Dictionary<string, string>();
            string choix;

            do
            {
                Console.WriteLine();
                Console.WriteLine("1. Ajouter  2. Rechercher  3. Supprimer  4. Afficher  0. Quitter");
                Console.Write("Choix : ");
                choix = Console.ReadLine() ?? "";

                switch (choix)
                {
                    case "1":
                        Console.Write("Nom : ");
                        string nom = Console.ReadLine() ?? "";
                        Console.Write("Téléphone : ");
                        string tel = Console.ReadLine() ?? "";

                        // Add lève une exception si la clé existe déjà
                        // TryAdd renvoie false à la place
                        if (!annuaire.TryAdd(nom, tel))
                        {
                            Console.WriteLine("Ce contact existe déjà.");
                        }
                        break;

                    case "2":
                        Console.Write("Nom recherché : ");
                        string recherche = Console.ReadLine() ?? "";

                        // TryGetValue : vérifie ET récupère en une seule fois
                        // ( annuaire[recherche] lèverait KeyNotFoundException si la clé n'existe pas )
                        if (annuaire.TryGetValue(recherche, out string? numero))
                        {
                            Console.WriteLine($"{recherche} : {numero}");
                        }
                        else
                        {
                            Console.WriteLine("Contact introuvable.");
                        }
                        break;

                    case "3":
                        Console.Write("Nom à supprimer : ");
                        if (!annuaire.Remove(Console.ReadLine() ?? ""))
                        {
                            Console.WriteLine("Contact introuvable.");
                        }
                        break;

                    case "4":
                        // chaque élément est une paire clé / valeur
                        foreach (KeyValuePair<string, string> contact in annuaire)
                        {
                            Console.WriteLine($"{contact.Key} : {contact.Value}");
                        }
                        break;
                }
            } while (choix != "0");
        }

        // 8.2 Compter les mots
        public void CompterMots()
        {
            Console.Write("Phrase : ");
            string phrase = (Console.ReadLine() ?? "").ToLower();

            foreach (char ponctuation in ",.!?")
            {
                phrase = phrase.Replace(ponctuation.ToString(), "");
            }

            Dictionary<string, int> compteur = new Dictionary<string, int>();

            foreach (string mot in phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (compteur.ContainsKey(mot))
                {
                    compteur[mot]++; // la clé existe : on augmente
                }
                else
                {
                    compteur[mot] = 1; // nouvelle clé
                }
            }

            string motFrequent = "";
            int maxApparitions = 0;

            foreach (KeyValuePair<string, int> paire in compteur)
            {
                Console.WriteLine($"{paire.Key} : {paire.Value}");

                if (paire.Value > maxApparitions)
                {
                    maxApparitions = paire.Value;
                    motFrequent = paire.Key;
                }
            }

            Console.WriteLine($"Mot le plus fréquent : {motFrequent} ({maxApparitions} fois)");

            // -----------------------------------------------
            // bonus : les lettres
            Dictionary<char, int> lettres = new Dictionary<char, int>();

            foreach (char c in phrase)
            {
                if (!char.IsLetter(c)) continue;

                // GetValueOrDefault : renvoie 0 si la clé n'existe pas encore
                lettres[c] = lettres.GetValueOrDefault(c) + 1;
            }

            foreach (KeyValuePair<char, int> paire in lettres)
            {
                Console.Write($"{paire.Key}:{paire.Value} ");
            }
            Console.WriteLine();
        }

        // 8.3 Le stock du magasin
        public void Stock()
        {
            Dictionary<string, int> stock = new Dictionary<string, int>
            {
                { "pain", 20 },
                { "croissant", 35 },
                { "baguette", 50 },
                { "éclair", 8 }
            };

            // decimal pour l'argent : pas d'erreur d'arrondi comme avec double
            Dictionary<string, decimal> prix = new Dictionary<string, decimal>
            {
                { "pain", 3.20m },
                { "croissant", 1.30m },
                { "baguette", 1.60m },
                { "éclair", 2.90m }
            };

            decimal chiffreAffaires = 0;

            while (true)
            {
                Console.Write("Commande ( vendre / stock / reappro / quitter ) : ");
                string commande = (Console.ReadLine() ?? "").Trim().ToLower();

                if (commande == "quitter") break;

                switch (commande)
                {
                    case "vendre":
                        Console.Write("Produit : ");
                        string produit = (Console.ReadLine() ?? "").Trim().ToLower();

                        if (!stock.ContainsKey(produit))
                        {
                            Console.WriteLine("Produit inconnu.");
                            break;
                        }

                        Console.Write("Quantité : ");
                        if (!int.TryParse(Console.ReadLine(), out int quantite) || quantite <= 0)
                        {
                            Console.WriteLine("Quantité invalide.");
                            break;
                        }

                        if (quantite > stock[produit])
                        {
                            Console.WriteLine($"Stock insuffisant ( reste {stock[produit]} ).");
                            break;
                        }

                        stock[produit] -= quantite;
                        decimal total = quantite * prix[produit];
                        chiffreAffaires += total;
                        Console.WriteLine($"À payer : {total:F2} €");
                        break;

                    case "stock":
                        foreach (KeyValuePair<string, int> article in stock)
                        {
                            string alerte = article.Value == 0 ? " RUPTURE" : "";
                            Console.WriteLine($"{article.Key,-10} {article.Value,4}{alerte}");
                        }
                        break;

                    case "reappro":
                        Console.Write("Produit : ");
                        string nouveau = (Console.ReadLine() ?? "").Trim().ToLower();
                        Console.Write("Quantité : ");
                        int.TryParse(Console.ReadLine(), out int ajout);

                        if (stock.ContainsKey(nouveau))
                        {
                            stock[nouveau] += ajout;
                        }
                        else
                        {
                            Console.Write("Nouveau produit, prix : ");
                            decimal.TryParse(Console.ReadLine(), out decimal nouveauPrix);
                            stock.Add(nouveau, ajout);
                            prix.Add(nouveau, nouveauPrix);
                        }
                        break;

                    default:
                        Console.WriteLine("Commande inconnue.");
                        break;
                }
            }

            Console.WriteLine($"Chiffre d'affaires : {chiffreAffaires:F2} €");
        }

        // 8.4 Traducteur
        public void Traducteur()
        {
            Dictionary<string, string> dico = new Dictionary<string, string>
            {
                { "le", "the" }, { "la", "the" }, { "un", "a" }, { "une", "a" },
                { "chat", "cat" }, { "maison", "house" }, { "mange", "eats" },
                { "grand", "big" }, { "petit", "small" }, { "rouge", "red" },
                { "et", "and" }, { "pomme", "apple" }
            };

            Console.Write("Phrase en français : ");
            string[] mots = (Console.ReadLine() ?? "").ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            List<string> traduction = new List<string>();

            foreach (string mot in mots)
            {
                if (dico.TryGetValue(mot, out string? anglais))
                {
                    traduction.Add(anglais);
                }
                else
                {
                    traduction.Add($"[{mot}]");
                }
            }

            Console.WriteLine(string.Join(" ", traduction));
        }
    }
}
