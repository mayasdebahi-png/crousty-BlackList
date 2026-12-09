# Cahier de recette

> Un **test de recette** se fait à la main, dans le navigateur, comme le ferait un client.
> On écrit à l'avance ce qu'on fait et ce qu'on doit voir, puis on note le résultat.
> À compléter à chaque sprint : on ajoute des lignes, on ne supprime jamais les anciennes.
> Avant chaque fin de sprint, on **rejoue tous les tests** : si un test qui passait ne passe
> plus, c'est une **régression** à corriger en priorité.

| N° | Sprint | Ce que je fais | Ce que je dois voir | Résultat (date, OK / KO) |
|---|---|---|---|---|
| 1 | 1 | J'ouvre la page d'accueil | « ✔ Base de données connectée : 9 produits trouvés » | |
| 2 | 1 | Je clique sur « La carte » | 9 produits, avec leur prix au format 9,00 € | |
| 3 | 2 | Je clique sur « Mentions légales » dans le pied de page | La page des mentions légales s'affiche | |
| 4 | 2 | Je clique sur « Confidentialité » dans le pied de page | La page de politique de confidentialité s'affiche | |
| 5 | 2 | Je clique sur « Conditions de vente » dans le pied de page | La page des CGV s'affiche | |
| 6 | 3 | Sur l'accueil, je clique sur « Commander » puis « Choisir ce restaurant » | La carte s'affiche, le restaurant choisi est mémorisé | |
| 7 | 3 | J'ajoute un plat avec une sauce au panier | La page Panier montre une ligne : produit, sauce, quantité, prix | |
| 8 | 3 | J'ajoute le même plat avec la même sauce | Il n'y a toujours qu'une ligne, la quantité augmente | |
| 9 | 3 | Je compose le panier du scénario République (3 lignes) | Le total affiché est 20,50 € | |
| 10 | 3 | Je clique sur « Retirer » sur la ligne du soda | La ligne disparaît, le total passe à 18,00 € | |
| 11 | 3 | J'essaie d'ajouter un 11e article | Le message « Une commande contient au maximum 10 articles. » s'affiche, le panier ne change pas | |
