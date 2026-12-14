using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _4Operateurs
    {
        public static void Demo()
        {

            int a = 5;
            int b = 5;


            // addition 
            int resultAddition = a + b;

            // soustraction 
            int resultSoustraction = a - b;

            // multiplication 
            int resultmultiplication = a * b;

            // division 
            int resultDivision = a / b;

            // modulo : reste de la division entière
            int resultModulo = a % b;

            // 17 % 5 = 2  car 17 = 3 * 5 + 2
            int resteDivision = 17 % 5;

            // Utilisations courantes du modulo :
            // - nombre pair         : n % 2 == 0
            // - divisible par x     : n % x == 0   ( ex : année bissextile )
            // - dernier chiffre     : n % 10       ( 1234 % 10 = 4 )
            // - chiffre de contrôle : n % 97       ( numéro de compte bancaire belge )
            bool estPair = 10 % 2 == 0; // true

            // Attention : un nombre de 10 chiffres dépasse int.MaxValue ( 2 147 483 647 )
            // il faut alors utiliser un long
            long grandNombre = 5390075470;
            long resteGrandNombre = grandNombre % 97;


            // --------------------------------------------------------------
            // raccourci d'écriture
            int value = 5;

            // increment
            value++; // ici la valeur est lu avant d'étre incrémenter

            ++value;// ici la valeur est incrémenter avant d'étre lu 


            // decrement
            value--;// ici la valeur est lu avant d'étre décrémenter

            --value;// ici la valeur est decrémenter avant d'étre lu 

            // --------------------------------------------------------------
            // raccourcis d'écriture 
            value = value + 5;

            value += 5;

            value -= 5;

            value *= 5;

            value /= 5;

            value %= 5;


            // --------------------------------------------------------------

            // opérateurs comparaisons
            // <  : plus petit que 
            // <= : plus petit ou égale que

            // >  : plus grand que 
            // >= : plus grand ou égale que

            // = : affectation
            // == : comparaisons
            // != : différence

            int nb1 = 5;
            int nb2 = 7;


            bool result1 = nb1 < nb2; // true
            bool result2 = nb1 <= nb2; // true

            bool result3 = nb1 > nb2; // false
            bool result4 = nb1 >= nb2; // false

            bool result5 = nb1 == nb2; // false
            bool result6 = nb1 != nb2; // true

            bool isCorrect = true;

            bool inversion = !isCorrect;

            // --------------------------------------------------------------

            // opérateurs Logiques
            // && : ET
            // || : Ou
            // ^ : XOR ( ou exclusif )
            // ! : negation

            bool isTrue = true;
            bool isFalse = false;

            // && demande que toutes les valeurs renvoient vrai
            bool resultLogic1 = isTrue && isTrue; // vrai
            bool resultLogic2 = isTrue && isFalse; // false

            // || demande un seule réponse vrai
            bool resultLogic3 = isTrue || isFalse; // vrai
            bool resultLogic4 = isTrue || isTrue; // vrai
            bool resultLogic5 = isFalse || isFalse; // false

            // ^ demande un seule réponse vrai
            bool resultLogic6 = isTrue ^ isFalse; // vrai
            bool resultLogic7 = isTrue ^ isTrue; // false
            bool resultLogic8 = isFalse ^ isFalse; // false

            // --------------------------------------------------------------
            // coallesce : permet de tester la nullité et de prévoir une valeur dans ce cas
            string username = null;

            string email = "mail@mail.com";

            // ici on prévoit plusieurs valeur par défaut
            string nameOfUser = username ?? email ?? "inconnu";

            // ici on teste la nullité
            nameOfUser ??= username;


            // --------------------------------------------------------------

            // Boxing - unboxing

            int v1 = 5;


            // Boxing : ( conversion implicite ) 
            object o1 = v1;


            // unboxing : ( explicite ) 
            int v2 = (int)o1;


            // --------------------------------------------------------------

            // Type et GetType

            // récupérer le type d'une instance ou de tester le type

            object o2 = 54;

            Type typeO2 = o2.GetType();

            Console.WriteLine(typeO2);

            if (o2.GetType() == typeof(int))
            {

                int o2Integer = (int)o2;

                Console.WriteLine("Traitement de la valeur en entier");
            }
            else
            if (o2.GetType() == typeof(double))
            {
                Console.WriteLine("Traitement de la valeur en double");
            }


            // ------------------------------------------------------
            // tester le type 

            object inconnu = 5;

            switch (inconnu)
            {
                case int n when n > 10:
                    Console.WriteLine("LA valeur est un entier et supérieur à 10");
                    break;

                case int n:
                    Console.WriteLine("LA valeur est un entier et supérieur à 10");
                    break;
            }


            // ------------------------------------------------------
            // as : permet de faire une conversion vers un type
            object number = 123;

            // Conversion avec le mot clé : as
            string numberStr = number as string;

            // ------------------------------------------------

            // checked et unchecked
            // erreur lors du dépassement des limites 


            // 2147483647 ( max )
            int max = int.MaxValue;

            //-2147483648 ( min ) : dépassement sans erreur lors de l'execution
            //max += 1;

            // renvoie une erreur si on effectue un dépassement des limites
            int maxPlusUnChecked = checked(max + 1);

            // comportement par défaut
            //int maxPlusUnUnchecked = unchecked(max + 1);

            Console.WriteLine(maxPlusUnChecked);
        }
    }
}
