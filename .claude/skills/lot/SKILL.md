---
name: lot
description: Commence, termine ou reprend un lot de travail du mod en tenant docs/REPRISE.md à jour, pour qu'une seule longue conversation survive aux compactages. À utiliser au début et à la fin de chaque lot (boss, dimension, série d'objets, passe de corrections), après un compactage, ou quand l'utilisateur demande où on en est.
argument-hint: "[début <sujet> | fin | reprise]"
---

# Lot

La conversation est compactée régulièrement : seul ce qui est écrit dans le dépôt survit à coup sûr. `docs/REPRISE.md` est
l'état courant, **réécrit en entier** à chaque fois (jamais un journal : l'historique est dans git).

Sans argument : `fin` si un lot est en cours, sinon `reprise`.

## Début

1. Choisir un lot qui tient en une passe (un boss, une dimension, une dizaine d'objets). Plus gros : le découper.
2. Écrire `docs/REPRISE.md` (modèle plus bas) **avant de coder** : un compactage peut tomber au milieu du lot.
3. Ne lire que ce qui sert à ce lot. Grosses recherches : sortie limitée (`grep -l`, `head`, plages de lignes).

Au cours d'un long lot, mettre à jour « Fait » et « Reste » à chaque étape importante.

## Fin

1. Vérifier : compilation, puis `python tools/selftest.py` si le jeu est fermé. Noter tel quel ce qui échoue ou n'a pas
   été lancé.
2. Ranger ce qui doit durer, là où le projet le range déjà :
   - choix hors wiki → `docs/decisions.md` (**[validé]** / **[choix]** / **[technique]**) ;
   - tests en jeu → `docs/TESTS.md`, nouvelle section numérotée ;
   - avancement, idées, décisions en attente → `docs/ROADMAP.md`.
3. Réécrire `docs/REPRISE.md` : lot terminé en une ligne, lot suivant proposé. Ce fichier est personnel : il reste
   hors de git (`.git/info/exclude`), ne jamais l'ajouter à un commit.
4. Commiter les seuls fichiers du lot, en ajoutant chaque chemin par son nom (d'autres modifications peuvent être en
   cours). Message en anglais, sans attribution à Claude. Ne pas pousser.
5. Continuer selon la demande de l'utilisateur :
   - **il a dit de continuer sans s'arrêter** : passer tout de suite au « Début » du lot suivant, sans rien lui demander ;
   - **sinon** : résumer le lot en quelques lignes et terminer par cette ligne à coller, complétée :
     `/compact garde le lot suivant (<sujet>) et les décisions en attente ; le reste est dans docs/REPRISE.md`

Claude ne peut pas lancer `/compact` lui-même : ne jamais dire que c'est fait. Sans cette commande, le compactage
automatique s'en charge plus tard.

## Reprise

1. Lire `docs/REPRISE.md`, puis `git log --oneline -10` et `git status --short`. Si le fichier contredit git, git a raison.
2. Ne lire que les fichiers cités dans « À lire ».
3. Dire en une phrase où on en est, puis continuer.

Pour retrouver une information ancienne, dans cet ordre : `docs/decisions.md` (`grep`), `git log --grep` ou `git log -S`,
et seulement ensuite les anciens échanges.

## Modèle de `docs/REPRISE.md` (60 lignes au plus)

```markdown
# Reprise

Mis à jour le JJ/MM, commit <hash court>. Réécrit à chaque lot par le skill `lot`.

## Lot en cours : <sujet>
But : <résultat attendu, en une ou deux phrases>
- Fait : ...
- Reste : ...

## À lire pour reprendre
- `chemin/du/fichier` : pourquoi (avec la section ou les lignes si le fichier est long)

## Pièges rencontrés
- <ce qui a fait perdre du temps et n'est écrit nulle part ailleurs>

## En attente de l'utilisateur
- <question ou décision, avec le renvoi vers docs/>

## Lot suivant proposé
<sujet> : pourquoi maintenant
```

Pas de copie de ce qui est déjà dans `decisions.md`, `TESTS.md` ou `ROADMAP.md` : un renvoi suffit.
