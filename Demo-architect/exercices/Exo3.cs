using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    internal class Exo3
    {
        /*
         # Exercice 3 

            - Jeu du nombre mystère : ( sans boucle ) 

            - int mystery = Random.Shared.Next(101);

            - Génération d'un nombre mystère : Random.Shared.Next(101); valeur non-comprise
            - Demander à l'utilisateur d'entrez un nombre
            - si le nombre est plus petit ou plus grand afficher l'info

         */

        public void MysteryNumber()
        {
            int mystery = Random.Shared.Next(101);

            Console.WriteLine("Bienvenue au jeu du plus ou moins ! ");
            Console.WriteLine("Entrez un nombre entre 1 et 100 !");

            int inputUser = int.Parse(Console.ReadLine());

            if (inputUser < mystery)
            {
                Console.WriteLine("La valeur plus grande");
            }
            else
                if (inputUser > mystery)
                {
                    Console.WriteLine("La valeur plus petit");

                }
                else
                {
                    Console.WriteLine($"Bravo vous avez trouvez le nombre mystère {mystery}");
                }

            // -------------------------------------------------------------------

            switch (inputUser)
            {
                case int n when n < mystery:
                    Console.WriteLine("La valeur plus grande");
                    break;
                case int n when n > mystery:
                    Console.WriteLine("La valeur plus petit");
                    break;
                case int n when n == mystery:
                    Console.WriteLine($"Bravo vous avez trouvez le nombre mystère {mystery}");
                    break;
            }
        }



        /*
         
        - Calculatrice simple : ( + - * / % )

        - On récupère le nb1 
        - on récupère l'opérateur
        - On récupère le nb2


        - en fonction de l'opérateur afficher le résultat          
         */

        public void Calculatrice()
        {
            int nb1 = 0;
            string op = "";
            int nb2 = 0;


            Console.Write("Entrez la première valeur : ");
            int.TryParse(Console.ReadLine(), out nb1);

            Console.WriteLine("Entrez un opérateur : + - * / % ");
            op = Console.ReadLine();


            Console.Write("Entrez la deuxième valeur : ");
            int.TryParse(Console.ReadLine(), out nb2);


            switch (op)
            {
                case "+":
                    Console.WriteLine($"Le resulte de {nb1} {op} {nb2} = {nb1 + nb2}");
                    break;

                case "-":
                    Console.WriteLine($"Le resulte de {nb1} {op} {nb2} = {nb1 - nb2}");
                    break;

                case "*":
                    Console.WriteLine($"Le resulte de {nb1} {op} {nb2} = {nb1 * nb2}");
                    break;

                case "%":
                    Console.WriteLine($"Le resulte de {nb1} {op} {nb2} = {nb1 % nb2}");
                    break;

                case "/":
                    if (nb2 != 0)
                    {
                        Console.WriteLine($"Le resultat de {nb1} {op} {nb2} = {nb1 / nb2}");
                    }
                    else
                    {
                        Console.WriteLine("La division par zero n'est pas possible ");
                    }
                    break;
            }
        }
    }
}
