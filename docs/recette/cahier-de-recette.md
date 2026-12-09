# Cahier de recette

> Un **test de recette** se fait à la main, dans le navigateur, comme le ferait un client.
> On écrit à l'avance ce qu'on fait et ce qu'on doit voir, puis on note le résultat.
> À compléter à chaque sprint : on ajoute des lignes, on ne supprime jamais les anciennes.
> Avant chaque fin de sprint, on **rejoue tous les tests** : si un test qui passait ne passe
> plus, c'est une **régression** à corriger en priorité.

| N° | Sprint | Ce que je fais | Ce que je dois voir | Résultat (date, OK / KO) |
|---|---|---|---|---|
| 1 | 1 | J'ouvre la page d'accueil | « ✔ Base de données connectée : 9 produits trouvés » | 09/12/2026, OK |
| 2 | 1 | Je clique sur « La carte » | 9 produits, avec leur prix au format 9,00 € | 09/12/2026, OK |
| 3 | 2 | Je clique sur « Mentions légales » dans le pied de page | La page des mentions légales s'affiche | 09/12/2026, OK |
| 4 | 2 | Je clique sur « Confidentialité » dans le pied de page | La page de politique de confidentialité s'affiche | 09/12/2026, OK |
| 5 | 2 | Je clique sur « Conditions de vente » dans le pied de page | La page des CGV s'affiche | 09/12/2026, OK |
| 6 | 3 | Sur l'accueil, je clique sur « Commander », puis je choisis le restaurant Tasty Crousty République | La carte s'affiche, le restaurant choisi est mémorisé | 09/12/2026, OK |
| 7 | 3 | (Panier vide) J'ajoute 1 crousty classique avec une sauce | La page Panier montre 1 ligne : produit, sauce, quantité 1, prix 9,00 € | 09/12/2026, OK |
| 8 | 3 | J'ajoute encore 1 crousty classique avec la même sauce | Il n'y a toujours qu'une ligne, la quantité passe à 2 | 09/12/2026, OK |
| 9 | 3 | (Panier vide, restaurant République) J'ajoute 2 crousty classiques avec 2 sauces différentes, puis 1 soda | Le panier a 3 lignes, le total est 20,50 € | 09/12/2026, OK |
| 10 | 3 | Je clique sur « Retirer » sur la ligne du soda | La ligne disparaît, il reste 2 lignes, le total passe à 18,00 € | 09/12/2026, OK |
| 11 | 3 | Avec 10 articles dans le panier, j'essaie d'en ajouter un 11e | Le message « Une commande contient au maximum 10 articles. » s'affiche, le panier ne change pas | 09/12/2026, OK |

> Tests rejoués le 09/12/2026 sur la version `main` (site lancé en local, navigateur Chrome) : les 11 tests sont OK, aucune régression.
>
> Astuce : le panier est gardé dans la session. Pour repartir d'un panier vide, ouvrez le site dans une fenêtre de navigation privée.
