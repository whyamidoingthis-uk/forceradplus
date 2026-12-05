using forceradplus;
using PluginConfig.API;
using PluginConfig.API.Decorators;
using PluginConfig.API.Fields;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace forcerad
{
    internal class ConfigManager
    {
        private static PluginConfigurator config;
        public static ConfigHeader EditWarning;
        public static FloatField ExtraRadiance;
        public static BoolField AdditiveRadiance;

        public static ConfigPanel ExtraDifficultyPanel;
        public static FloatField ExtraSpeed;
        public static FloatField ExtraHealth;
        public static FloatField ExtraDamage;
        public static BoolField ForceSand;
        public static IntField EnemyMultiplier;
        public static FloatField GameSpeed;
        public static BoolField EqualizeRadiance;
        public static EnumField<TierBehaviorOptions> EqualizeOptions;

        public static ConfigPanel BalanceTweaksPanel;
        public static BoolField ScalingDamage;
        public static FloatField MaxDamageTier;
        public static FloatField MaxDamageMultiplier;
        public static BoolField VisibleProvs;
        public static FloatSliderField VisibilityLevel;
        public static BoolField NerfProvs;
        public static FloatField ProvSpeed;
        public static FloatField ProvHealth;
        public static BoolField NerfDrones;
        public static FloatField DroneSpeed;
        public static FloatField DroneHealth;

        public static ConfigPanel IdolsPanel;
        public static BoolField ExtraHits;
        public static BoolField AdditiveIdols;
        public static BoolField CapBonuses;
        public static FloatField MaxSpeedBonus;
        public static FloatField MaxHealthBonus;
        public static FloatField MaxDamageBonus;
        public static ConfigHeader CapBonusesDesc;

        public static ConfigPanel colorsPanel;
        public static BoolField CustomColors;
        public static EnumField<TierBehaviorOptions> TierBehavior;
        public static FloatField Baseline;
        public static List<ColorField> Color1 = [.. new ColorField[6]];
        public static List<ColorField> Color2 = [.. new ColorField[6]];
        public static EnumField<SixPlusOptions> SixPlus;
        public enum TierBehaviorOptions
        {
            Speed,
            Health,
            Damage,
            Highest,
            Average,
            AverageTwo
        }
        public enum SixPlusOptions
        {
            Rainbow,
            Loop,
            FivePlus
        }
        public static void Initialize()
        {
            config = PluginConfigurator.Create("Forcerad Plus", ForceradPlugin.PLUGIN_GUID);
            Assembly assembly = Assembly.GetExecutingAssembly();
            using Stream stream = assembly.GetManifestResourceStream("forcerad.icon.png");
            if (stream != null)
            {
                byte[] buffer = new byte[stream.Length];
                stream.Read(buffer, 0, buffer.Length);
                Texture2D tex = new Texture2D(2, 2);
                if (tex.LoadImage(buffer)) config.icon = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100.0f);
            }

            new ConfigHeader(config.rootPanel, "");
            new ConfigHeader(config.rootPanel, "FORCERAD");
            EditWarning = new ConfigHeader(config.rootPanel, "!!CONFIG CANNOT BE EDITED DURING A LEVEL WITHOUT CHEATS ENABLED!!", 15, TMPro.TextAlignmentOptions.Center) { hidden = true };
            ExtraRadiance = new FloatField(config.rootPanel, "Extra Radiance Tiers", "extraRadiance", 1f) { minimumValue = 0 };
            AdditiveRadiance = new BoolField(config.rootPanel, "Additive radiance?", "additiveRadiance", true);
            new ConfigHeader(config.rootPanel, "If enabled, radiance given by this mod will be added to any radiance an enemy already has.", 12, TMPro.TextAlignmentOptions.MidlineLeft);
            new ConfigHeader(config.rootPanel, "-------------------------------------------------------------------------", 14, TMPro.TextAlignmentOptions.Center).interactable = false;

            ExtraDifficultyPanel = new ConfigPanel(config.rootPanel, "Extra Difficulty Settings", "extraDifficultyPanel");
            new ConfigHeader(ExtraDifficultyPanel, "");
            ExtraSpeed = new FloatField(ExtraDifficultyPanel, "Extra Speed Tiers", "extraSpeed", 0f) { minimumValue = 0 };
            ExtraHealth = new FloatField(ExtraDifficultyPanel, "Extra Health Tiers", "extraHealth", 0f) { minimumValue = 0 };
            ExtraDamage = new FloatField(ExtraDifficultyPanel, "Extra Damage Tiers", "extraDamage", 0f) { minimumValue = 0 };
            ForceSand = new BoolField(ExtraDifficultyPanel, "Force Sanded?", "forceSand", false);
            EnemyMultiplier = new IntField(ExtraDifficultyPanel, "Enemy Multiplier", "enemyMultiplier", 1) { minimumValue = 1, hidden = true };
            GameSpeed = new FloatField(ExtraDifficultyPanel, "Game Speed Multiplier", "gameSpeed", 1f) { minimumValue = 1f };
            EqualizeRadiance = new BoolField(ExtraDifficultyPanel, "Equalize Radiance Levels?", "equalizeRadiance", false);
            EqualizeOptions = new EnumField<TierBehaviorOptions>(ExtraDifficultyPanel, "Equalize tiers to:", "equalizeOptions", TierBehaviorOptions.Highest) { hidden = !EqualizeRadiance.value };
            EqualizeOptions.SetEnumDisplayName(TierBehaviorOptions.Speed, "Speed radiance tier");
            EqualizeOptions.SetEnumDisplayName(TierBehaviorOptions.Health, "Health radiance tier");
            EqualizeOptions.SetEnumDisplayName(TierBehaviorOptions.Damage, "Damage radiance tier");
            EqualizeOptions.SetEnumDisplayName(TierBehaviorOptions.Highest, "Highest of all 3");
            EqualizeOptions.SetEnumDisplayName(TierBehaviorOptions.Average, "Average of all 3");
            EqualizeOptions.SetEnumDisplayName(TierBehaviorOptions.AverageTwo, "Average of two highest");
            new ConfigHeader(ExtraDifficultyPanel, "If enabled, sets the speed, health, and damage tiers of an enemy to the same number, based on the selected option.", 12, TMPro.TextAlignmentOptions.MidlineLeft);
            new ConfigHeader(ExtraDifficultyPanel, "-------------------------------------------------------------------------", 14, TMPro.TextAlignmentOptions.Center).interactable = false;
            EqualizeRadiance.onValueChange += (BoolField.BoolValueChangeEvent unhide) =>
            {
                EqualizeOptions.hidden = !(unhide.value);
            };

            IdolsPanel = new ConfigPanel(config.rootPanel, "Idol Settings", "idolsPanel");
            ExtraHits = new BoolField(IdolsPanel, "Idols take extra hits?", "extraHits", false);
            new ConfigHeader(IdolsPanel, "Idols will take an extra hit to break for each tier of health radiance they have if this option is enabled.", 12, TMPro.TextAlignmentOptions.MidlineLeft);
            new ConfigHeader(IdolsPanel, "-------------------------------------------------------------------------", 14, TMPro.TextAlignmentOptions.Center).interactable = false;
            AdditiveIdols = new BoolField(IdolsPanel, "Additive idol radiance?", "additiveIdols", false);
            CapBonuses = new BoolField(IdolsPanel, "Cap bonus radiance?", "capBonuses", true) { interactable = AdditiveIdols.value };
            MaxSpeedBonus = new FloatField(IdolsPanel, "Maximum bonus speed radiance", "maxSpeedBonus", 1f) { hidden = !(CapBonuses.value && AdditiveIdols.value), minimumValue = 0 };
            MaxHealthBonus = new FloatField(IdolsPanel, "Maximum bonus health radiance", "maxHealthBonus", 1f) { hidden = !(CapBonuses.value && AdditiveIdols.value), minimumValue = 0 };
            MaxDamageBonus = new FloatField(IdolsPanel, "Maximum bonus damage radiance", "maxDamageBonus", 1f) { hidden = !(CapBonuses.value && AdditiveIdols.value), minimumValue = 0 };
            CapBonusesDesc = new ConfigHeader(IdolsPanel, "Idols will add extra radiance to their targets up to the radiance tier of the idol when they are broken. If this option is enabled, radiance added by idols will not go above the set limits.", 12, TMPro.TextAlignmentOptions.MidlineLeft) { hidden = !AdditiveIdols.value };
            new ConfigHeader(IdolsPanel, "-------------------------------------------------------------------------", 14, TMPro.TextAlignmentOptions.Center).interactable = false;
            AdditiveIdols.onValueChange += (BoolField.BoolValueChangeEvent unhide) =>
            {
                CapBonuses.interactable = unhide.value;
                CapBonusesDesc.interactable = unhide.value;
                MaxSpeedBonus.hidden = !(unhide.value && CapBonuses.value);
                MaxHealthBonus.hidden = !(unhide.value && CapBonuses.value);
                MaxDamageBonus.hidden = !(unhide.value && CapBonuses.value);
            };
            CapBonuses.onValueChange += (BoolField.BoolValueChangeEvent unhide) =>
            {
                MaxSpeedBonus.hidden = !(unhide.value && AdditiveIdols.value);
                MaxHealthBonus.hidden = !(unhide.value && AdditiveIdols.value);
                MaxDamageBonus.hidden = !(unhide.value && AdditiveIdols.value);
            };

            BalanceTweaksPanel = new ConfigPanel(config.rootPanel, "Balance Tweaks", "balanceTweaksPanel");
            ScalingDamage = new BoolField(BalanceTweaksPanel, "Scaling Damage Radiance?", "scalingDamage", true);
            MaxDamageTier = new FloatField(BalanceTweaksPanel, "Scales to tier", "maxDamageTier", 2f) { hidden = !ScalingDamage.value, minimumValue = 1f };
            MaxDamageMultiplier = new FloatField(BalanceTweaksPanel, "Multiplier at highest tier", "maxDamageMultiplier", 1.5f) { hidden = !ScalingDamage.value, minimumValue = 1f };
            new ConfigHeader(BalanceTweaksPanel, "If enabled, the extra damage multiplier given to enemies will scale linearly per tier of damage radiance. Setting the multiplier to 1 essentially disables damage radiance.", 12, TMPro.TextAlignmentOptions.MidlineLeft);
            new ConfigHeader(BalanceTweaksPanel, "-------------------------------------------------------------------------", 14, TMPro.TextAlignmentOptions.Center).interactable = false;
            ScalingDamage.onValueChange += (BoolField.BoolValueChangeEvent unhide) =>
            {
                MaxDamageTier.hidden = !(unhide.value);
                MaxDamageMultiplier.hidden = !(unhide.value);
            };
            NerfProvs = new BoolField(BalanceTweaksPanel, "Nerf Providences?", "nerfProvs", true);
            ProvHealth = new FloatField(BalanceTweaksPanel, "Providence Health Multiplier", "provHealth", 1.5f) { hidden = !NerfProvs.value, minimumValue = 1f };
            ProvSpeed = new FloatField(BalanceTweaksPanel, "Providence Speed Multiplier", "provSpeed", 1.25f) { hidden = !NerfProvs.value, minimumValue = 1f };
            new ConfigHeader(BalanceTweaksPanel, "Providences in vanilla get a 2x health multiplier and a 1.5x speed multiplier when radiant. This is TOO MUCH, HAKITA", 12, TMPro.TextAlignmentOptions.MidlineLeft);
            new ConfigHeader(BalanceTweaksPanel, "-------------------------------------------------------------------------", 14, TMPro.TextAlignmentOptions.Center).interactable = false;
            NerfProvs.onValueChange += (BoolField.BoolValueChangeEvent unhide) =>
            {
                ProvSpeed.hidden = !(unhide.value);
                ProvHealth.hidden = !(unhide.value);
            };
            NerfDrones = new BoolField(BalanceTweaksPanel, "Nerf Drones?", "nerfDrones", false);
            DroneHealth = new FloatField(BalanceTweaksPanel, "Drone Health Multiplier", "droneHealth", 1.5f) { hidden = !NerfDrones.value, minimumValue = 1f };
            DroneSpeed = new FloatField(BalanceTweaksPanel, "Drone Speed Multiplier", "droneSpeed", 1.25f) { hidden = !NerfDrones.value, minimumValue = 1f };
            new ConfigHeader(BalanceTweaksPanel, "Drones in vanilla get a 2.5x health multiplier and a 1.5x speed multiplier when radiant. This is pretty bad, but its not a big issue like provs are so this nerf is disabled by default.", 12, TMPro.TextAlignmentOptions.MidlineLeft);
            new ConfigHeader(BalanceTweaksPanel, "-------------------------------------------------------------------------", 14, TMPro.TextAlignmentOptions.Center).interactable = false;
            NerfDrones.onValueChange += (BoolField.BoolValueChangeEvent unhide) =>
            {
                DroneSpeed.hidden = !(unhide.value);
                DroneHealth.hidden = !(unhide.value);
            };

            colorsPanel = new ConfigPanel(config.rootPanel, "Color Settings", "colorsPanel");
            VisibleProvs = new BoolField(colorsPanel, "Visible Providence Radiance?", "visibleProvs", true);
            VisibilityLevel = new FloatSliderField(colorsPanel, "Visibility Level", "visibilityLevel", new Tuple<float, float>(0f, 1f), 0.33f, 2) { interactable = VisibleProvs.value };
            VisibleProvs.onValueChange += (BoolField.BoolValueChangeEvent unhide) =>
            {
                VisibilityLevel.interactable = unhide.value;
            };
            CustomColors = new BoolField(colorsPanel, "Tier dependant radiance colors?", "customColors", true);
            TierBehavior = new EnumField<TierBehaviorOptions>(colorsPanel, "Color is determined by:", "tierBehavior", TierBehaviorOptions.Highest) { interactable = CustomColors.value };
            TierBehavior.SetEnumDisplayName(TierBehaviorOptions.Speed, "Speed radiance tier");
            TierBehavior.SetEnumDisplayName(TierBehaviorOptions.Health, "Health radiance tier");
            TierBehavior.SetEnumDisplayName(TierBehaviorOptions.Damage, "Damage radiance tier");
            TierBehavior.SetEnumDisplayName(TierBehaviorOptions.Highest, "Highest of all 3");
            TierBehavior.SetEnumDisplayName(TierBehaviorOptions.Average, "Average of all 3");
            TierBehavior.SetEnumDisplayName(TierBehaviorOptions.AverageTwo, "Average of two highest");
            Baseline = new FloatField(colorsPanel, "Baseline Tier", "baseline", 0f) { interactable = CustomColors.value, minimumValue = 0f };
            new ConfigHeader(colorsPanel, "The baseline tier is subtracted from the actual radiance tier when determining outline colors. If the baseline is set to 1, tier 1 enemies will appear non radiant, and tier 2 enemies will use tier 1 colors, and so on.", 12, TMPro.TextAlignmentOptions.MidlineLeft);
            new ConfigHeader(colorsPanel, "-------------------------------------------------------------------------", 14, TMPro.TextAlignmentOptions.Center).interactable = false;
            CustomColors.onValueChange += (BoolField.BoolValueChangeEvent unhide) =>
            {
                TierBehavior.interactable = unhide.value;
                Baseline.interactable = unhide.value;
            };
            Color1[0] = new ColorField(colorsPanel, "Tier 0.5 Outline Color 1", "tier0Color1", new Color(0.5f, 1f, 0.25f, 1f));
            Color2[0] = new ColorField(colorsPanel, "Tier 0.5 Outline Color 2", "tier0Color2", new Color(0f, 0.5f, 0f, 1f));
            Color1[1] = new ColorField(colorsPanel, "Tier 1 Outline Color 1", "tier1Color1", new Color(0.5f, 1f, 1f, 1f));
            Color2[1] = new ColorField(colorsPanel, "Tier 1 Outline Color 2", "tier1Color2", new Color(0f, 0f, 1f, 1f));
            Color1[2] = new ColorField(colorsPanel, "Tier 2 Outline Color 1", "tier2Color1", new Color(1f, 0.5f, 1f, 1f));
            Color2[2] = new ColorField(colorsPanel, "Tier 2 Outline Color 2", "tier2Color2", new Color(0.25f, 0f, 0.5f, 1f));
            Color1[3] = new ColorField(colorsPanel, "Tier 3 Outline Color 1", "tier3Color1", new Color(1f, 0f, 0f, 1f));
            Color2[3] = new ColorField(colorsPanel, "Tier 3 Outline Color 2", "tier3Color2", new Color(0.125f, 0f, 0f, 1f));
            Color1[4] = new ColorField(colorsPanel, "Tier 4 Outline Color 1", "tier4Color1", new Color(1f, 0.75f, 0.25f, 1f));
            Color2[4] = new ColorField(colorsPanel, "Tier 4 Outline Color 2", "tier4Color2", new Color(0.75f, 0.25f, 0f, 1f));
            Color1[5] = new ColorField(colorsPanel, "Tier 5 Outline Color 1", "tier5Color1", new Color(1f, 1f, 1f, 1f));
            Color2[5] = new ColorField(colorsPanel, "Tier 5 Outline Color 2", "tier5Color2", new Color(0.25f, 0.25f, 0.25f, 1f));
            SixPlus = new EnumField<SixPlusOptions>(colorsPanel, "Tier 6+ Outline Color", "sixPlus", SixPlusOptions.Rainbow);
            SixPlus.SetEnumDisplayName(SixPlusOptions.Rainbow, "Rainbow");
            SixPlus.SetEnumDisplayName(SixPlusOptions.Loop, "Loop");
            SixPlus.SetEnumDisplayName(SixPlusOptions.FivePlus, "Copy Tier 5");
        }
    }
}
