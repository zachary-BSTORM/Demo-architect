# Exercice 8 : les dictionnaires

> Notions : Dictionary<TKey, TValue>, Add / TryAdd, ContainsKey, TryGetValue, Remove, foreach sur KeyValuePair, Keys, Values

## 8.1 Annuaire ★
- Créer un `Dictionary<string, string>` : nom → numéro de téléphone
- Menu en boucle :
```
1. Ajouter un contact
2. Rechercher un contact
3. Supprimer un contact
4. Afficher tous les contacts
0. Quitter
```
- Ajouter : refuser un nom déjà présent ( ContainsKey ou TryAdd )
- Rechercher : utiliser `TryGetValue`
- Afficher : `nom : numéro` avec un foreach sur le dictionnaire

## 8.2 Compter les mots ★★
- Demander une phrase
- Mettre la phrase en minuscules et retirer la ponctuation ( , . ! ? )
- Compter combien de fois chaque mot apparaît avec un `Dictionary<string, int>`
- Afficher chaque mot et son nombre d'apparitions
- Afficher le mot le plus fréquent
- Bonus : faire la même chose pour les lettres avec un `Dictionary<char, int>`

## 8.3 Le stock du magasin ★★
- Créer un dictionnaire de stock initial :
  `pain → 20, croissant → 35, baguette → 50, éclair → 8`
- Créer un dictionnaire de prix ( `decimal` ) pour les mêmes produits
- Menu en boucle :
  - `vendre` : demander le produit et la quantité, refuser si le produit n'existe pas ou si le stock est insuffisant, afficher le prix à payer
  - `stock` : afficher le stock ; afficher `RUPTURE` à côté des produits à 0
  - `reappro` : ajouter une quantité à un produit ( le créer s'il n'existe pas, avec son prix )
  - `quitter` : afficher le chiffre d'affaires total de la session

## 8.4 Traducteur ★
- Créer un dictionnaire français → anglais d'au moins 10 mots
- Demander une phrase et la traduire mot par mot
- Un mot inconnu reste entre crochets : `le [chien] mange` 
