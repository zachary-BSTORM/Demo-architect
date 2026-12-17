using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.demonstration
{
    internal class _7Boucles
    {
        public void Demo()
        {
            bool isCorrect = false;

            // For : array
            for (int i = 0; i < 10; i ++)
            {
                
            }



            string message = "hello CSharp";


            for (int i = 0; i < message.Length; i++)
            {
                Console.WriteLine(message[i]);
            }


            for (int i = message.Length - 1; i >= 0; i -= 2)
            {
                Console.WriteLine(message[i]);
            }


            // ---------------------------------------------

            // While : teste avant d'executer le code
            while (isCorrect)
            {
                
            }
            int life = 10;
            bool again = false;


            // toute condition renvoyant un booléen peut être utilisé
            while (life > 0 || again)
            {
                // Il est obligatoire de gérer la condition d'arrêt de la boucle

                // de manière automatique
                life -= 1;

                // de récupérer une valeur pendant l'execution qui permet de stopper la boucle
                Console.WriteLine("Again ? q = quitter");
                string response = Console.ReadLine();

                if (response == "q")
                {
                    again = true;
                }
            }


            // do ... while : permet d'excuter le code avant de tester 
            do
            {
                
            }
            while (isCorrect);




            int age = 0;

            do
            {
                Console.WriteLine("Entrez votre age !");
                age = int.Parse(Console.ReadLine());
            }
            while (age > 18);





            int value = 0;

            bool isCorrectt = false;

            while (!isCorrectt)
            {
                string result = Console.ReadLine();

                isCorrect = int.TryParse(result, out value);
            }


            while (!int.TryParse(Console.ReadLine(), out int value2)) ;


            // foreach

            List<int> values = new() { 1, 2, 3 };
            List<int> odd = new();
            List<int> even = new();

            // var typage dynamique
            foreach (int item in values)
            {
                if (item % 2 == 0)
                {
                    even.Add(item);
                }
                else
                {
                    odd.Add(item);
                }
            }

        }
    }
}
