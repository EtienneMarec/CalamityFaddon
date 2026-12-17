# Travailler par lots avec Claude

Mémo pour utiliser le skill `/lot` au quotidien. Le but : garder une seule grande conversation sans que Claude relise
tout l'historique à chaque action. L'état du travail est écrit dans `docs/REPRISE.md`, que Claude relit après chaque
compactage.

## Au quotidien

| Moment | À taper |
|---|---|
| Commencer un sujet | `/lot début <sujet>` |
| Savoir où on en est | `/lot reprise` |
| Pendant le lot | les demandes habituelles |
| Lot fini | `/lot fin`, puis coller la ligne `/compact` donnée par Claude |
| Pause de plus d'une heure | pareil, même si le lot n'est pas terminé |

Un lot = un seul sujet : un boss, une dimension ou une dizaine d'objets. Pour changer de sujet, faire d'abord `/lot fin`.

## Laisser Claude travailler seul

> Enchaîne les lots avec le skill lot tant que je ne dis pas stop.

Claude met `docs/REPRISE.md` à jour entre chaque lot, et le compactage automatique se déclenche tout seul.

## Laisser Claude travailler une nuit

Taper `/nuit jusqu'à 8h`, avec un thème si besoin (`/nuit jusqu'à 8h, surtout le wiki`). Avant d'aller dormir :

1. Attendre la fin des contrôles de départ (quelques minutes) et répondre s'il y a une question.
2. Laisser le PC branché, écran ouvert, application Claude ouverte, et Terraria fermé.
3. Laisser la session en mode Auto, sinon une demande d'autorisation bloque tout.

Claude ouvre Chrome lui-même s'il est fermé. Après une limite de 5 h, l'application reprend seule (trois fois de suite au
plus). Il s'arrête quand 90 % de la limite de la semaine est atteint. Le matin, lire `docs/nuits/<date>.md` ; pour arrêter
plus tôt, taper `/nuit fin`.

## Réglages

- Compactage automatique vers 200 000 tokens : `/autocompact 200k` (à refaire si on change de modèle).
- Toujours ouvrir Claude dans `CalamityFandom`, pas dans `ModSources` : la mémoire n'est pas la même.
- Opus pour les boss, les dimensions et les bugs difficiles ; Sonnet pour les textes, les recettes, les tests et le wiki.

## Où va quoi

| Fichier | Contenu |
|---|---|
| `docs/REPRISE.md` | l'état du moment, réécrit à chaque lot (ne pas y garder d'historique) |
| `docs/ROADMAP.md` | l'avancement et les idées |
| `docs/TESTS.md` | ce qui reste à tester en jeu, et les décisions en attente |
| `docs/decisions.md` | les choix qui ne viennent pas du wiki |
| `docs/nuits/` | un compte rendu par nuit de travail |
| `.claude/skills/lot/` et `.claude/skills/nuit/` | les skills eux-mêmes, à modifier pour changer la méthode |

## En cas de problème

- **Claude oublie le skill** : taper `/lot fin` soi-même.
- **`/lot` n'apparaît pas** : redémarrer l'application.
- **Claude semble perdu après un compactage** : `/lot reprise`.
