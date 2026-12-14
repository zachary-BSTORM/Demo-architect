// namespace : nom du projet 


namespace Demo_architect
{
    // Classe : Commence par une majuscule 
    // une classe par fichier 
    internal class Program
    {
        // Program.cs : point d'entré de l'application
        static void Main(string[] args)
        {

            // fibonnacci : Le suivant = le total des deux derniers
            /*
             ALGORITHME Fibonacci

                VARIABLES
                    x            : entier
                    a, b, suivant   : entier long

                DÉBUT
                    LIRE x

                    a ← 0
                    b ← 1

                    POUR i DE 1 À x FAIRE
    
                        ÉCRIRE a
                        suivant ← a + b         // nouveau terme = somme des deux précédents
                        a ← b                   // on décale : a prend la place de b
                        b ← suivant             // b prend la place du nouveau terme
                    FIN POUR
                FIN
             */




            // un nombre premier est divisible uniquement par : lui-même et 1
            /*
             ALGORITHME NombrePremierSimple

                VARIABLES
                    nombre, i, compteur : entier

                DÉBUT
                    ÉCRIRE "Entrez un nombre :"
                    LIRE nombre

                    compteur ← 0

                    POUR i DE 1 À nombre FAIRE
                        SI nombre MOD i = 0 ALORS          // i divise nombre
                            compteur ← compteur + 1
                        FIN SI
                    FIN POUR

                    SI compteur = 2 ALORS                  // exactement 2 diviseurs : 1 et lui-même
                        ÉCRIRE nombre, " est premier"
                    SINON
                        ÉCRIRE nombre, " n'est pas premier"
                    FIN SI
                FIN
             */



            // afficher les tables de multiplication de 1 à 10;
        }
    }
}





