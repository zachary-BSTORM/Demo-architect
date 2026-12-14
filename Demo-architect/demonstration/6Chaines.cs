using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _6Chaines
    {
        public static void Demo()
        {
            // une chaîne de caractères est une suite de char
            // les positions ( index ) commencent à 0

            string message = "Bonjour le monde";

            // Length : nombre de caractères
            int longueur = message.Length; // 16

            // accès à un caractère par son index : renvoie un char
            char premiereLettre = message[0]; // 'B'
            char derniereLettre = message[message.Length - 1]; // 'e'


            // --------------------------------------------------------------
            // Substring : extraire une partie de la chaîne

            // Substring(debut) : de l'index debut jusqu'à la fin
            string fin = message.Substring(8); // "le monde"

            // Substring(debut, longueur) : à partir de debut, on prend "longueur" caractères
            // Attention : le 2e paramètre est une LONGUEUR, pas un index de fin
            string debut = message.Substring(0, 7); // "Bonjour"

            // si on dépasse la taille de la chaîne : erreur ArgumentOutOfRangeException
            // string erreur = message.Substring(10, 50);


            // --------------------------------------------------------------
            // IndexOf : position d'un caractère ou d'un texte ( -1 si absent )

            string date = "14-12-2026";

            int premierTiret = date.IndexOf('-'); // 2

            string jour = date.Substring(0, premierTiret);  // "14"
            string mois = date.Substring(3, 2);             // "12"
            string annee = date.Substring(6);               // "2026"

            // combiné avec une conversion
            int anneeInt = int.Parse(date.Substring(6)); // 2026


            // --------------------------------------------------------------
            // Les plages ( C# 8 ) : autre écriture de Substring
            // [debut..fin] : la fin est EXCLUE ( ce n'est pas une longueur )
            // ^n : n caractères en partant de la fin

            string avecPlage1 = message[..7];   // "Bonjour"     ( comme Substring(0, 7) )
            string avecPlage2 = message[8..];   // "le monde"    ( comme Substring(8) )
            string avecPlage3 = message[^5..];  // "monde"       ( les 5 derniers )
            string avecPlage4 = message[3..7];  // "jour"        ( index 3 à 6 )


            // --------------------------------------------------------------
            // Autres méthodes utiles
            // une chaîne est immuable : chaque méthode renvoie une NOUVELLE chaîne

            string texte = "  Hello World  ";

            string majuscule = texte.ToUpper();               // "  HELLO WORLD  "
            string minuscule = texte.ToLower();               // "  hello world  "
            string sansEspaces = texte.Trim();                // "Hello World"
            string remplace = texte.Replace(" ", "");         // "HelloWorld"
            bool contient = texte.Contains("World");          // true
            bool commencePar = sansEspaces.StartsWith("He");  // true
            string[] morceaux = date.Split('-');              // ["14", "12", "2026"]

            Console.WriteLine($"{jour}/{mois}/{annee}");
        }
    }
}
