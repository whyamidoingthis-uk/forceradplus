### NOTICE: Development of this mod is on INDEFINITE HIATUS as I no longer have a computer ###
I had more features planned for this mod but due to circumstances I can no longer work on it. The last update contains code that *should* work, but is untested since I no longer have the means to do so. If you experience issues that were not present in the previous version, I recommend staying on that version as I will not be able to fix them. Because of this i have also decided to make this mod open source, and I give anyone full permission to edit and reupload this mod with fixes or new features, under the one condition that ZERO GENERATIVE AI IS USED.

# Forcerad Plus
Forcerad Plus is a mod that makes functionality equivalent to forceradiance accessible through plugin configurator. It also contains other options such as forcesand and multiplying game speed.

By default, this mod is **ENABLED** and will add radiance when installed.

This mod changes how a lot of radiance's code works, so beware incompatibilities with mods that also modify radiance.

### !! Config CANNOT be edited while inside a level without cheats enabled. !!

- You can still edit the config while inside the starting room of the level.

## Changes
Radiance is now split into three tiers for health, speed and damage (separate from the enemy's health damage and speed modifiers visible in the spawner arm.) The spawner arm will modify all three at once.
The mod can be configured to add tiers to all 3 types at once, or a separate number for all three. Radiance between 0 and 1 is fixed to linearly scale between the enemy's base stats and tier 1 stats, allowing tiers below 1 to be played to get used to the mode. Tier 0.5 is a good entry point if you are looking to get into forcerad.
By default, radiance given by this mod is **added on top of any radiance an enemy already has**. This is different from how vanilla forcerad works, which overrides the radiance of any enemy to the tier forcerad is set to. Additive radiance can be disabled in the mod config to mimic the vanilla behavior. 

The biggest feature of this mod is that radiance is now **colored differently depending on the tiers of radiance that the enemy has**. By default, it chooses the color depending on the highest tier of the three categories the enemy has, but this can be configured. Each tier from 0.5 to 5 has its own outline color, and every color can be **fully customized**. This feature can also be disabled if you prefer the rainbow.

<img src="https://i.ibb.co/60Ft8kNd/radiancecolors.png" alt="radiancecolors"/>

### RADIANT PROVIDENCES ARE ALSO VISIBLE!!

<img src="https://i.ibb.co/5hY2cVDx/provs.png" alt="provs"/>

---

Additionally, radiant damage now scales with tier (at default settings, tier one will be 1.25x, and tier 2 will be 1.5x). Unlike health and speed, there is a tier cap on damage, set to tier 2 by default (can be configured). This feature can be entirely disabled if you dont want it.

On top of forcerad, this mod also includes a toggle for forcesand, as well as the option to multiply the game speed by whatever number you want. Most config options related to difficulty will show up in the difficulty title, for example **```BRUTAL +1S x1.5```** for if you are playing brutal with extra radiance set to 1, forcesand enabled, and game speed set to 1.5x. The difficulty title is also sent to steam and discord activity, so your friends can see what you are playing. The end card of a level will also include more details about the settings you have on.

<img src="https://i.ibb.co/xStHPcW2/endcard.png" alt="endcard"/>

## Optional features
**Nerf radiant providences** ```(On by default)```. Allows you to customize their speed and health buffs while radiant.

**Nerf radiant drones** ```(Off by default)```. Same as nerf provs but for drones.

**Equalize radiance levels** ```(Off by default)```. This sets the speed, health, and damage tiers of an enemy to the same number, depending on configuration.

Options include: ```speed radiance, health radiance, damage radiance, highest of all three, average of all three, average of two highest.``` 

For example, if you set this option to speed radiance, then the health and damage tiers of an enemy will be set to the speed tier of that enemy. If you set it to average of all three, it will take the average of the speed tier, the health tier, and the damage tier, and then set all three of those to that average.

**Multi hit idols** ```(Off by default)```. Makes idols take one extra hit to break for every tier of health radiance the idol has. Works with bossbars if for some reason you decide to put a bossbar on an idol (you probably wont do this but it took me effort so Im going to mention it). 

**Additive idols** ```(Off by default)```. Makes breaking (or damaging) idols add radiance instead of overriding it. The amount of radiance added can optionally be capped to prevent an enemy that has like 7 idols from becoming tier 8 and being 50 times harder than every other enemy in the level.

---

This mod is compatible with [Angry Level Loader](https://old.thunderstore.io/c/ultrakill/p/EternalsTeam/AngryLevelLoader/), and has been tested in a majority of levels. It is also mostly compatible with [Spawner Arm Extras](https://old.thunderstore.io/c/ultrakill/p/BillyMod/SpawnerArmExtras/)/[Billion Nemesis](https://old.thunderstore.io/c/ultrakill/p/BillyMod/BillionNemesis/), but it might be a bit janky with the custom enemies. Likely to be compatible with other mods as long as they don't modify radiance functionality. [Fentokill](https://old.thunderstore.io/c/ultrakill/p/EnragedOne/FentoKill/) is a bit off but still playable if for some reason you want to do that.
Shoutout to banana for giving me the source code of [bananas difficulty](https://old.thunderstore.io/c/ultrakill/p/bananastudio/BananasDifficulty/) because it was very helpful to learn from while making this mod.

---

The next feature I was working on before losing my computer was an enemy multiplier setting. All of the work in progress code is still present, and you can try the mode by manually editing the config file for this mod, however it is VERY buggy and prone to numerous issues and crashes, so be warned.
