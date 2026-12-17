---
paths:
  - "**/*.cs"
  - "REUSE.toml"
  - "LICENSE.md"
  - "LICENSES/**"
---

# Code C# : licences, valeurs du wiki, accès à Calamity

<!-- REUSE-IgnoreStart -->
- **Licences** (`LICENSE.md`, `REUSE.toml`, `LICENSES/`) : notre code est en GPL v3 ou ultérieure par défaut, sans
  en-tête. Tout code repris d'un autre projet garde sa licence et son copyright dans un en-tête SPDX. Exemples :
  `SPDX-License-Identifier: GPL-3.0-or-later` (Calamity Hunt, Everquartz' Adventure), `MIT` (Cataclysm, Infernum,
  Fargo's Souls), `LicenseRef-Calamity` (Calamity). Jamais de code de CalRemix ni de Wrath of the Gods (sans licence) :
  inspiration seulement. Nouveau dossier de contenu tiers : l'ajouter à `REUSE.toml`. Licence pas encore dans
  `LICENSES/` (MIT au premier code repris) : `python -m reuse download MIT`. Vérifier : `python -m reuse lint`.
<!-- REUSE-IgnoreEnd -->
- Valeurs du wiki → code :
  - `use` = `useAnimation` (souvent `useTime` aussi) ;
  - `sell = {{value|platine|or|argent|cuivre}}` → `Item.sellPrice(...)` ;
  - `rare` : 12 Turquoise, 13 PureGreen, 14 CosmicPurple, 15 BurnishedAuric, 16 HotPink, 17 CalamityRed
    (`CalamityMod.Rarities`, prix d'achat : `CalamityGlobalItem.Rarity<N>BuyPrice`) ;
  - `{{dv|normal|expert|rev|death}}` : valeurs par difficulté.
- Membres `internal` de Calamity (ex. `TrueMeleeDamageClass.Instance`) : passer par `ModContent.GetInstance<T>()`.
  Si l'accès devient trop pénible, ajouter Krafs.Publicizer sur `CalamityMod` (comme Calamity le fait pour tModLoader).
- `stat_drift.md` mélange vandalisme et **stats simplement périmées** (le wiki date de Calamity ~2.0.x) ; les
  valeurs calculées (`LifeMaxNERB`, multiplicateurs) ne sont pas détectées. Vérifier avant d'appliquer.
