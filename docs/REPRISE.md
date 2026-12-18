# Reprise

Dernier compte : terminal, le 18/12, lot « ambiance de The Void et de Caelus » terminé et commité.

Mis à jour le 18/12. Réécrit à chaque lot par le skill `lot`.

## Dernier lot terminé : ambiance de The Void et de Caelus
- The Void (`Content/Subworlds/TheVoid/VoidLighting.cs`) : la lumière éclaire la face d'un bloc puis s'arrête, Night Owl
  annulé ; limite : Retro/Trippy laissent passer la lumière.
- Caelus (`Content/Subworlds/Caelus/CaelusAmbience.cs`) : soleil vanilla → « Caelus Sun » de 0 à 7,5 % d'altitude ; Depth
  Hair Dye noire au-dessus de 7,5 %.
- Détails et choix : `docs/decisions.md`, sections The Void et Caelus (12/12). Tests en jeu : `docs/TESTS.md` section 230.
- Vérifié : `dotnet build` réussi (0 erreur) ; `python tools/selftest.py --mode all` PASS dans les 3 modes (Minimal 8374 OK,
  FullFandom 9456 OK, CalamityPlus 8374 OK, 0 échec).

## À lire pour reprendre
- `docs/ROADMAP.md`, « Dimensions et événements » : restes de The Void, Caelus, Exosphere, Dragon's Aerie.

## Pièges rencontrés
- `ModSystem.ModifyLightingBrightness` ne donne qu'une échelle commune à l'air et aux blocs ; l'atténuation propre aux blocs
  passe par `Player.solidLightDecay` (ancien moteur Retro/Trippy : non).
- Auto-test : le serveur ne charge pas les images, `ModContent.HasAsset` y est faux ; tester `Mod.FileExists("...rawimg")`.
- `selftest.py` plante à l'affichage d'une flèche sans `PYTHONIOENCODING=utf-8` (console cp1252).
- `docs/*.md` : la copie de travail est en CRLF, le dépôt en LF. Un script qui remplace du texte multiligne doit
  essayer les deux fins de ligne.
- Ne pas commiter `reports/*`, `Mods.CalamityMod.hjson`, les `Mods.CalamityFandom*.hjson` reformatés (modifiés avant).

## En attente de l'utilisateur
- Ce lot : ambiance identique dans les deux modes ([choix], à valider), cheveux noirs RVB 25 ([choix]).
- Liste complète : `docs/TESTS.md`, « Décisions en attente ». Plus récentes : Abyssal Flames (deux modes ?), Taming
  d'Olistene, noms secrets Crab secret / Fanny / Xeroc, Codebreaker des Exo Mechs en Full Fandom ; à concevoir ensemble :
  Void Queen, Five Pebbles, Jelly Monsoon, Umbrus Eclipse, Biomass, Malice et Nightmare Mode ; commentaires Python de
  `tools/` en anglais ?

## Lot suivant proposé
Caelus, « Housing » (`wiki/Main/Caelus.txt` l. 511) : torches, lampes, lanternes et bougies ne marchent que dans une maison
respirable ; on peut y dormir et y fixer son point de réapparition. Il complète l'ambiance de Caelus.
