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


            //int qty = 0;

            //Console.WriteLine("Combien de valeurs de la suite de fobonnacci voulez-vous ?");
            //while (!int.TryParse(Console.ReadLine() , out  qty));

            ////  : 0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55

            //int a = 0;
            //int b = 1;

            //for (int i = 1; i <= qty; i++)
            //{
            //    Console.WriteLine($"La {i} valeur de fibonnacci est : {a}");

            //    int next = a + b;

            //    a = b;
            //    b = next;

            //}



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

            int x;

            Console.WriteLine("Combien de nombres premiers afficher ? ");
            while (!int.TryParse(Console.ReadLine() , out x)) ;

            int find = 0;
            int nombre = 2;


            while (find < x)
            {
                bool IsPrime = true;

                for (int i = 2; i < nombre; i++)
                {
                    if(nombre % i == 0)
                    {
                        IsPrime = false;
                    }
                }

                if (IsPrime)
                {
                    Console.WriteLine($"nombre premier : {nombre}");
                    find++;
                }
                nombre++;
            }

          


                // afficher les tables de multiplication de 1 à 10;

                //int defaultValue = 10;

                //Console.WriteLine("Entrez le nombre de table souhaiter !");
                //string response = Console.ReadLine();

                //if(response.All(char.IsDigit))
                //{
                //    defaultValue = int.Parse(response);
                //}


                //for (int table = 1; table <= defaultValue; table++) // 1 -> 10
                //{
                //    Console.WriteLine($"---- La table de {table} -------");

                //    for (int multi = 1; multi < 11; multi++) // 1 -> 10
                //    {
                //        Console.WriteLine($" {multi} * {table} = {table * multi}");
                //    }

                //    Console.WriteLine("------------------------------------");
                //}


            }
    }
}





