# Exercice 5 : les boucles

> Notions : for, while, do...while, break, continue + conversions, conditions, switch, modulo

## 5.1 Table de multiplication ★
- Demander un nombre à l'utilisateur
- Tant que la saisie n'est pas un entier valide : redemander ( do...while + int.TryParse )
- Afficher sa table de multiplication de 1 à 10 :
  `7 x 1 = 7` ... `7 x 10 = 70`

## 5.2 FizzBuzz ★
- Afficher les nombres de 1 à 100
- Si le nombre est divisible par 3 : afficher `Fizz` à la place
- Si le nombre est divisible par 5 : afficher `Buzz`
- Si le nombre est divisible par 3 ET par 5 : afficher `FizzBuzz`
- ( attention à l'ordre des conditions ! )

## 5.3 Statistiques de notes ★★
- Demander des notes ( sur 20 ) à l'utilisateur jusqu'à ce qu'il tape `fin`
- Une saisie qui n'est pas un nombre ou qui n'est pas entre 0 et 20 est ignorée ( continue ) avec un message
- À la fin, afficher : le nombre de notes, la somme, la moyenne, la plus petite et la plus grande note
- Si aucune note n'a été saisie : afficher `Aucune note`

## 5.4 Le nombre mystère, version 2 ★★
- Reprendre l'exercice 3 ( nombre mystère entre 1 et 100 )
- Le joueur a **7 essais** maximum
- Utiliser un switch avec `case int n when ...` pour les indices plus / moins
- Afficher le nombre d'essais utilisés en cas de victoire
- Afficher le nombre mystère en cas de défaite
- Bonus : à la fin, demander `Rejouer ? (o/n)` et relancer une partie

## 5.5 Pyramide d'étoiles ★★★
- Demander une hauteur
- Afficher un triangle d'étoiles avec deux boucles imbriquées :
```
*
**
***
****
```
- Bonus : afficher une pyramide centrée
```
   *
  ***
 *****
*******
```
