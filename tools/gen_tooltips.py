"""Infobulles du wiki pour les objets de Calamity dont seul le texte diffère -> WikiData/tooltips.json (Full Fandom).

La liste PAGES est choisie à la main d'après reports/tooltips.md (tools/check_tooltips.py) : l'objet fait déjà ce que dit la page.
Un objet qui fonctionne autrement n'y va pas : il faut d'abord refaire son fonctionnement (Common/Legacy/FullFandom*.cs).

Usage : python tools/gen_tooltips.py   (après wiki_index.py)
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from gen_items import clean_text  # noqa: E402
from wiki_index import ROOT, pick_mode  # noqa: E402

PAGES = [
    # Objets inventés (Common/Legacy/FullFandomInventions2.cs)
    "Disgusting Meat", "Wulfrum Lure", "Wulfrum Treasure Pinger", "Chaotic Fish", "Abyss Shell Fossil",
    # Armes refaites le 23/12 (Common/Legacy/FullFandomOldWeapons.cs)
    "Eradicator", "Frequency Manipulator", "Gauss Rifle", "Heavy Laser Rifle", "Matter Modulator", "Taser", "Deep Sea Dumbbell",
    "Death's Ascension",
    # FullFandomOldWeapons2.cs
    "Terra Arrow", "Terra Bullet", "Icy Bullet", "The Maelstrom", "Heavenly Gale", "Stream Gouge", "Subsuming Vortex",
    # Phrases d'ambiance
    "Yharon Soul Fragment", "Blood Bath", "The Dance of Light", "Yharim's Crystal", "Phosphorescent Gauntlet", "Storm Ruler",
    "Halibut Cannon", "Auric Ore", "Cosmilite Bar", "Essence of Chaos", "Rock", "Celestial Onion",
    # Invocations
    "Charred Idol", "Desert Medallion", "Overloaded Sludge", "Abombination", "Jungle Dragon Egg", "Martian Distress Beacon", "Cryo Key",
    "Portabulb", "Rune of Kos", "Gaze of Crysthamyr", "Tundra Leash",
    # Stations et matériaux
    "Ancient Altar", "Botanic Planter", "Effulgent Manipulator", "Eutrophic Shelf", "Monolith Amalgam", "Static Refiner", "Titan Heart",
    # Améliorations permanentes et potions
    "Dragonfruit", "Miracle Fruit", "Hemagrape", "Sambucus Fruit", "Aureus Cell",
    # Armes
    "Pole Warper", "Arctic Bear Paw", "Mad Alchemist's Cocktail Glove", "Phoenix Flame Barrage", "The Prince", "Vivid Clarity",
    "Brimlance", "Brimstone Sword", "Bladedge Railbow", "Goobow", "Onyx Chain Blaster", "Shellshooter", "Celestus",
    "Epidemic Shredder", "Jaws of Oblivion", "Time Bolt", "Cryogenic Staff", "Eye of Night", "Guidelight of Oblivion", "Aestheticus",
    # Refaits par FullFandomAlcohols.cs
    "Baguette",
    # Refaits par FullFandomAccessories.cs
    "Abyssal Amulet", "Lumenous Amulet", "Blazing Core", "Bloody Worm Scarf", "Core of the Blood God", "Corrupt Flask", "Crimson Flask",
    "Deadshot Brooch", "Eldritch Soul Artifact", "Elemental Quiver", "Godly Soul Artifact", "Raider's Talisman", "Vampiric Talisman",
    "Rotten Dogtooth", "Spectral Veil", "Ursa Sergeant", "Void of Extinction", "Yharim's Insignia", "Dark God's Sheath", "Grand Gelatin",
    "Gravistar Sabaton", "Astral Arcanum", "Sand Shark Tooth Necklace", "Reaper Tooth Necklace",
    # Refaits par FullFandomCoverings.cs
    "Aero Stone", "Alluring Bait", "Ambrosial Ampoule", "Ancient Fossil", "Angel Treads", "Archaic Powder", "Badge of Bravery",
    "Bloodstained Glove", "Bloody Worm Tooth", "Coin of Deceit", "Craw Carapace", "Crown Jewel", "Deep Diver", "Ethereal Talisman",
    "Frost Barrier", "Frost Flare", "Giant Tortoise Shell", "Glove of Recklessness", "Harpy Ring", "Honey Dew", "Ink Bomb", "Iron Boots",
    "Life Jelly", "Living Dew", "Mana Polarizer", "Mirage Mirror", "Necklace of Vexation", "Nucleogenesis", "Ocean Crest", "Ornate Shield",
    "Radiant Ooze", "Rotten Brain", "Ruin Medallion", "Sand Cloak", "Sigil of Calamitas", "Spelunker's Amulet", "Statis' Blessing",
    "Statis' Curse", "Statis' Ninja Belt", "Statis' Void Sash", "Toxic Heart", "Trinket of Chi", "Vital Jelly", "Voltaic Jelly", "Affliction",
    # Refaits par ReworkedCoverings.cs
    "Abaddon", "Bloodflare Core", "Giant Pearl", "Bloom Stone", "Chaos Stone",
    "Corrosive Spine", "Feather Crown", "Fungal Symbiote", "Luxor's Gift", "Moonstone Crown",
    # Refaits par FullFandomSmallItems.cs, ou même effet dit autrement
    "Altar of the Accursed", "Anti-Cyst Ointment", "Anti-Tumor Ointment", "Bleach Ball", "Broken Water Filter", "Sirenproof Earmuffs",
    "Voodoo Demon Voodoo Doll", "Arcturus Astroidean", "Arid Artifact", "Astral Injection", "Bloodfin", "Bounding Potion", "Brimrose",
    "Calcium Potion", "Comet Shard", "Corruption Effigy", "Crimson Effigy", "Ectoheart", "Electrolyte Gel Pack", "Ethereal Core",
    "Folly Feed", "Grax", "Greatbay Pickaxe", "Heron Rod", "Infernal Blood", "Mushroom Plasma Root", "Navy Fishing Rod",
    "Normality Relocator", "Phantom Heart", "Photosynthesis Potion", "Red Lightning Container", "Relic of Convergence",
    "Resilient Candle", "Rusted Jingle Bell", "Shadow Potion", "Slurper Pole", "Soaring Potion", "Spiteful Candle", "Starlight Fuel Cell",
    "Thief's Dime", "Verstaltite Fishing Rod", "Vigorous Candle", "Weightless Candle",
    # Refaits par FullFandomOldShots.cs
    "Acid Round", "Verium Bullet", "Napalm Arrow", "Terra Disk", "Terra Ray", "Tome of Fates", "Old Lord Oathsword", "Minigun",
    "Metal Monstrosity", "Caustic Edge", "Bouncing Eyeball", "Illustrious Knives", "The Hive",
    # Armes et invocations qui font déjà ce que dit la page
    "Onyxia", "Azathoth", "Eye of the Storm", "Elemental Axe", "Godspawn Helix Staff", "Terra Lance", "Rare Elemental in a Bottle",
    "Staff of the Mechworm", "Oracle Headphones",
    # Accessoires qui font déjà ce que dit la page
    "Nuclear Rod", "Star-Tainted Generator", "Shield of the Ocean", "Depths Charm", "The Bee", "Unstable Granite Core", "Starbuster Core",
    "Laudanum",
    # Objets refaits en Full Fandom (Common/Legacy/FullFandomOldWeapons3.cs)
    "Flesh Totem", "Eye of Desolation", "Necroplasmic Beacon", "Caustic Tear", "Profaned Shard", "Astral Chunk", "Dragoon Drizzlefish",
    "Anechoic Plating", "Chromatic Orb", "Enchanted Butterfly", "Little Light", "Radiating Crystal", "Fish of Eleum", "Sunbeam Fish",
    "Rose Stone", "Cosmic Plushie", "Delicious Meat",
    # PageControls.cs, FullFandomLegacyWeapons.cs
    "Crystyl Crusher", "Exo Box", "Hadal Stew", "Galileo Gladius", "Spore Knife", "Submarine Shocker", "The Oracle", "Graydron", "The Community",
    "Exoblade", "Rusty Beacon Prototype", "Star Swallower Containment Unit", "Mutated Truffle", "Wulfrum Digging Turtle",
    "Cosmolight", "Celestial Jewel",
    # Ailes (Common/Legacy/FullFandomWings.cs)
    "Aureate Booster", "Drew's Wings", "Elysian Wings", "Exodus Wings", "Hadal Mantle", "Silva Wings", "Soul of Cryogen", "Starlight Wings",
    "Tarragon Wings",
    # Invocations (Common/Legacy/FullFandomOldSummons.cs)
    "Infected Remote", "Sun God Staff", "Slime Puppet Staff", "Cadaverous Carrion", "Temporal Umbrella",
    # Armes de Spy (Common/Legacy/FullFandomRogueWeapons.cs)
    "Adamantite Throwing Axe", "Ballistic Poison Bomb", "Bloodsoaked Crasher", "Burning Strife", "Cosmic Kunai", "Cursed Dagger",
    "Fantasy Talisman", "Fishbone Boomerang", "Frostcrush Valari", "Frosty Flare", "Gel Dart", "Gilded Dagger", "Gleaming Dagger",
    "God's Paranoia", "Hardened Honeycomb", "Heavenfallen Stardisk", "Ice Star", "Ichor Spear", "Infernal Kris", "Iron Francisca",
    "Lead Tomahawk", "Kylie", "Leviathan Teeth", "Lionfish", "Refraction Rotor", "Scourge of the Seas", "Shinobi Blade", "Snap Clam",
    "Spear of Paleolith", "Terror Talons", "Urchin Stinger",
    # Armes de Spy qui font déjà ce que dit la page
    "Defective Sphere", "Sand Dollar", "Stellar Knife", "Throwing Brick", "Totality Breakers", "Turbulance", "Web Ball", "Sacrifice",
    "Mythril Knife", "Grave Grimreaver", "Tarragon Throwing Dart", "Utensil Poker", "Sludge Splotch",
    # Armes à distance (Common/Legacy/FullFandomRangedWeapons.cs et FullFandomRangedWeapons2.cs)
    "Ace's High", "Angelic Shotgun", "Anti-materiel Rifle", "Arbalest", "Arterial Assault", "Astreal Defeat", "Barracuda Gun",
    "Blissful Bombardier", "Blood Boiler", "Chicken Cannon", "Condemnation", "Crackshot Colt", "Eternal Blizzard",
    "Flarewing Bow", "Flurrystorm Cannon", "Halley's Inferno", "Infinity", "Magnomaly Cannon", "Megalodon", "Mineral Mortar",
    "Norfleet", "Opal Striker", "P90", "Pristine Annihilation", "Realm Ravager", "Rubico Prime", "SDFMG", "Scorched Earth",
    "Scorpio", "Septic Skewer", "Shredder", "Slag Magnum", "Soma Prime", "Spectralstorm Cannon", "Starfleet", "Telluric Glare",
    "The Storm", "Titanium Railgun", "Tyranny's End", "Ultima", "Universal Genesis", "Voidragon",
    # Armes de mêlée (Common/Legacy/FullFandomMeleeWeapons.cs et FullFandomMeleeWeapons2.cs)
    "Astral Pike", "Avalanche", "Baleful Harvester", "Ball O' Fugu", "Bladecrest Oathsword", "Darklight Greatsword",
    "Dragon Rage", "Empyrean Knives", "Entropic Claymore", "Forsaken Saber", "Gelitic Blade", "Grand Dad",
    "Holy Collider", "Monstrous Knives", "Prismatic Breaker", "Pwnagehammer", "Rem's Revenge", "Roxcalibur",
    "Seeking Scorcher", "Stellar Contempt", "Terratomere", "The Last Mourning", "Triactis' True Paladinian Mage-Hammer of Might", "True Caustic Edge", "Urchin Mace",
    # Mêlée : font déjà ce que dit la page (Common/Legacy/FullFandomYoyoShots.cs pour les pourcentages)
    "Air Spinner", "Aorta", "Clam Crusher", "Cosmic Discharge", "Earthen Pike", "Fault Line", "Nadir", "Riptide",
    "Shimmerspark", "Sulphurous Grabber", "The God's Gambit", "The Microwave", "Yin-Yo",
    # Armes d'invocation (Common/Legacy/FullFandomSummonWeapons.cs, 2 et 3)
    "Belladonna Spirit Staff", "Calamari's Lament", "Caustic Staff", "Cinder Blossom Staff", "Cosmic Immaterializer",
    "Dazzling Stabber Staff", "Dreadmine Staff", "Ethereal Subjugator", "Harvest Staff", "Herring Staff",
    "Igneous Exaltation", "Plantation Staff", "Saros Possession", "Sirius", "Squirrel Squire Staff",
    "Sun Spirit Staff", "Tundra Flame Blossoms Staff", "Void Concentration Staff",
    # Invocations : font déjà ce que dit la page (places de créature : Common/Legacy/FullFandomSummonDetails.cs)
    "Borealis Bomber", "Cosmilamp", "Dragonblood Disgorger", "Endo Hydra Staff", "Entropy's Vigil",
    "Flowers of Mortality", "Hive Pod", "Orthocera Shell", "Shellfish Staff", "Spikecrag Staff",
    "Staff of Necrosteocytes", "Tactical Plague Engine", "Wither Blossoms Staff", "Yharon's Kindle Staff",
    # Armes magiques (Common/Legacy/FullFandomMagicWeapons.cs et 2)
    "Acid Gun", "Aether's Whisper", "Aetherflux Cannon", "Anahita's Arpeggio", "Coral Spout", "Death Valley Duster",
    "Eidolic Wail", "Flare Bolt", "Frigidflash Bolt", "Frost Bolt", "Plague Staff", "Plasma Rod",
    "Recitation of the Beast", "SHPC", "Seething Discharge", "Shaderain Staff", "Ultra Liquidator", "Vesuvius",
    # Magiques : font déjà ce que dit la page
    "Alula Australis", "Night's Ray", "Parasitic Scepter", "Tactician's Trump Card", "Vehemence", "Waywasher",
    # Draedon's Arsenal et armes sans classe (Common/Legacy/FullFandomArsenalWeapons.cs)
    "Claret Cannon", "Coldheart Icicle", "Eye of Magnus", "Lunic Eye", "Phaseslayer", "Plasma Caster", "Pulse Pistol",
    "Pulse Rifle", "Snake Eyes", "Stratus Sphere",
    # Draedon's Arsenal : font déjà ce que dit la page
    "Galvanizing Glaive", "Hydraulic Volt Crasher", "Mounted Scanner", "Pulse Dragon", "Pulse Turret Remote",
    "System Bane", "Wave Pounder",
    # munitions (Common/Legacy/FullFandomAmmo.cs)
    "Bloodfire Arrow", "Bloodfire Bullet", "Elysian Arrow", "Flash Round", "God Slayer Slug", "Holy Fire Bullet",
    "Hyperius Bullet", "Icicle Arrow", "Vanquisher Arrow",
    # accessoires (Common/Legacy/FullFandomAccessories2.cs), les deux derniers font déjà ce que dit la page
    "Amalgamated Brain", "Asgard's Valor", "Blood Pact", "Deific Amulet", "Draedon's Heart", "Dynamo Stem Cells",
    "Electrician's Glove", "Elemental Gauntlet", "Ethereal Extorter", "Gladiator's Locket", "Glove of Precision",
    "Dragon Scales", "Enchanted Pearl",
    # FullFandomAccessories3.cs, les deux derniers font déjà ce que dit la page
    "Calamity", "Hallowed Rune", "Heart of Darkness", "Nebulous Core", "Old Die", "Plagued Fuel Pack", "Rover Drive", "Spirit Glyph",
    "Stress Pills", "Supreme Bait Tackle Box Fishing Station", "The Transformer", "Venerated Locket", "Void of Calamity", "Yharim's Gift",
    "Jelly-Charged Battery", "The First Shadowflame",
]
# Refaits par FullFandomAlcohols.cs : infobulle de l'objet et texte de son debuff (champs debuff et debufftip)
DRINKS = [
    "Bloody Mary", "Caribbean Rum", "Cinnamon Roll", "Everclear", "Evergreen Gin", "Fireball", "Fluorescent Vodka", "Grape Beer",
    "Margarita", "Moonshine", "Moscow Mule", "Red Wine", "Rum", "Screwdriver", "Star Beam Rye", "Tequila", "Tequila Sunrise", "Vodka",
    "Whiskey", "White Wine",
]


# Texte de l'effet donné par l'objet (champs buff et bufftip) -> classe de l'effet, quand FullFandomSmallItems.cs le refait
EFFECTS = {
    "Astral Injection": "AstralInjectionBuff", "Bounding Potion": "BoundingBuff", "Calcium Potion": "CalciumBuff",
    "Corruption Effigy": "CorruptionEffigyBuff", "Crimson Effigy": "CrimsonEffigyBuff", "Photosynthesis Potion": "PhotosynthesisBuff",
    "Resilient Candle": "PurpleCandleBuff", "Shadow Potion": "ShadowBuff", "Soaring Potion": "Soaring", "Spiteful Candle": "YellowCandleBuff",
    "Vigorous Candle": "PinkCandleBuff", "Weightless Candle": "BlueCandleBuff", "Bloodfin": "BloodfinBoost",
}


def main():
    index = json.load(open(os.path.join(ROOT, "data", "wiki_index.json"), encoding="utf-8"))
    pages = {p.get("title"): p for p in index.values()}
    full, buffs = {}, {}
    for title in PAGES + DRINKS:
        page = pages.get(title)
        classes = [c["class"] for c in (page or {}).get("calamity") or []]
        raw = pick_mode((page or {}).get("fields", {}).get("tooltip"), "fandom") or ""
        # Touche : [nom], remplacé dans le jeu par la touche choisie (WikiTooltips) ; « </br> » est une faute de la page
        text = clean_text(re.sub(r"\{\{key\|([^}|]*)\}\}", r"[\1]", raw).replace("</br>", "<br/>").replace("{{sic}} ", ""))
        # Ligne ajoutée par Calamity, qui connaît la charge
        # et défense ou « Consumable », que le jeu affiche déjà
        text = "\n".join(line for line in text.split("\n") if "[CHARGE]" not in line and not re.fullmatch(r"\d+ defense|Consumable", line))
        if len(classes) != 1 or not text:
            sys.exit(f"{title} : classe de Calamity ou infobulle introuvable ({classes})")
        full[classes[0]] = text
        if title in DRINKS:
            name = clean_text(page["fields"]["debuff"]).replace(" (debuff)", "")
            buffs[classes[0] + "Buff"] = [name, clean_text(page["fields"]["debufftip"])]
        if title in EFFECTS:
            buffs[EFFECTS[title]] = [clean_text(page["fields"]["buff"]).replace(" (buff)", ""), clean_text(page["fields"]["bufftip"])]
    path = os.path.join(ROOT, "WikiData", "tooltips.json")
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        json.dump({"_doc": "Generated by tools/gen_tooltips.py", "full": dict(sorted(full.items())),
                   "fullBuffs": dict(sorted(buffs.items()))}, f, ensure_ascii=False, indent=1)
        f.write("\n")
    print(f"{len(full)} infobulles, {len(buffs)} debuffs -> WikiData/tooltips.json")


if __name__ == "__main__":
    main()
