using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    internal class Exo4
    {

        /*
         - Demander à l’utilisateur d’entrer une année 
             afficher s’il s’agit d’une année bissextile ou non.
             ( Si l'année est divisible par 4 MAIS PAS par 100 , OU par 400 )

         */

        public void Bissextile()
        {
            /*.
                  Si l'année est divisible par 4 MAIS PAS par 100 , OU par 400 )
              */

            Console.WriteLine("Entrez une année !");
            int year = int.Parse(Console.ReadLine());



            if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
            {
                Console.WriteLine("Bissextile");
            }
            else
            {
                Console.WriteLine("non-Bissextile");
            }


            // --------------------------------------------------------


            if (year % 4 == 0 && year % 100 != 0)
            {
                Console.WriteLine("Bissextile");
            }
            else
                if (year % 400 == 0)
                {
                    Console.WriteLine("Bissextile");
                }
                else
                {
                    Console.WriteLine("non-Bissextile");
                }

        }
        /*

            ◼ Vérification d’un compte bancaire BBAN, 
            si le compte est bon affichez OK sur la console sinon KO.

            Le modulo des 10 premiers chiffres par 97 donne les 2 derniers. 
            Sauf si le modulo = 0 dans ce cas les 2 derniers chiffres sont 97.
            (utilisez la méthode « Substring » de la classe « string »).
             */

        public void VerificationIban()
        {
            // Rappel : le BBAN belge = 12 chiffres ( ex : 539-0075470-34 )
            //   - les 10 premiers chiffres = le numéro
            //   - les 2 derniers           = la clé de contrôle
            //   5390075470 % 97 = 34 -> la clé est bien 34 -> OK

            // ici 1234567891 % 97 = 3 et la clé vaut 23 -> KO
            // pour tester un OK : "539007547034"
            string bban = "123456789123";

            // Substring(debut, longueur) : le 2e paramètre est une LONGUEUR
            //   (0, 10) : à partir de l'index 0, 10 caractères
            //   (10, 2) : à partir de l'index 10, 2 caractères

            string tenFirst = bban.Substring(0, 10);
            string twoLast = bban.Substring(10, 2);


            // long obligatoire : un nombre de 10 chiffres dépasse int.MaxValue ( 2 147 483 647 )
            // avec int.Parse -> OverflowException
            long tenFirstLong = long.Parse(tenFirst);
            int twoLastInt = int.Parse(twoLast);

            /*
              10 premiers % 97 ==  les 2 derniers. 
              si le modulo = 0 dans ce cas les 2 derniers chiffres == 97.
             */

            if (tenFirstLong % 97 == twoLastInt)
            {
                Console.WriteLine("OK");
            }
            else
                if (tenFirstLong % 97 == 0 && twoLastInt == 97)
                {
                    Console.WriteLine("OK");

                }
                else
                {
                    Console.WriteLine("KO");

                }

            // ----------------------------------------
            // même logique en une seule condition :
            // ( clé normale ) OU ( reste 0 ET clé 97 )
            // les parenthèses rendent la priorité lisible : && est évalué avant ||

            if (tenFirstLong % 97 == twoLastInt || (tenFirstLong % 97 == 0 && twoLastInt == 97))
            {
                Console.WriteLine("OK");
            }
            else
            {
                Console.WriteLine("KO");
            }

            // -----------------------------------------------------------

            Console.WriteLine("Entrez le BBAN (12 chiffres, sans espaces ni tirets).");
            string? compte = Console.ReadLine();


            if (compte is null || compte.Length != 12 || !compte.All(char.IsAsciiDigit))
            {
                Console.WriteLine("KO");
                return;
            }
            long numero = long.Parse(compte.Substring(0, 10));
            int cle = int.Parse(compte.Substring(10, 2));

            long reste = numero % 97;
            // ternaire : condition ? valeur si vrai : valeur si faux
            long cleAttendue = reste == 0 ? 97 : reste;

            Console.WriteLine(cle == cleAttendue ? "OK" : "KO");
        }

        public void Fibo()
        {


            int qty = 0;

            Console.WriteLine("Combien de valeurs de la suite de fobonnacci voulez-vous ?");
            while (!int.TryParse(Console.ReadLine(), out qty)) ;

            //  : 0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55

            int a = 0;
            int b = 1;

            for (int i = 1; i <= qty; i++)
            {
                Console.WriteLine($"La {i} valeur de fibonnacci est : {a}");

                int next = a + b;

                a = b;
                b = next;

            }

        }

        public void NombrePremiers()
        {

            int x;

            Console.WriteLine("Combien de nombres premiers afficher ? ");
            while (!int.TryParse(Console.ReadLine(), out x)) ;

            int find = 0;
            int nombre = 2;


            while (find < x)
            {
                bool IsPrime = true;

                for (int i = 2; i < nombre; i++)
                {
                    if (nombre % i == 0)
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
        }

        public void TableMultiplication()
        {
            // afficher les tables de multiplication de 1 à 10;

            int defaultValue = 10;

            Console.WriteLine("Entrez le nombre de table souhaiter !");
            string response = Console.ReadLine();

            if (response.All(char.IsDigit))
            {
                defaultValue = int.Parse(response);
            }


            for (int table = 1; table <= defaultValue; table++) // 1 -> 10
            {
                Console.WriteLine($"---- La table de {table} -------");

                for (int multi = 1; multi < 11; multi++) // 1 -> 10
                {
                    Console.WriteLine($" {multi} * {table} = {table * multi}");
                }

                Console.WriteLine("------------------------------------");
            }
        }
    }
}