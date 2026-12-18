# Reprise

Dernier compte : terminal, le 18/12, commit bb282556 (lot des commentaires terminé).

Mis à jour le 18/12, après le commit bb282556. Réécrit à chaque lot par le skill `lot`.

## Dernier lot terminé : commentaires du code C# en anglais
Tous les commentaires français des `.cs` suivis par git sont passés en anglais, sans toucher au code. Il y a eu 7 sous-lots,
dont le dernier commit est bb282556. Vérifié : `dotnet build` réussi (0 erreur) ; `python tools/selftest.py --mode all` PASS
dans les 3 modes (Minimal 8369 OK, FullFandom 9451 OK, CalamityPlus 8369 OK, 0 échec).
Restent en français, volontairement :
- les noms de sections de `docs/decisions.md` cités entre guillemets (ex. "Débuffs de recharge") ;
- les marqueurs `[validé]` ;
- les chaînes de caractères (messages de l'auto-test, etc.).

Méthode, si un autre passage est utile :
- les scripts `comments.py`, `split.py`, `miss.py` et `acc.py` sont dans le scratchpad du terminal
  `C:\Users\tytym\AppData\Local\Temp\claude\s\857858902368\scratchpad\` (ce dossier peut être vidé) ;
- `acc.py` liste les lignes de commentaire qui contiennent encore un accent.

## À lire pour reprendre
- `wiki/Main/The Void.txt` (section « ==Light== ») et `wiki/Main/Caelus.txt` (ligne 568) : pour le lot suivant proposé
- `Content/Subworlds/TheVoid/VoidRules.cs`, `Content/Subworlds/Caelus/CaelusRules.cs` : règles actuelles des deux dimensions

## Pièges rencontrés
- `Mods.CalamityFandom.hjson` est reformaté par tModLoader : ne pas commiter la copie de travail (passer par le blob).
- Ne pas commiter :
  - `reports/*` ;
  - `Mods.CalamityMod.hjson` ;
  - les `Mods.CalamityFandom.Wiki*.hjson` reformatés.

  Ils étaient modifiés avant ce lot.
- Les avertissements git « LF will be replaced by CRLF » sont sans effet : le dépôt stocke ces `.cs` en LF, comme la copie
  de travail.

## En attente de l'utilisateur
Liste complète : `docs/TESTS.md`, « Décisions en attente ». Les plus récentes :
- Abyssal Flames : deux modes ou Full Fandom ?
- Taming d'Olistene ;
- noms secrets Crab secret / Fanny / Xeroc ;
- Codebreaker des Exo Mechs en Full Fandom ;
- à concevoir ensemble : Void Queen, Five Pebbles, Jelly Monsoon, Umbrus Eclipse, Biomass, Malice et Nightmare Mode ;
- commentaires des scripts Python de `tools/` : les passer aussi en anglais ? (non fait)

## Lot suivant proposé
Ambiance de The Void et de Caelus, décrite par les pages :
- The Void : noir total hors de la lumière directe ;
- Caelus : soleil qui blanchit et Depth Hair Dye avec l'altitude.
