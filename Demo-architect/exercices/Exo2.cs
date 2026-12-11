using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    internal class Exo2
    {
        public static void Exo()
        {
            /*
 Exercice 2 : conversion
Récupérer une valeur en string : Console.Readline()

convertir la valeur string et afficher le type et la valeur des variables ( GetType()):

valueDouble

valueLong

valueshort

valueInt


Récupérer le nom et age de l'utilisateur

Afficher : Vous êtes ... l'année prochaine vous aurez ... ans
 */

            Console.WriteLine("Entrez une valeur :");
            string? response = Console.ReadLine();

            double resultDouble = Convert.ToDouble(response);
            Console.WriteLine($"La valeur : {resultDouble} - le type : {resultDouble.GetType()}");

            long resultLong = long.Parse(response);
            Console.WriteLine($"La valeur : {resultLong} - le type : {resultLong.GetType()}");


            short resultShort = short.Parse(response);
            Console.WriteLine($"La valeur : {resultShort} - le type : {resultShort.GetType()}");

            int resultInt = (int)resultShort;
            Console.WriteLine($"La valeur : {resultInt} - le type : {resultInt.GetType()}");


            Console.WriteLine("Entrez votre nom : ");
            string nom = Console.ReadLine();

            Console.WriteLine("Entrez votre age : ");
            int age = int.Parse(Console.ReadLine());


            Console.WriteLine($"Vous êtes {nom} et l'année prochaine vous aurez {age + 1}");
        }
    }
}
