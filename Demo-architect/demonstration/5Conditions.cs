using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _5Conditions
    {
        public static void Demo()
        {
            int nb1 = 5;
            // if

            if (nb1 == 5)
            {
                Console.WriteLine("La valeur est 5");
            }

            if (nb1 < 5)
            {
                Console.WriteLine("La valeur est 5");
            }

            //------------------------------------------------------------
            // if ... else

            if (nb1 == 5)
            {
                Console.WriteLine("La valeur est 5");
            }
            else
            {
                Console.WriteLine("La valeur n'est pas 5");
            }


            //------------------------------------------------------------
            // if ... else if ... else ... 

            if (nb1 == 5)
            {

            }
            else if (nb1 == 6)
            {

            }
            else if (nb1 == 7)
            {

            }
            else if (nb1 == 8)
            {

            }
            else
            {

            }

            // -------------------------------------------

            int dayOfWeek = 5;

            switch (dayOfWeek)
            {
                case 5:
                    Console.WriteLine("Nous sommes vendredi");
                    break;

                case 6:
                case 7:
                    Console.WriteLine("Nous sommes vendredi");
                    break;

                default:
                    Console.WriteLine("Cette valeur n'est pas gérer !");
                    break;
            }


            switch (dayOfWeek)
            {
                case < 5:
                    Console.WriteLine("inférieur à 5");
                    break;

                case < 10 and > 0:
                    Console.WriteLine("Entre 0 et 10");
                    break;
            }

            // -----------------------------------------

            // ternaire

            int value = 5;

            string result = value == 5 ? "la valeur est à 5" : "La valeur n'est pas à 5";

            string result2 = value == 5 ? "la valeur est à 5" : value == 7 ? "la valeur est à 7" : "la valeur n' est pas à 7";
        }
    }
}
