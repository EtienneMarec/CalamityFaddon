# Reprise

Mis à jour le 17/12, après le commit 0bdc6ee. Réécrit à chaque lot par le skill `lot`.

## Lot terminé : ajouts de la nuit du 14/12
Dix ajouts (Mechanical Horde, Dragon's Aerie, Olistene, sanctuaires...) : `docs/TESTS.md`, sections 220 à 229.
- Fait : codés, notés dans `docs/decisions.md`, commités ; wiki en ligne à jour (0 page, 0 fichier à envoyer).
- Vérifié le 17/12 : compilation sans erreur, auto-test PASS dans les trois modes (8369 / 9451 / 8369 contrôles).
- Reste : **rien n'a été testé en jeu** (sections 220 à 229, et la section 1 : retour Taming du 13/12).

## À lire pour reprendre
- `docs/decisions.md`, sections « The Void (12/12 » et « Caelus (12/12 » (`grep -n "^### "`) : ce qui est fait et ce qui manque
- `wiki/Main/The Void.txt`, « ==Light== » (ligne 53) ; `wiki/Main/Caelus.txt`, ligne 568 (altitude, soleil, cheveux)
- `Content/Subworlds/TheVoid/VoidRules.cs` et `Content/Subworlds/Caelus/CaelusRules.cs` : règles des deux dimensions

## Pièges rencontrés
- `Mods.CalamityFandom.hjson` est reformaté par tModLoader : ne pas commiter la copie de travail. Insérer la clé aussi
  dans une copie de `git show HEAD:...`, puis `git hash-object -w` et `git update-index --cacheinfo`.
- Ne pas commiter non plus `reports/*`, `Mods.CalamityMod.hjson` ni les `Mods.CalamityFandom.Wiki*.hjson` reformatés.
- Un plantage au chargement pendant l'auto-test désactive le mod dans `Mods/enabled.json` : l'y remettre.
- Serveur de l'auto-test : `Main.player[0]` n'a pas de ModPlayers (créer un `new Player`), et les textures ne sont pas
  chargées (`Mod.FileExists("....rawimg")`, pas `HasAsset`).
- `selftest.py --mode all | tail` cache le premier mode et le code de sortie : écrire la sortie dans un fichier.

## En attente de l'utilisateur
Liste complète : `docs/TESTS.md`, « Décisions en attente ». Les plus récentes :
- Abyssal Flames de Supreme Calamitas : deux modes (fait) ou Full Fandom seulement ?
- Taming d'Olistene : 45 s dans une maison fermée de Caelus (fait), d'accord ?
- Noms secrets Crab secret, Fanny, Xeroc : rien de fait.
- Exo Mechs : Codebreaker coupé en Full Fandom ? (les objets d'invocation en dépendent)
- À concevoir ensemble : Void Queen, Five Pebbles, Jelly Monsoon, Umbrus Eclipse, les Biomass, Malice et Nightmare Mode.

## Lot suivant proposé
Ambiance de The Void et de Caelus (noir total hors de la lumière directe ; soleil qui blanchit et Depth Hair Dye avec
l'altitude) : tout est décrit par les pages, sans décision à prendre, et les deux dimensions sont encore à tester en jeu.
