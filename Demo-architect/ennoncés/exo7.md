# Exercice 7 : les listes génériques

> Notions : List<T>, Add, Insert, Remove, RemoveAt, Contains, IndexOf, Count, Sort, Clear, ToArray + boucles et switch
> Bonus : Queue<T> et Stack<T>

## 7.1 Liste de courses ★
- Créer une `List<string>` vide
- Afficher un menu en boucle jusqu'au choix 0 :
```
1. Ajouter un article
2. Supprimer un article
3. Afficher la liste
4. Vider la liste
0. Quitter
```
- Ajouter : refuser un article vide ou déjà présent ( Contains )
- Supprimer : afficher un message si l'article n'existe pas
- Afficher : liste numérotée + nombre d'articles ( Count )
- Bonus : la recherche ne tient pas compte des majuscules

## 7.2 Liste de nombres ★★
- Demander des entiers à l'utilisateur jusqu'à ce qu'il tape `0` ( le 0 n'est pas ajouté )
- Afficher :
  - la liste complète
  - uniquement les nombres pairs
  - la somme, le minimum et le maximum **sans** LINQ ( avec une boucle )
- Supprimer tous les nombres négatifs de la liste
  ( ⚠ on ne peut pas faire `Remove` dans un `foreach` : trouver une solution )
- Trier la liste et l'afficher

## 7.3 Classement ★★
- Créer une liste de prénoms : `Alice, Bruno, Chloé, David`
- Insérer `Aline` en 2e position ( Insert )
- Afficher la position de `Chloé` ( IndexOf )
- Supprimer le dernier élément ( RemoveAt )
- Trier par ordre alphabétique puis afficher avec `string.Join(", ", ...)`
- Convertir la liste en tableau ( ToArray ) et afficher la longueur du tableau

## 7.4 Bonus : la file d'attente de la boulangerie ★★★
- Utiliser une `Queue<string>` pour les clients ( premier arrivé, premier servi )
  - `Enqueue` : un client arrive
  - `Dequeue` : le client suivant est servi
  - `Peek` : qui est le prochain ?
- Utiliser une `Stack<string>` pour un historique d'annulation :
  chaque action est empilée ( Push ), la commande `annuler` dépile ( Pop ) la dernière action
- Menu en boucle : `arrive <nom>`, `servir`, `prochain`, `annuler`, `quitter`
