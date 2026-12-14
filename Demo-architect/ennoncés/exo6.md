# Exercice 6 : les tableaux

> Notions : déclaration, index, Length, for / foreach, la classe Array, tableaux à 2 dimensions, string comme tableau de char

## 6.1 Températures de la semaine ★
- Déclarer un tableau `string[] jours` avec les 7 jours de la semaine
- Déclarer un tableau `double[] temperatures` de 7 cases
- Demander la température de chaque jour ( `Température de lundi :` )
- Afficher : la moyenne de la semaine, le jour le plus chaud et le jour le plus froid ( avec leur température )

## 6.2 Inverser un tableau ★
- Déclarer `int[] nombres = { 4, 8, 15, 16, 23, 42 };`
- Créer un **nouveau** tableau contenant les valeurs à l'envers **sans** utiliser `Array.Reverse`
- Afficher les deux tableaux sur une ligne avec `string.Join`
- Ensuite, faire la même chose avec `Array.Reverse` et comparer

## 6.3 Recherche dans un tableau ★★
- Remplir un tableau de 20 entiers aléatoires entre 1 et 10 : `Random.Shared.Next(1, 11)`
- Afficher le tableau
- Demander un nombre à l'utilisateur
- Afficher s'il est présent, **à quels index** et **combien de fois**
- Afficher ensuite le tableau trié ( `Array.Sort` ) et la valeur la plus fréquente

## 6.4 Analyse d'une phrase ★★
- Demander une phrase
- Compter les voyelles ( a e i o u y ) avec un foreach sur la chaîne et un switch
- Compter les mots ( Split )
- Dire si la phrase est un palindrome en ignorant les espaces et les majuscules :
  `Esope reste ici et se repose` → palindrome
  ( comparer le caractère `i` avec le caractère `Length - 1 - i` )

## 6.5 Tableau à 2 dimensions ★★★
- Créer un tableau `int[,] table = new int[10, 10];`
- Le remplir avec la table de multiplication ( `table[i, j] = (i + 1) * (j + 1)` )
- L'afficher sous forme de grille alignée ( astuce : `{valeur,4}` dans l'interpolation )
- Bonus : afficher la somme de la diagonale
