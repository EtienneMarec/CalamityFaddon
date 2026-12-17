---
paths:
  - "WikiData/**"
  - "Balance/**"
  - "Localization/**"
  - "Common/WikiData/**"
  - "Common/Elements/**"
  - "reports/**"
  - "data/**"
  - "tools/gen_*.py"
  - "tools/glossary.json"
  - "tools/stats_decisions.json"
---

# Données appliquées en jeu et rapports

## Données appliquées en jeu

- `Localization/en-US/Mods.CalamityMod.hjson` — textes de Calamity réécrits (généré par `gen_localization.py`
  depuis `tools/glossary.json`, que l'on édite à la main). tModLoader le reformate au chargement : normal.
- `WikiData/stats.json` — stats des infobox (généré par `gen_stats.py`), appliquées par `Common/WikiData/WikiStats.cs`.
  Objets : valeurs absolues. PNJ : ratios wiki/code (garde la montée en difficulté de Calamity). Valeurs identiques à
  Calamity 2.0.1.005 → Full Fandom seulement ; écarts > x5 tranchés avec l'utilisateur dans `tools/stats_decisions.json`
  (sinon Full seulement, « à trancher » dans `reports/stats.md`). Règles : `docs/decisions.md`, section « Stats ».

- `WikiData/recipes.json` — recettes du wiki (généré par `gen_recipes.py`), appliquées par
  `Common/WikiData/WikiRecipes.cs` aux résultats de Calamity, de ce mod et de Terraria (pour Terraria : ajout, ou remplacement si un ingrédient est commun ;
  recettes de base jamais retirées ; Calamity++ garde l'ancienne au cas par cas, `Balance/recipes.json`). Noms résolus
  par leur nom anglais en jeu, puis via les redirections du wiki (`aliases`) et `tools/glossary.json` → `aliases`.
  Recette existante modifiée sur place (conditions conservées), jamais désactivée ; rien n'est fait si un ingrédient
  manque. `reports/recipes.md` (écrit par l'auto-test) liste les changements et les **noms introuvables** : c'est la
  meilleure liste de priorités pour le nouveau contenu (ce qui débloque le plus de recettes).

- `WikiData/elements.json` — éléments des armes et affinités des PNJ (généré par `gen_elements.py`), appliqués par
  `Common/Elements/`. Résolution par nom anglais puis par les redirections du wiki / `glossary.json` → `aliases`.
  Chiffres choisis (le wiki n'en donne pas) : voir `docs/decisions.md`.
- `WikiData/items.json` — matériaux simples du wiki (généré par `gen_items.py` avec leurs sprites dans
  `Assets/WikiItems/` et leurs textes dans `Mods.CalamityFandom.WikiItems.hjson`), instanciés par
  `Content/Items/WikiMaterial.cs` : pas de classe par objet. Comptent comme implémentés dans les rapports.
- `WikiData/loot.json` — butin des infobox de PNJ (généré par `gen_loot.py`), ajouté par
  `Common/WikiData/WikiLoot.cs` (additif, mode normal, conditions en note ignorées). Bilan : `reports/loot_applied.md`.
- `Common/WikiData/WikiNames.cs` — résolution nom du wiki → types de PNJ (à utiliser à partir de PostAddRecipes).
  Même règle pour `WikiRecipes.ResolveItem` (objets) : jamais dans `PostSetupContent`, `ModifyItemLoot` ou `ModifyNPCLoot`
  (renvoie -1) ; là, utiliser `ModContent.TryFind` avec le nom interne.
- `tools/build_data.py` relance tous les générateurs dans l'ordre.

## Rapports (générés, ne pas éditer)

- `reports/README.md` — chiffres globaux et avancement.
- `reports/new_content.md` — tout ce qui n'existe pas dans Calamity, par type, cases cochées si implémenté.
- `reports/stat_drift.md` — objets officiels dont l'infobox diffère des valeurs littérales de `SetDefaults`.
- `reports/renames.md` — objets officiels renommés (détectés par redirection : Murasama → Graydron...).
- `reports/addons.md` — pages attribuées à un addon (`{{Addon|...}}`, `{{fantag|...}}`).
- `data/wiki_index.json` — une entrée par page : `kind`, `status` (`official`/`renamed`/`group`/`new`), `fields`
  de l'infobox, `calamity` (classe + fichier), `drift`, `sprite`, `implemented`.
