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

            switch(inputUser)
            {
                case  int n when n < mystery:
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
    }
}




