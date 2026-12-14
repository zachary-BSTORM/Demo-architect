// namespace : nom du projet 
using Demo_architect.demonstration;
using Microsoft.VisualBasic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Demo_architect
{
    // Classe : Commence par une majuscule 
    // une classe par fichier 
    internal class Program
    {
        // Program.cs : point d'entré de l'application
        static void Main(string[] args)
        {

            // 2147483647
            int max = int.MaxValue;

            //-2147483648 : dépassement sans erreur lors de l'execution
            //max += 1;

            // renvoie une erreur si on effectue un dépassement des limites
            int maxPlusUnChecked = checked(max + 1);

            // comportement par défaut
            //int maxPlusUnUnchecked = unchecked(max + 1);

            Console.WriteLine(maxPlusUnChecked);


        }
    }
}


