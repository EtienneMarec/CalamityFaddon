---
paths:
  - "Content/Legacy/**"
  - "Common/Legacy/**"
  - "legacy_src/**"
  - "tools/legacy_*.py"
  - "tools/old_*.py"
  - "tools/calamity_renames.py"
  - "reports/legacy_risks.md"
---

# Portage du contenu retiré de Calamity (depuis 2.0.1.005)

1. `python tools/legacy_extract.py --list` : candidats (retirés depuis 2.0.1.005 et documentés sur le wiki, puis ceux
   retirés avant 2.0.1.005, extraits de la dernière version mensuelle où ils existaient : `tools/old_tooltips.py` d'abord). Les objets
   seulement **renommés** depuis (historique git, `python tools/calamity_renames.py`) n'y sont pas : ils existent encore
   et reprennent le nom du wiki. Ne jamais porter un objet sans vérifier qu'il n'a pas été renommé.
2. `python tools/legacy_extract.py Classe` : code + textures de 2.0.1.005 dans `legacy_src/Classe/` (ignoré par git,
   jamais compilé) et `PORTAGE.md` (classes référencées : encore dans Calamity → réutiliser, retirées → porter aussi).
<!-- REUSE-IgnoreStart -->
3. Porter dans `Content/Legacy/` (même arborescence que Calamity) ; en tête de chaque fichier :
   `// Adapted from Calamity Mod 2.0.1.005, © Azafure, LLC — https://github.com/CalamityTeam/CalamityModPublic`
   puis `// SPDX-FileCopyrightText: Azafure, LLC`, `// SPDX-FileCopyrightText: 2026 Etienne Marec (adaptation)`,
   `// SPDX-License-Identifier: LicenseRef-Calamity` (exigé par la licence ; les sprites restent propriété d'Azafure,
   voir `LICENSE.md`).
<!-- REUSE-IgnoreEnd -->
4. API à moderniser : `DisplayName/Tooltip.SetDefault` → hjson (le nom anglais exact du wiki, indispensable pour la
   résolution par nom) ; `SacrificeTotal` → `Item.ResearchUnlockCount` ; `OnHitNPC(NPC, NPC.HitInfo, int)` ;
   `OnHitPvp` → `OnHitPlayer(Player, Player.HurtInfo)` ; `Kill` → `OnKill` ; membres `internal` de Calamity
   (`RogueDamageClass.Instance`...) → `ModContent.GetInstance<T>()` ; prix privés → `Item.sellPrice` du wiki.
5. Valeurs du wiki là où elles diffèrent du vieux code ; **pas d'`AddRecipes`** si le wiki a une recette (WikiRecipes
   s'en charge), pas d'éléments en dur (système d'éléments). `/// Wiki: Page.txt` sur la classe principale.
6. Ajouter un contrôle à l'auto-test si le contenu sert ailleurs (recette, butin). Exemple complet : Night's Gaze.
7. Tests en jeu : une ligne « Lot du ... : noms » (collable dans `/wikigive`, moins de ~120 caractères : le chat de
   Terraria coupe au-delà ; plusieurs lignes sinon ; `/wikispawn` pour les PNJ, `/wikievent` pour les événements) dans la
   passe en cours de `docs/TESTS.md`, avec la description
   attendue. **Un objet n'est testé qu'une fois** : relancer `legacy_risks.py` et, s'il est à risque ou si son
   comportement suit la page plutôt que le vieux code, l'écrire dans la description de cette même ligne (plus de
   seconde liste « à tester en détail », règle du 03/12). Une fois validée, la description part dans la « Référence »
   de `docs/TESTS_VALIDES.md`.
