# Reprise

Dernier compte : desktop, le 18/12, lot « Housing de Caelus » terminé et commité.

Mis à jour le 18/12. Réécrit à chaque lot par le skill `lot`.

## Dernier lot terminé : Housing de Caelus (desktop, 18/12)
- `Content/Subworlds/Caelus/CaelusHousing.cs` : au-dessus de 7,5 %, torches ordinaires, lampes, lanternes et bougies posées
  n'éclairent que dans une pièce fermée et murée ; lit et point de réapparition : vanilla, rien à coder.
- Détails : `docs/decisions.md`, section Caelus (Housing) ; tests en jeu : `docs/TESTS.md` section 231.
- Vérifié : `dotnet build` réussi (0 erreur, 0 avertissement) ; `python tools/selftest.py --mode all` PASS dans les
  3 modes (Minimal 8378 OK, FullFandom 9460 OK, CalamityPlus 8378 OK, 0 échec).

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
- Liste complète : `docs/TESTS.md`, « Décisions en attente ». Plus récentes : Housing de Caelus (lumières sous 7,5 %), Abyssal Flames (deux modes ?), Taming
  d'Olistene, noms secrets Crab secret / Fanny / Xeroc, Codebreaker des Exo Mechs en Full Fandom ; à concevoir ensemble :
  Void Queen, Five Pebbles, Jelly Monsoon, Umbrus Eclipse, Biomass, Malice et Nightmare Mode ; commentaires Python de
  `tools/` en anglais ?

## Lot suivant proposé
Caelus, planétoïdes de Pitchblende et Primordial Ore (`wiki/Main/Caelus.txt`, section Structures) : derniers éléments de
génération de Caelus (`Content/Subworlds/Caelus/Caelus.cs`, CaelusGen) ; vérifier d'abord que les deux minerais existent.
