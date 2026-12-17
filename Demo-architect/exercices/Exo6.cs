using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_architect.exercices
{
    internal class Exo6
    {
        public void Contacts()
        {
            List<Dictionary<string, string>> contacts = new()
            {
                new Dictionary<string, string> { ["Bob"] = "01234567"  }
            };


            bool continuer = true;


            while (continuer)
            {
                Console.Clear();
                Console.WriteLine("1 - Ajouter");
                Console.WriteLine("2 - Afficher les contacts");
                Console.WriteLine("3 - Supprimer un contact");
                Console.WriteLine("4 - Modifier un contact");
                Console.WriteLine("5 - Quitter");

                string choice = Console.ReadLine();



                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Ajouter un contact");
                        bool added = false;
                        do
                        {
                            Console.WriteLine("Entrez le nom du nouveau contact !");
                            string nom = Console.ReadLine();

                            while (nom.Length < 3 || nom.Trim() == "")
                            {
                                Console.WriteLine("Le nom doit faire au moins 3 caractères ! ");
                                nom = Console.ReadLine();
                            }

                            bool exist = false;

                            foreach (Dictionary<string, string> dico in contacts)
                            {
                                if (dico.ContainsKey(nom))
                                {
                                    exist = true;
                                }
                            }

                            if (exist)
                            {
                                Console.WriteLine("Ce nom est déja utilisé");
                            }
                            else
                            {
                                Console.WriteLine("Entrez le numéro !");
                                string numero = Console.ReadLine();

                                while (numero.Length < 8 || numero.Trim() == "")
                                {
                                    Console.WriteLine("Le numero doit faire au moins 8 caractères ! ");
                                    numero = Console.ReadLine();
                                }

                                // création du dictionnaire
                                Dictionary<string, string> newContact = new();
                                newContact.Add(nom, numero);

                                // Ajout du dictionnaire dans la liste
                                contacts.Add(newContact);
                                added = true;

                                nom = "";
                                Console.WriteLine($"Le contact {nom} à bien été ajouté !");
                            }

                        } while (!added);
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("Liste des contacts");
                        for (int i = 0; i < contacts.Count; i++)
                        {
                            foreach (KeyValuePair<string, string> item in contacts[i])
                            {
                                Console.WriteLine($" {i + 1} - {item.Key} : {item.Value} ");
                            }
                        }

                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("Supprimer un contact");

                        if (contacts.Count > 0)
                        {
                            for (int i = 0; i < contacts.Count; i++)
                            {
                                foreach (var item in contacts[i])
                                {
                                    Console.WriteLine($"{i + 1} : {item.Key} - {item.Value}");
                                }
                            }
                        }

                        int index = -1;
                        while (index < 0)
                        {
                            Console.WriteLine("Entrez l'id de numéro à supprimer ");
                            if (!int.TryParse(Console.ReadLine(), out index))
                            {
                                Console.WriteLine("La valeur est incorrect ! ");
                            }
                        }

                        contacts.RemoveAt(index - 1);
                        Console.WriteLine("Contact supprimé !");

                        break;

                    case "4":
                        Console.Clear();
                        Console.WriteLine("Modifier un contact");

                        if (contacts.Count > 0)
                        {
                            for (int i = 0; i < contacts.Count; i++)
                            {
                                foreach (var item in contacts[i])
                                {
                                    Console.WriteLine($"{i + 1} : {item.Key} - {item.Value}");
                                }
                            }
                        }


                        int indexToUpdate = -1;

                        while (indexToUpdate < 0)
                        {
                            Console.WriteLine("Entrez l'id du contact à modifier !");

                            if (!int.TryParse(Console.ReadLine(), out indexToUpdate))
                            {
                                Console.WriteLine("L'id est incorrect");
                            }
                        }


                        foreach (var item in contacts[indexToUpdate - 1])
                        {
                            Console.WriteLine($" nom : {item.Key}");
                            string nouveauNom = Console.ReadLine();

                            Console.WriteLine($" numero : {item.Key}");
                            string nouveauNumero = Console.ReadLine();

                            Dictionary<string, string> UpdatedContact = new();
                            UpdatedContact.Add(nouveauNom, nouveauNumero);

                            contacts[indexToUpdate - 1] = UpdatedContact;
                        }

                        Console.WriteLine("Le contact à bien été modifier");
                        break;

                    case "5":
                        continuer = false;
                        Console.WriteLine("Au revoir !");
                        break;

                }
                Console.ReadLine();


            }
        }
    }
}
