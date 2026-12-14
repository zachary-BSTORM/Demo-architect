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
                    if ( nb2 != 0)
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




