using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    // Corrigé : Exercice 9 - récapitulatif
    internal class Exo9
    {
        // 9.1 Bulletin de classe
        public void Bulletin()
        {
            // un dictionnaire dont la VALEUR est une liste : chaque élève a ses propres notes
            Dictionary<string, List<double>> classe = new Dictionary<string, List<double>>();
            string choix;

            do
            {
                Console.WriteLine();
                Console.WriteLine("1. Ajouter un élève  2. Ajouter une note  3. Bulletin  4. Classement  0. Quitter");
                Console.Write("Choix : ");
                choix = Console.ReadLine() ?? "";

                switch (choix)
                {
                    case "1":
                        Console.Write("Nom de l'élève : ");
                        string nouvelEleve = (Console.ReadLine() ?? "").Trim();

                        if (nouvelEleve == "" || !classe.TryAdd(nouvelEleve, new List<double>()))
                        {
                            Console.WriteLine("Nom vide ou élève déjà existant.");
                        }
                        break;

                    case "2":
                        Console.Write("Élève : ");
                        string nomNote = (Console.ReadLine() ?? "").Trim();

                        if (!classe.TryGetValue(nomNote, out List<double>? notesEleve))
                        {
                            Console.WriteLine("Élève introuvable.");
                            break;
                        }

                        double note;
                        bool noteValide;
                        do
                        {
                            Console.Write("Note ( 0 à 20 ) : ");
                            noteValide = double.TryParse(Console.ReadLine(), out note) && note >= 0 && note <= 20;
                        } while (!noteValide);

                        // la liste est un type référence : l'ajout modifie directement la liste du dictionnaire
                        notesEleve.Add(note);
                        break;

                    case "3":
                        Console.Write("Élève : ");
                        string nomBulletin = (Console.ReadLine() ?? "").Trim();

                        if (!classe.TryGetValue(nomBulletin, out List<double>? notes))
                        {
                            Console.WriteLine("Élève introuvable.");
                            break;
                        }

                        if (notes.Count == 0)
                        {
                            Console.WriteLine($"{nomBulletin} : pas de note");
                            break;
                        }

                        double somme = 0;
                        foreach (double n in notes) somme += n;
                        double moyenne = somme / notes.Count;

                        // switch expression avec des motifs relationnels : testés dans l'ordre
                        string mention = moyenne switch
                        {
                            >= 16 => "Très bien",
                            >= 14 => "Bien",
                            >= 12 => "Assez bien",
                            >= 10 => "Réussi",
                            _ => "Échec"
                        };

                        Console.WriteLine($"{nomBulletin} - notes : {string.Join(" / ", notes)}");
                        Console.WriteLine($"Moyenne : {moyenne:F2} - {mention}");
                        break;

                    case "4":
                        // on construit deux listes parallèles : noms et moyennes ( même index )
                        List<string> noms = new List<string>();
                        List<double> moyennes = new List<double>();

                        foreach (KeyValuePair<string, List<double>> eleve in classe)
                        {
                            if (eleve.Value.Count == 0)
                            {
                                Console.WriteLine($"{eleve.Key} : pas de note");
                                continue;
                            }

                            double total = 0;
                            foreach (double n in eleve.Value) total += n;

                            noms.Add(eleve.Key);
                            moyennes.Add(total / eleve.Value.Count);
                        }

                        // tri par sélection : à chaque tour on cherche la meilleure moyenne restante
                        // et on l'échange avec la position i ( dans les DEUX listes )
                        for (int i = 0; i < moyennes.Count - 1; i++)
                        {
                            int meilleur = i;
                            for (int j = i + 1; j < moyennes.Count; j++)
                            {
                                if (moyennes[j] > moyennes[meilleur]) meilleur = j;
                            }

                            // échange avec un tuple : (a, b) = (b, a)
                            (moyennes[i], moyennes[meilleur]) = (moyennes[meilleur], moyennes[i]);
                            (noms[i], noms[meilleur]) = (noms[meilleur], noms[i]);
                        }

                        for (int i = 0; i < noms.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {noms[i]} - {moyennes[i]:F2}");
                        }
                        break;
                }
            } while (choix != "0");
        }

        // 9.2 Mini banque
        public void Banque()
        {
            Dictionary<string, decimal> comptes = new Dictionary<string, decimal>();
            Dictionary<string, List<string>> historiques = new Dictionary<string, List<string>>();
            string choix;

            do
            {
                Console.WriteLine();
                Console.WriteLine("1. Ouvrir  2. Dépôt  3. Retrait  4. Virement  5. Relevé  0. Quitter");
                Console.Write("Choix : ");
                choix = Console.ReadLine() ?? "";

                switch (choix)
                {
                    case "1":
                        Console.Write("BBAN ( ex : 539-0075470-34 ) : ");
                        string bban = (Console.ReadLine() ?? "").Replace("-", "").Replace(" ", "");

                        // même validation que l'exercice 4
                        if (bban.Length != 12 || !long.TryParse(bban, out _))
                        {
                            Console.WriteLine("Le BBAN doit contenir 12 chiffres.");
                            break;
                        }

                        long dixPremiers = long.Parse(bban.Substring(0, 10));
                        int cle = int.Parse(bban.Substring(10, 2));
                        long reste = dixPremiers % 97;
                        long cleAttendue = reste == 0 ? 97 : reste;

                        if (cle != cleAttendue)
                        {
                            Console.WriteLine("BBAN invalide ( clé modulo 97 incorrecte ).");
                        }
                        else if (comptes.ContainsKey(bban))
                        {
                            Console.WriteLine("Ce compte existe déjà.");
                        }
                        else
                        {
                            comptes.Add(bban, 0);
                            historiques.Add(bban, new List<string> { "ouverture" });
                            Console.WriteLine("Compte ouvert.");
                        }
                        break;

                    case "2":
                    case "3":
                        Console.Write("Compte : ");
                        string compte = (Console.ReadLine() ?? "").Replace("-", "").Replace(" ", "");

                        if (!comptes.ContainsKey(compte))
                        {
                            Console.WriteLine("Compte introuvable.");
                            break;
                        }

                        Console.Write("Montant : ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal montant) || montant <= 0)
                        {
                            Console.WriteLine("Montant invalide.");
                            break;
                        }

                        if (choix == "2")
                        {
                            comptes[compte] += montant;
                            historiques[compte].Add($"+ {montant:F2} €");
                        }
                        else if (montant > comptes[compte])
                        {
                            Console.WriteLine("Solde insuffisant.");
                        }
                        else
                        {
                            comptes[compte] -= montant;
                            historiques[compte].Add($"- {montant:F2} €");
                        }
                        break;

                    case "4":
                        Console.Write("Compte source : ");
                        string source = (Console.ReadLine() ?? "").Replace("-", "").Replace(" ", "");
                        Console.Write("Compte destination : ");
                        string destination = (Console.ReadLine() ?? "").Replace("-", "").Replace(" ", "");

                        if (!comptes.ContainsKey(source) || !comptes.ContainsKey(destination) || source == destination)
                        {
                            Console.WriteLine("Comptes invalides.");
                            break;
                        }

                        Console.Write("Montant : ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal virement) || virement <= 0 || virement > comptes[source])
                        {
                            Console.WriteLine("Montant invalide ou solde insuffisant.");
                            break;
                        }

                        comptes[source] -= virement;
                        comptes[destination] += virement;
                        historiques[source].Add($"- {virement:F2} € virement vers {destination}");
                        historiques[destination].Add($"+ {virement:F2} € virement de {source}");
                        break;

                    case "5":
                        Console.Write("Compte : ");
                        string releve = (Console.ReadLine() ?? "").Replace("-", "").Replace(" ", "");

                        if (!comptes.TryGetValue(releve, out decimal solde))
                        {
                            Console.WriteLine("Compte introuvable.");
                            break;
                        }

                        Console.WriteLine($"Solde : {solde:F2} €");
                        foreach (string operation in historiques[releve])
                        {
                            Console.WriteLine($"  {operation}");
                        }
                        break;
                }
            } while (choix != "0");

            decimal totalBanque = 0;
            foreach (decimal s in comptes.Values)
            {
                totalBanque += s;
            }

            Console.WriteLine($"{comptes.Count} compte(s) - total des soldes : {totalBanque:F2} €");
        }
    }
}
