# Reprise

Mis à jour le 18/12, après le commit dafdae8. Réécrit à chaque lot par le skill `lot`.

## Lot en cours : commentaires du code C# en anglais
But : traduire en anglais tous les commentaires français des `.cs` suivis par git (~13 200 lignes, 520 fichiers), sans
toucher au code. Trop gros pour une passe : découpé en sous-lots, un commit chacun.
1. Outils et marqueurs (`Wiki :` → `Wiki:`, `Adapté de Calamity Mod` → `Adapted from Calamity Mod`, regex des outils,
   règle de `CLAUDE.md` et `.claude/rules/portage.md`) + tout `Common/` (~2 500 lignes) + `CalamityFandom.cs`.
2. `Content/Items/Weapons` ; 3. le reste de `Content/Items` (~4 500 lignes pour les deux).
4. `Content/NPCs` (~2 800). 5. `Content/Legacy` (~2 550, seuls les commentaires français : ceux de Calamity sont déjà
   en anglais). 6. Le reste de `Content/` (~900) et `tools/chess_puzzles`.
7. Passe finale : liste des restes non détectés (`miss.py`, ~150 lignes courtes : « approche », « poursuite »...).
- Fait : sous-lot 1 (marqueurs, outils, `Common/`, `CalamityFandom.cs`, `tools/chess_puzzles`) : build OK, auto-test
  PASS dans les 3 modes, 1 541 pages toujours cochées. Sous-lot 2 (`Content/Items/Weapons`, 73 fichiers) : build OK.
  Sous-lot 3 (reste de `Content/Items`) : build OK.
  Sous-lot 4 (`Content/NPCs`) : build OK.
- Reste : sous-lots 5 à 7.

## Méthode
- Script `comments.py` du scratchpad (session) : `stats`, `extract <préfixe> <fichier>` (blocs `@@ chemin:début-fin`),
  `apply <fichier>` (vérifie que le bloc d'origine n'a pas bougé et que la partie code des lignes est identique).
  S'il a disparu (scratchpad vidé) : le réécrire, c'est ~150 lignes ; détection = accents, guillemets « », espace avant
  `:`/`;`, mots français courants.
- Traduire bloc par bloc dans un fichier de même format, puis `apply`, puis `dotnet build`.
- Citations du wiki entre « » : guillemets droits `"..."` ; « PV » → HP ; dates « 12/12 » gardées telles quelles.
- Ne pas traduire les chaînes de caractères (messages de l'auto-test, etc.) : hors lot.

## À lire pour reprendre
- `tools/wiki_index.py` (`load_implemented`), `tools/gen_sprites.py:252`, `tools/legacy_risks.py:36-38`,
  `tools/miraheze_banner.py:175`, `tools/miraheze_export.py:708` : lecteurs des marqueurs en commentaire

## Pièges rencontrés
- `Mods.CalamityFandom.hjson` est reformaté par tModLoader : ne pas commiter la copie de travail (passer par le blob).
- Ne pas commiter `reports/*`, `Mods.CalamityMod.hjson` ni les `Mods.CalamityFandom.Wiki*.hjson` reformatés.

## En attente de l'utilisateur
Liste complète : `docs/TESTS.md`, « Décisions en attente ». Les plus récentes : Abyssal Flames (deux modes ou Full
Fandom ?), Taming d'Olistene, noms secrets Crab secret / Fanny / Xeroc, Codebreaker des Exo Mechs en Full Fandom, et à
concevoir ensemble : Void Queen, Five Pebbles, Jelly Monsoon, Umbrus Eclipse, Biomass, Malice et Nightmare Mode.
- Commentaires des scripts Python de `tools/` : aussi à passer en anglais ? (non prévu dans ce lot)

## Lot suivant proposé
Ambiance de The Void et de Caelus (noir total hors de la lumière directe ; soleil qui blanchit et Depth Hair Dye avec
l'altitude) : décrit par les pages (`wiki/Main/The Void.txt` « ==Light== », `wiki/Main/Caelus.txt` ligne 568).
