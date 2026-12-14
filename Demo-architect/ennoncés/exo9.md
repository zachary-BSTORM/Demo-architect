# Exercice 9 : récapitulatif

> Tout ce qui a été vu : variables, conversions, opérateurs, conditions, switch, chaînes, boucles, tableaux, listes, dictionnaires

## 9.1 Bulletin de classe ★★★
- Utiliser un `Dictionary<string, List<double>>` : nom de l'élève → liste de ses notes
- Menu en boucle :
```
1. Ajouter un élève
2. Ajouter une note à un élève
3. Afficher le bulletin d'un élève
4. Afficher le classement
0. Quitter
```
- Une note doit être un nombre entre 0 et 20 ( TryParse + redemander )
- Bulletin : les notes, la moyenne ( 2 décimales : `{moyenne:F2}` ) et la mention avec un **switch expression** :
  - `>= 16` : Très bien
  - `>= 14` : Bien
  - `>= 12` : Assez bien
  - `>= 10` : Réussi
  - sinon : Échec
- Classement : afficher tous les élèves du meilleur au moins bon ( astuce : construire une liste des moyennes )
- Un élève sans note affiche `pas de note`

## 9.2 Mini banque ★★★★
- Les comptes sont stockés dans un `Dictionary<string, decimal>` : BBAN → solde
- Chaque compte a un historique : `Dictionary<string, List<string>>` : BBAN → liste des opérations
- Menu en boucle :
  - **Ouvrir un compte** : le BBAN est saisi au format `539-0075470-34`
    - retirer les tirets
    - vérifier qu'il contient 12 chiffres
    - vérifier la clé modulo 97 ( exercice 4 )
    - refuser un compte déjà existant
  - **Dépôt** : montant positif uniquement
  - **Retrait** : refuser si le solde est insuffisant
  - **Virement** : d'un compte vers un autre, les deux doivent exister
  - **Relevé** : afficher le solde et l'historique ( `+ 50,00 €`, `- 20,00 €`, `virement vers ...` )
  - **Quitter** : afficher le nombre de comptes et la somme de tous les soldes
- Comptes valides pour tester : `539-0075470-34`, `000-0000097-97`, `001-2345678-03`
