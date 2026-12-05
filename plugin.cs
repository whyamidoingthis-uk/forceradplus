using BepInEx;
using forcerad;
using HarmonyLib;
using Sandbox;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using static EnemySimplifier;

namespace forceradplus
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    [BepInDependency("com.eternalUnion.pluginConfigurator")]
    public class ForceradPlugin : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "cali.forceradplus";
        public const string PLUGIN_NAME = "Additive Forcerad";
        public const string PLUGIN_VERSION = "1.0.0";

        readonly Harmony harmony = new Harmony(PLUGIN_GUID);

        private void Awake()
        {
            ConfigManager.Initialize();
            harmony.PatchAll();
            Logger.LogInfo("The mod is in fact loaded");
        }
    }
}

public class ForceRadiance
{
    public class Radiance
    {
        public float speed;
        public float health;
        public float damage;
        public Radiance(float speedRad, float healthRad, float damageRad)
        {
            speed = speedRad;
            health = healthRad;
            damage = damageRad;
        }
    }
    public static Dictionary<EnemyIdentifier, Radiance> extraRadiance = [];
    public static Dictionary<EnemyIdentifier, Radiance> extraIdolRadiance = [];
    public static Dictionary<EnemyIdentifier, Radiance> startingRadiance = [];
    public static Dictionary<EnemyIdentifier, float> currentRadiance = [];
    public static Dictionary<EnemyIdentifier, float> newRadiance = [];

    [HarmonyPatch(typeof(SceneHelper))]
    [HarmonyPatch("OnSceneLoaded")]
    class ClearDicts
    {
        static void Prefix()
        {
            extraRadiance = [];
            extraIdolRadiance = [];
            startingRadiance = [];
            currentRadiance = [];
            newRadiance = [];
            EnemyMultiplier.clones = [];

            StatsManager? sman = MonoSingleton<StatsManager>.Instance;
            AssistController? acon = MonoSingleton<AssistController>.Instance;
            bool interactable = true;
            if (sman != null && sman.timer && !(acon != null && acon.cheatsEnabled)) interactable = false;
            ConfigManager.EditWarning.hidden = interactable;
            ConfigManager.ExtraRadiance.interactable = interactable;
            ConfigManager.AdditiveRadiance.interactable = interactable;
            ConfigManager.ExtraDifficultyPanel.interactable = interactable;
            ConfigManager.IdolsPanel.interactable = interactable;
            ConfigManager.BalanceTweaksPanel.interactable = interactable;
        }
    }
    [HarmonyPatch(typeof(DifficultyTitle))]
    [HarmonyPatch("Check")]
    public class AddNumber
    {
        static void Postfix(TMP_Text ___txt2)
        {
            string bonusText = "";
            if (ConfigManager.ExtraRadiance.value > 0)
            {
                bonusText += ConfigManager.AdditiveRadiance.value ? "+" : "T";
                bonusText += ConfigManager.ExtraRadiance.value.ToString();
                if (ConfigManager.ForceSand.value) bonusText += "S ";
                else bonusText += " ";
            }
            else if (ConfigManager.ForceSand.value) bonusText += "+S ";
            if (ConfigManager.GameSpeed.value > 1) bonusText += $"x{ConfigManager.GameSpeed.value} ";
            if (___txt2.text.Contains("--"))
            {
                String[] text = ___txt2.text.Split("--");
                String name = "";
                for (int i = 0; i < text.Length; i++)
                {
                    name += text[i];
                }
                ___txt2.text = "--" + name + bonusText + "--";
            }
            else if (bonusText != "") ___txt2.text += " " + bonusText;
            /*
            Scene scene = SceneManager.GetActiveScene();
            if (scene.name == "Main Menu" || scene.name == "b3e7f2f8052488a45b35549efb98d902" || scene.path.Contains("Main Menu"))
            {
                Transform title = GameObject.Find("Canvas/Chapter Select/Title (2)").transform;
                GameObject preludeButton = GameObject.Find("Canvas/Chapter Select/Chapters/Prelude");
                GameObject newButton = GameObject.Instantiate(preludeButton, title);
                newButton.transform.position = title.position;
                newButton.name = "radianceButton";
                newButton.GetComponent<ChapterSelectButton>().enabled = false;
                GameObject rankPanel = newButton.transform.Find("RankPanel").gameObject;
                rankPanel.transform.position += new Vector3(3, 0, 0);
                RectTransform rt = newButton.GetComponent<RectTransform>();
                rt.anchoredPosition += new Vector2(165, -50);
                rt.sizeDelta = new Vector2(rt.sizeDelta.y * 0.9f, rt.sizeDelta.y * 0.9f);
                GameObject.Destroy(newButton.transform.Find("Name").gameObject);
                newButton.SetActive(true);
                Button buttonComponent = newButton.GetComponent<Button>();
                buttonComponent.onClick = new Button.ButtonClickedEvent(); // nuke old behavior
            }
            */
        }
    }
    [HarmonyPatch(typeof(PresenceController))]
    [HarmonyPatch("Start")]
    class AddNumber2
    {
        static void Prefix(PresenceController __instance)
        {
            string bonusText = " ";
            if (ConfigManager.ExtraRadiance.value > 0)
            {
                bonusText += ConfigManager.AdditiveRadiance.value ? "+" : "T";
                bonusText += ConfigManager.ExtraRadiance.value.ToString();
                if (ConfigManager.ForceSand.value) bonusText += "S";
            }
            else if (ConfigManager.ForceSand.value) bonusText += "+S";
            if (ConfigManager.GameSpeed.value > 1) bonusText += $" x{ConfigManager.GameSpeed.value}";
            for (int i = __instance.diffNames.ToList().Count - 1; i >= 0; i--)
            {
                if (bonusText != " ") __instance.diffNames[i] += bonusText;
            }
        }
    }
    [HarmonyPatch(typeof(FinalRank))]
    [HarmonyPatch("SetInfo")]
    class EndCard
    {
        static void Postfix(ref FinalRank __instance)
        {
            string[] text = __instance.extraInfo.text.Split("\n  (");
            __instance.extraInfo.text = "";
            for (int i = 0; i < text.Length; i++)
            {
                __instance.extraInfo.text += text[i];
                if (i < text.Length - 1) __instance.extraInfo.text += " (";
            }
            if (ConfigManager.ExtraRadiance.value > 0)
            {
                __instance.extraInfo.text += "+ ";
                string bonusText = "RADIANCE TIER ";
                bonusText += ConfigManager.AdditiveRadiance.value ? "+" : "";
                bonusText += ConfigManager.ExtraRadiance.value.ToString();
                char[] charList = bonusText.ToCharArray();
                float radiance = ConfigManager.ExtraRadiance.value * 100f;
                int tier = Mathf.FloorToInt(radiance / 100f);
                float lerp = (radiance % 100) / 100f;
                if (tier == 0)
                {
                    lerp = (radiance % 50) / 50f;
                    tier = Mathf.FloorToInt(radiance / 50f) - 1;
                }
                int nextTier;
                if (ConfigManager.SixPlus.value == ConfigManager.SixPlusOptions.Rainbow) nextTier = tier + 1;
                else if (ConfigManager.SixPlus.value == ConfigManager.SixPlusOptions.Loop)
                {
                    nextTier = (tier + 1) % 6;
                    tier %= 6;
                }
                else nextTier = Mathf.Min(5, tier + 1);
                tier = Mathf.Min(5, tier);
                Color nextTierColor1 = ConfigManager.Color1[nextTier % 6].value;
                Color nextTierColor2 = ConfigManager.Color2[nextTier % 6].value;
                Color tierColor1 = ConfigManager.Color1[Mathf.Max(0, tier)].value;
                Color tierColor2 = ConfigManager.Color2[Mathf.Max(0, tier)].value;
                if (tier < 0)
                {
                    tierColor1 = new(0f, 0f, 0f, 0f);
                    tierColor2 = new(0f, 0f, 0f, 0f);
                }
                Color color1 = Color.Lerp(tierColor1, nextTierColor1, lerp);
                Color color2 = Color.Lerp(tierColor2, nextTierColor2, lerp);
                for (int i = 0; i < charList.Length; i++)
                {
                    Color color = Color.Lerp(color1, color2, (float)i / (float)(charList.Length - 1));
                    string hexColor = ColorUtility.ToHtmlStringRGB(color);
                    __instance.extraInfo.text += $"<color=#{hexColor}>{charList[i]}</color>";
                }
                __instance.extraInfo.text += "\r\n";
            }
            if (ConfigManager.ExtraSpeed.value > 0 || ConfigManager.ExtraHealth.value > 0 || ConfigManager.ExtraDamage.value > 0)
            {
                __instance.extraInfo.text += $"+ EXTRA RADIANCE:\n  (<color=#55ccff>SPD +{ConfigManager.ExtraSpeed.value}</color> <color=#44ee66>HP +{ConfigManager.ExtraHealth.value}</color> <color=#ee4444>DMG +{ConfigManager.ExtraDamage.value}</color>)\r\n";
            }
            if (ConfigManager.GameSpeed.value > 1f) __instance.extraInfo.text += $"+ <color=#7de8f2>GAMESPEED x{ConfigManager.GameSpeed.value}</color>\r\n";
            if (ConfigManager.ForceSand.value) __instance.extraInfo.text += "+ <color=#f9dd75>SANDED</color>\r\n";

            ConfigManager.EditWarning.hidden = true;
            ConfigManager.ExtraRadiance.interactable = true;
            ConfigManager.AdditiveRadiance.interactable = true;
            ConfigManager.ExtraDifficultyPanel.interactable = true;
            ConfigManager.IdolsPanel.interactable = true;
            ConfigManager.BalanceTweaksPanel.interactable = true;
        }
    }

    /*
    [HarmonyPatch(typeof(ChapterSelectButton))]
    [HarmonyPatch("CheckScore")]
    class BetterPRanks
    {
        static void Postfix(ChapterSelectButton __instance, UnityEngine.UI.Image ___rankButton)
        {
            if (__instance.allPerfects == __instance.layersInChapter.Length)
            {
                (___rankButton).color = new Color(1f, 1f, 1f, 1f);
                Assembly assembly = Assembly.GetExecutingAssembly();
                using Stream stream = assembly.GetManifestResourceStream("forcerad.rankbg.png");
                if (stream != null)
                {
                    byte[] buffer = new byte[stream.Length];
                    stream.Read(buffer, 0, buffer.Length);
                    Texture2D tex = new Texture2D(2, 2);
                    if (tex.LoadImage(buffer))
                    {
                        Color[] pixels = tex.GetPixels(0, 0, tex.width, tex.height, 0);
                        for (int i = 0; i < pixels.Length; i++)
                        {
                            int alpha = Mathf.FloorToInt(pixels[i].a);
                            float x = i % tex.width;
                            float y = tex.height - Mathf.FloorToInt(i / tex.width);
                            float distance = (x + y) / (tex.width + tex.height);
                            pixels[i] = Color.Lerp(ConfigManager.Color1[1].value, ConfigManager.Color2[1].value, distance-0.05f);
                            if (y <= 2) pixels[i].a = 0;  //remove weird pixels at the top of the texture
                            else pixels[i].a = alpha;
                        }
                        tex.SetPixels(0, 0, tex.width, tex.height, pixels, 0);
                        tex.Apply();
                        Sprite newSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(tex.width / 2, tex.height / 2));
                        ___rankButton.sprite = newSprite;
                    }
                }
            }
        }
    }
    */

    [HarmonyPatch(typeof(CheatsController))]
    [HarmonyPatch("ActivateCheats")]
    class ActivateConfig
    {
        static void Postfix()
        {
            StatsManager? sman = MonoSingleton<StatsManager>.Instance;
            AssistController? acon = MonoSingleton<AssistController>.Instance;
            bool interactable = true;
            if (sman != null && sman.timer && !(acon != null && acon.cheatsEnabled)) interactable = false;
            ConfigManager.EditWarning.hidden = interactable;
            ConfigManager.ExtraRadiance.interactable = interactable;
            ConfigManager.AdditiveRadiance.interactable = interactable;
            ConfigManager.ExtraDifficultyPanel.interactable = interactable;
            ConfigManager.IdolsPanel.interactable = interactable;
            ConfigManager.BalanceTweaksPanel.interactable = interactable;
        }
    }
    [HarmonyPatch(typeof(StatsManager))]
    [HarmonyPatch("StartTimer")]
    class DisableConfig
    {
        static void Postfix(StatsManager __instance)
        {
            AssistController? acon = MonoSingleton<AssistController>.Instance;
            bool interactable = true;
            if (__instance != null && __instance.timer && !(acon != null && acon.cheatsEnabled)) interactable = false;
            ConfigManager.EditWarning.hidden = interactable;
            ConfigManager.ExtraRadiance.interactable = interactable;
            ConfigManager.AdditiveRadiance.interactable = interactable;
            ConfigManager.ExtraDifficultyPanel.interactable = interactable;
            ConfigManager.IdolsPanel.interactable = interactable;
            ConfigManager.BalanceTweaksPanel.interactable = interactable;
        }
    }

    [HarmonyPatch(typeof(TimeController))]
    [HarmonyPatch("Update")]
    class SpeedHack
    {
        static bool Prefix(TimeController __instance)
        {
            if (ConfigManager.GameSpeed.value <= 1) return true;
            if (__instance.controlTimeScale)
            {
                if (MonoSingleton<AssistController>.Instance.majorEnabled && __instance.timeScale != MonoSingleton<AssistController>.Instance.gameSpeed * ConfigManager.GameSpeed.value)
                {
                    __instance.timeScale = MonoSingleton<AssistController>.Instance.gameSpeed * ConfigManager.GameSpeed.value;
                    Time.timeScale = __instance.timeScale * __instance.timeScaleModifier;
                }
                else if (!MonoSingleton<AssistController>.Instance.majorEnabled && __instance.timeScale != ConfigManager.GameSpeed.value)
                {
                    __instance.timeScale = ConfigManager.GameSpeed.value;
                    Time.timeScale = __instance.timeScale * __instance.timeScaleModifier;
                }
            }
            return false;
        }
    }
    [HarmonyPatch(typeof(EnemyIdentifier))]
    [HarmonyPatch("Start")]
    class Start
    {
        static void Postfix(ref EnemyIdentifier __instance)
        {
            if (__instance == null || !__instance.gameObject.activeInHierarchy) return;
            if (!__instance.dead && (ConfigManager.ExtraRadiance.value + ConfigManager.ExtraHealth.value + ConfigManager.ExtraSpeed.value + ConfigManager.ExtraDamage.value) > 0) __instance.UpdateBuffs();
            if (!__instance.puppet && ConfigManager.ForceSand.value) __instance.Sandify(false);
        }
    }

    [HarmonyPatch(typeof(EnemyIdentifier))]
    [HarmonyPatch("UpdateBuffs")]
    class UpdateBuffs
    {
        static void Prefix(ref EnemyIdentifier __instance, ref bool ___puppet, float ___puppetSpawnTimer)
        {
            if (!___puppet || !extraRadiance.ContainsKey(__instance))
            {
                float extraSpeed = ConfigManager.ExtraRadiance.value + ConfigManager.ExtraSpeed.value;
                float extraHealth = ConfigManager.ExtraRadiance.value + ConfigManager.ExtraHealth.value;
                float extraDamage = ConfigManager.ExtraRadiance.value + ConfigManager.ExtraDamage.value;
                bool speedBuff = __instance.speedBuff || __instance.speedBuffRequests > 0;
                bool healthBuff = __instance.healthBuff || __instance.healthBuffRequests > 0;
                bool damageBuff = __instance.damageBuff || __instance.damageBuffRequests > 0;
                if (!extraRadiance.ContainsKey(__instance))
                {
                    Radiance radiance = new Radiance(extraSpeed, extraHealth, extraDamage);
                    extraRadiance.Add(__instance, radiance);
                }
                if (!startingRadiance.ContainsKey(__instance))
                {
                    Radiance noRadiance = new Radiance(0, 0, 0);
                    startingRadiance.Add(__instance, noRadiance);
                }
                if ((speedBuff || healthBuff || damageBuff) && __instance.radianceTier == 0) { __instance.radianceTier = 1; }
                if (__instance.radianceTier > 0)
                {
                    Radiance radiance = new Radiance(0, 0, 0);
                    startingRadiance[__instance] = radiance;
                    if (speedBuff) { startingRadiance[__instance].speed = __instance.radianceTier; }
                    if (healthBuff) { startingRadiance[__instance].health = __instance.radianceTier; }
                    if (damageBuff) { startingRadiance[__instance].damage = __instance.radianceTier; }
                }
                __instance.totalSpeedModifier = 1f;
                __instance.totalHealthModifier = 1f;
                __instance.totalDamageModifier = 1f;
                float speedRad = extraRadiance[__instance].speed;
                float healthRad = extraRadiance[__instance].health;
                float damageRad = extraRadiance[__instance].damage;
                speedRad = ConfigManager.AdditiveRadiance.value ? speedRad + startingRadiance[__instance].speed : Mathf.Max(speedRad, startingRadiance[__instance].speed);
                healthRad = ConfigManager.AdditiveRadiance.value ? healthRad + startingRadiance[__instance].health : Mathf.Max(healthRad, startingRadiance[__instance].health);
                damageRad = ConfigManager.AdditiveRadiance.value ? damageRad + startingRadiance[__instance].damage : Mathf.Max(damageRad, startingRadiance[__instance].damage);
                if (extraIdolRadiance.ContainsKey(__instance))
                {
                    if (ConfigManager.AdditiveIdols.value)
                    {
                        speedRad += ConfigManager.CapBonuses.value ? Mathf.Min(ConfigManager.MaxSpeedBonus.value, extraIdolRadiance[__instance].speed) : extraIdolRadiance[__instance].speed;
                        healthRad += ConfigManager.CapBonuses.value ? Mathf.Min(ConfigManager.MaxHealthBonus.value, extraIdolRadiance[__instance].health) : extraIdolRadiance[__instance].health;
                        damageRad += ConfigManager.CapBonuses.value ? Mathf.Min(ConfigManager.MaxDamageBonus.value, extraIdolRadiance[__instance].damage) : extraIdolRadiance[__instance].damage;
                    }
                    else
                    {
                        speedRad = Mathf.Max(speedRad, extraIdolRadiance[__instance].speed);
                        healthRad = Mathf.Max(healthRad, extraIdolRadiance[__instance].health);
                        damageRad = Mathf.Max(damageRad, extraIdolRadiance[__instance].damage);
                    }
                }
                if (ConfigManager.EqualizeRadiance.value)
                {
                    speedRad = ConfigManager.EqualizeOptions.value switch
                    {
                        ConfigManager.TierBehaviorOptions.Speed => speedRad,
                        ConfigManager.TierBehaviorOptions.Health => healthRad,
                        ConfigManager.TierBehaviorOptions.Damage => damageRad,
                        ConfigManager.TierBehaviorOptions.Highest => Mathf.Max(speedRad, healthRad, damageRad),
                        ConfigManager.TierBehaviorOptions.Average => (speedRad + healthRad + damageRad) / 3,
                        ConfigManager.TierBehaviorOptions.AverageTwo => (speedRad + healthRad + damageRad - Mathf.Min(speedRad, healthRad, damageRad)) / 2,
                        _ => Mathf.Max(speedRad, healthRad, damageRad),
                    };
                    healthRad = speedRad;
                    damageRad = speedRad;
                }
                var totalRadiance = ConfigManager.TierBehavior.value switch
                {
                    ConfigManager.TierBehaviorOptions.Speed => speedRad,
                    ConfigManager.TierBehaviorOptions.Health => healthRad,
                    ConfigManager.TierBehaviorOptions.Damage => damageRad,
                    ConfigManager.TierBehaviorOptions.Highest => Mathf.Max(speedRad, healthRad, damageRad),
                    ConfigManager.TierBehaviorOptions.Average => (speedRad + healthRad + damageRad) / 3,
                    ConfigManager.TierBehaviorOptions.AverageTwo => (speedRad + healthRad + damageRad - Mathf.Min(speedRad, healthRad, damageRad)) / 2,
                    _ => Mathf.Max(speedRad, healthRad, damageRad),
                };
                if (__instance.enemyType == EnemyType.Providence && totalRadiance > 0)
                {
                    if (ConfigManager.NerfProvs.value)
                    {
                        __instance.speedBuffModifier = ConfigManager.ProvSpeed.value;
                        __instance.healthBuffModifier = ConfigManager.ProvHealth.value;
                    }
                    if (ConfigManager.VisibleProvs.value) ProvColors(ref __instance, totalRadiance * 100f);
                }
                else if (__instance.enemyType == EnemyType.Drone && ConfigManager.NerfDrones.value)
                {
                    __instance.speedBuffModifier = ConfigManager.DroneSpeed.value;
                    __instance.healthBuffModifier = ConfigManager.DroneHealth.value;
                }
                if (!newRadiance.ContainsKey(__instance)) newRadiance.Add(__instance, totalRadiance);
                else newRadiance[__instance] = totalRadiance;
                if (speedRad > 0f) __instance.totalSpeedModifier *= (speedRad > 1f) ? __instance.speedBuffModifier * (0.75f + speedRad / 4f) : 1 + (speedRad * (__instance.speedBuffModifier - 1));
                if (healthRad > 0f) __instance.totalHealthModifier *= (healthRad > 1f) ? __instance.healthBuffModifier * (0.75f + healthRad / 4f) : 1 + (healthRad * (__instance.healthBuffModifier - 1));
                var totaldamage = (float)__instance.damageBuffModifier <= 1f ? 1.5f : __instance.damageBuffModifier;
                var damage = (totaldamage - 1) * (ConfigManager.MaxDamageMultiplier.value - 1) * 2;
                if (ConfigManager.ScalingDamage.value) __instance.totalDamageModifier *= Mathf.Lerp(1, 1 + damage, damageRad / ConfigManager.MaxDamageTier.value);
                else if (damageRad > 0) __instance.totalDamageModifier *= totaldamage;
            }
            if (___puppet && ___puppetSpawnTimer < 1f && __instance.enemyType != EnemyType.Idol)
            {
                if (___puppetSpawnTimer == 0f)
                {
                    if (__instance.enemyType == EnemyType.Providence && ConfigManager.NerfProvs.value)
                    {
                        __instance.speedBuffModifier = ConfigManager.ProvSpeed.value;
                        __instance.healthBuffModifier = ConfigManager.ProvHealth.value;
                    }
                    else if (__instance.enemyType == EnemyType.Drone && ConfigManager.NerfDrones.value)
                    {
                        __instance.speedBuffModifier = ConfigManager.DroneSpeed.value;
                        __instance.healthBuffModifier = ConfigManager.DroneHealth.value;
                    }
                    __instance.totalHealthModifier = 1f;
                    __instance.totalDamageModifier = 1f;
                    float healthRad = extraRadiance[__instance].health;
                    float damageRad = extraRadiance[__instance].damage;
                    if (startingRadiance.ContainsKey(__instance))
                    {
                        healthRad = ConfigManager.AdditiveRadiance.value ? healthRad + startingRadiance[__instance].health : Mathf.Max(healthRad, startingRadiance[__instance].health);
                        damageRad = ConfigManager.AdditiveRadiance.value ? damageRad + startingRadiance[__instance].damage : Mathf.Max(damageRad, startingRadiance[__instance].damage);
                    }
                    __instance.totalHealthModifier *= (healthRad > 1f) ? __instance.healthBuffModifier * (0.75f + healthRad / 4f) : 1 + (healthRad * (__instance.healthBuffModifier - 1));
                    __instance.totalHealthModifier /= 2;
                    var damageBuff = (float)__instance.damageBuffModifier <= 1f ? 1.5f : __instance.damageBuffModifier;
                    var damage = (damageBuff - 1) * (ConfigManager.MaxDamageMultiplier.value - 1) * 2;
                    if (ConfigManager.ScalingDamage.value) __instance.totalDamageModifier *= Mathf.Lerp(1, 1 + damage, damageRad / ConfigManager.MaxDamageTier.value);
                    else if (damageRad > 0) __instance.totalDamageModifier *= damageBuff;
                }
                __instance.totalSpeedModifier = 1f;
                float speedRad = extraRadiance[__instance].speed;
                if (startingRadiance.ContainsKey(__instance)) speedRad = ConfigManager.AdditiveRadiance.value ? speedRad + startingRadiance[__instance].speed : Mathf.Max(speedRad, startingRadiance[__instance].speed);
                __instance.totalSpeedModifier *= (speedRad > 1f) ? __instance.speedBuffModifier * (0.75f + speedRad / 4f) : 1 + (speedRad * (__instance.speedBuffModifier - 1));
                __instance.totalSpeedModifier *= Mathf.Lerp(0.01f, Mathf.Max(0.01f, ___puppetSpawnTimer - 0.75f) * 3f, ___puppetSpawnTimer);
            }
        }
        private static void ProvColors(ref EnemyIdentifier __instance, float totalRadiance)
        {
            totalRadiance -= (ConfigManager.Baseline.value * 100f);
            int tier = Mathf.FloorToInt(totalRadiance / 100f);
            float lerp = (totalRadiance % 100) / 100f;
            if (tier == 0)
            {
                lerp = (totalRadiance % 50) / 50f;
                tier = Mathf.FloorToInt(totalRadiance / 50f) - 1;
            }
            int nextTier;
            if (ConfigManager.SixPlus.value == ConfigManager.SixPlusOptions.Rainbow) nextTier = tier + 1;
            else if (ConfigManager.SixPlus.value == ConfigManager.SixPlusOptions.Loop)
            {
                nextTier = (tier + 1) % 6;
                tier %= 6;
            }
            else nextTier = Mathf.Min(5, tier + 1);
            tier = Mathf.Min(5, tier);
            Color nextTierColor1 = ConfigManager.Color1[nextTier % 6].value;
            Color nextTierColor2 = ConfigManager.Color2[nextTier % 6].value;
            Color tierColor1 = ConfigManager.Color1[Mathf.Max(0, tier)].value;
            Color tierColor2 = ConfigManager.Color2[Mathf.Max(0, tier)].value;
            if (tier < 0)
            {
                tierColor1 = new(0f, 0f, 0f, 0f);
                tierColor2 = new(0f, 0f, 0f, 0f);
            }
            Color color1 = Color.Lerp(tierColor1, nextTierColor1, lerp);
            Color color2 = Color.Lerp(tierColor2, nextTierColor2, lerp);
            var provGameObject = __instance.transform.Find("Providence").gameObject;
            if (provGameObject == null) return;

            var primaryWings = provGameObject.transform.Find("Primary Wings").gameObject;
            if (primaryWings == null) return;
            primaryWings.GetComponent<SkinnedMeshRenderer>().material.color = Color.Lerp(new(1f, 1f, 1f), color1, ConfigManager.VisibilityLevel.value);

            var secondaryWings = provGameObject.transform.Find("SecondaryWings").gameObject;
            if (secondaryWings == null) return;
            secondaryWings.GetComponent<SkinnedMeshRenderer>().material.color = Color.Lerp(new(1f, 1f, 1f), color2, ConfigManager.VisibilityLevel.value);
        }
    }

    [HarmonyPatch(typeof(EnemySimplifier))]
    [HarmonyPatch("SetOutline")]
    class SetOutline
    {
        static bool Prefix(ref EnemySimplifier __instance, ref bool forceUpdate, ref bool ___playerDistCheck, ref GameObject ___player, ref OptionsManager ___oman, ref bool ___hasSimplifiedMaterial,
            ref MaterialState ___currentState, ref bool ___hasEnragedSimplified, ref MaterialState ___lastState, ref bool ___lastSandified, ref bool ___lastBlessed,
            ref Dictionary<MaterialState, Material> ___materialDict, ref Renderer ___meshrenderer, ref int ___shouldBeOutlined, ref int ___lastOutlineState, ref MaterialPropertyBlock ___propBlock, 
            int ___HasSandBuff, int ___NewSanded, int ___Blessed, int ___Outline, int ___ForceOutline)
        {
            ___playerDistCheck = UnityEngine.Vector3.Distance(__instance.enemyRootTransform.position, ___player.transform.position) > ___oman.simplifiedDistance;
            if (!__instance.enemyScriptHandlesEnrage)
            {
                if (___oman.simplifyEnemies && ___hasSimplifiedMaterial && ___playerDistCheck && !___oman.outlinesOnly)
                {
                    ___currentState = ((!__instance.enraged || !___hasEnragedSimplified) ? MaterialState.simplified : MaterialState.enragedSimplified);
                }
                else
                {
                    ___currentState = (__instance.enraged ? MaterialState.enraged : MaterialState.normal);
                }
            }

            bool flag = ___currentState != ___lastState;
            bool flag2 = false;
            bool flag3 = false;
            if ((bool)__instance.eid && !__instance.eid.dead)
            {
                flag3 = __instance.eid.blessed;
                if (__instance.eid.enemyType != EnemyType.Stalker && __instance.eid.sandified)
                {
                    flag2 = true;
                }
            }

            if (flag2 != ___lastSandified || flag3 != ___lastBlessed)
            {
                flag = true;
            }

            ___lastSandified = flag2;
            ___lastBlessed = flag3;
            if (forceUpdate)
            {
                flag = true;
            }

            if (flag && !__instance.enemyScriptHandlesEnrage)
            {
                __instance.matList[0] = ___materialDict[___currentState];
                if (__instance.simplifiedMaterial2 != null)
                {
                    __instance.matList[1] = ((___currentState == MaterialState.normal) ? __instance.originalMaterial2 : __instance.simplifiedMaterial2);
                }

                if (__instance.simplifiedMaterial3 != null)
                {
                    __instance.matList[2] = ((___currentState == MaterialState.normal) ? __instance.originalMaterial3 : __instance.simplifiedMaterial3);
                }

                ___meshrenderer.materials = __instance.matList;
            }

            ___shouldBeOutlined = ((___oman.simplifyEnemies && ___playerDistCheck) ? 1 : 0);
            bool flag4 = ___shouldBeOutlined != ___lastOutlineState;
            if (forceUpdate)
            {
                Material[] array = __instance.matList;
                foreach (Material obj in array)
                {
                    obj.SetFloat("_BlendOp1", 0f);
                    obj.SetFloat("_SrcBlend1", 1f);
                    obj.SetFloat("_DstBlend1", 0f);
                    obj.SetFloat("_ForceOutlineBehind", 0f);
                }
            }

            if (flag4 || flag)
            {
                ___meshrenderer.GetPropertyBlock(___propBlock);
                ___propBlock.SetFloat(___HasSandBuff, flag2 ? 1 : 0);
                ___propBlock.SetFloat(___NewSanded, flag2 ? 1 : 0);
                ___propBlock.SetFloat(___Blessed, flag3 ? 1 : 0);
                ___propBlock.SetFloat(___Outline, ___shouldBeOutlined);
                ___propBlock.SetFloat(___ForceOutline, 0.5f);
                ___meshrenderer.SetPropertyBlock(___propBlock);
            }

            ___lastState = ___currentState;
            ___lastOutlineState = ___shouldBeOutlined;
            if ((bool)__instance.eid)
            {
                if (!newRadiance.ContainsKey(__instance.eid)) newRadiance.Add(__instance.eid, 0);
                if (!currentRadiance.ContainsKey(__instance.eid)) currentRadiance.Add(__instance.eid, 0);
                if (currentRadiance[__instance.eid] != newRadiance[__instance.eid])
                {
                    if (__instance.radianceEffect != null) currentRadiance[__instance.eid] = 0;
                    else currentRadiance[__instance.eid] = newRadiance[__instance.eid];
                    __instance.radianceEffect?.RemoveEffect();
                }
                if (__instance.radianceEffect == null && (currentRadiance[__instance.eid] - ConfigManager.Baseline.value > 0))
                {
                    __instance.radianceEffect = ___meshrenderer.gameObject.AddComponent<DoubleRender>();
                    __instance.radianceEffect.subMeshesToIgnore = __instance.radiantSubmeshesToIgnore;
                    if (ConfigManager.CustomColors.value) __instance.radianceEffect.SetOutline(Mathf.FloorToInt(-100 * newRadiance[__instance.eid]));
                }
                else __instance.radianceEffect?.SetOutline((___oman.simplifyEnemies && ___playerDistCheck) ? 1 : 0);
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(DoubleRender))]
    [HarmonyPatch("SetOutline")]
    class DoubleRenderSetOutline
    {
        static bool Prefix(DoubleRender __instance, int showOultine, ref CameraController ___cc, ref Camera ___currentCam, ref CommandBuffer ___cb)
        {
            if (!ConfigManager.CustomColors.value) return true;
            if (showOultine >= 0) return true;
            showOultine *= -1;
            showOultine -= Mathf.FloorToInt(100 * ConfigManager.Baseline.value);
            Material radiantMat = new Material(MonoSingleton<PostProcessV2_Handler>.Instance.radiantBuff);
            Texture2D rainbow = (Texture2D)radiantMat.GetTexture("_BuffTex");
            Assembly assembly = Assembly.GetExecutingAssembly();
            using Stream stream = assembly.GetManifestResourceStream("forcerad.radiant.png");
            if (stream != null)
            {
                byte[] buffer = new byte[stream.Length];
                stream.Read(buffer, 0, buffer.Length);
                Texture2D tex = new Texture2D(2, 2);
                if (tex.LoadImage(buffer) && showOultine > 0)
                {
                    int tier = Mathf.FloorToInt(showOultine / 100f);
                    float lerp = (showOultine % 100) / 100f;
                    if (tier == 0)
                    {
                        lerp = (showOultine % 50) / 50f;
                        tier = Mathf.FloorToInt(showOultine / 50f) - 1;
                    }
                    int nextTier;
                    if (ConfigManager.SixPlus.value == ConfigManager.SixPlusOptions.Rainbow) nextTier = tier + 1;
                    else if (ConfigManager.SixPlus.value == ConfigManager.SixPlusOptions.Loop)
                    {
                        nextTier = (tier + 1) % 6;
                        tier %= 6;
                    }
                    else nextTier = Mathf.Min(5, tier + 1);
                    tier = Mathf.Min(5, tier);
                    Color nextTierColor1 = ConfigManager.Color1[nextTier % 6].value;
                    Color nextTierColor2 = ConfigManager.Color2[nextTier % 6].value;
                    Color tierColor1 = ConfigManager.Color1[Mathf.Max(0, tier)].value;
                    Color tierColor2 = ConfigManager.Color2[Mathf.Max(0, tier)].value;
                    if (tier < 0)
                    {
                        tierColor1 = new(0f, 0f, 0f, 0f);
                        tierColor2 = new(0f, 0f, 0f, 0f);
                    }
                    Color[] pixels = tex.GetPixels(0, 0, tex.width, tex.height, 0);
                    Color[] rainbowPixels = rainbow.GetPixels(0, 0, tex.width, tex.height, 0);
                    for (int i = 0; i < pixels.Length; i++)
                    {
                        float average = (pixels[i].r + pixels[i].g + pixels[i].b) / 3f;
                        Color color1;
                        if (ConfigManager.SixPlus.value == ConfigManager.SixPlusOptions.Rainbow && nextTier >= 7) color1 = rainbowPixels[i];
                        else color1 = Color.Lerp(tierColor1, tierColor2, average);
                        Color color2;
                        if (ConfigManager.SixPlus.value == ConfigManager.SixPlusOptions.Rainbow && nextTier >= 6) color2 = rainbowPixels[i];
                        else color2 = Color.Lerp(nextTierColor1, nextTierColor2, average);
                        pixels[i] = Color.Lerp(color1, color2, lerp);
                    }

                    tex.SetPixels(0, 0, tex.width, tex.height, pixels, 0);
                    tex.Apply();
                    radiantMat.SetTexture("_BuffTex", tex);
                }
            }
            __instance.radiantMat = radiantMat;
            __instance.thisRend = __instance.GetComponent<Renderer>();
            ___cb = new CommandBuffer
            {
                name = "BuffRender"
            };
            Mesh mesh = null;
            if (__instance.thisRend is SkinnedMeshRenderer)
            {
                mesh = (__instance.thisRend as SkinnedMeshRenderer).sharedMesh;
            }
            else if (__instance.thisRend is MeshRenderer)
            {
                mesh = __instance.thisRend.GetComponent<MeshFilter>().sharedMesh;
            }

            if (mesh != null)
            {
                for (int i = 0; i < mesh.subMeshCount; i++)
                {
                    if (!__instance.subMeshesToIgnore.Contains(i))
                    {
                        ___cb.DrawRenderer(__instance.thisRend, __instance.radiantMat, i);
                    }
                }
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(EnemyIdentifier))]
    [HarmonyPatch("UpdateModifiers")]
    class UpdateModifiers
    {
        static bool Prefix(EnemyIdentifier __instance)
        {
            /*
            if (__instance.puppet)
            {
                __instance.radianceTier = 0;
                return true;
            }
            __instance.totalSpeedModifier = 1f;
            __instance.totalHealthModifier = 1f;
            __instance.totalDamageModifier = 1f;
            float damageRad = 0;
            if (speedRadiance.ContainsKey(__instance))
            {
                float speedRad = speedRadiance[__instance];
                if (idolSpeedRadiance.ContainsKey(__instance))
                {
                    speedRad += ConfigManager.CapBonuses.value ? Mathf.Min(ConfigManager.MaxSpeedBonus.value, idolSpeedRadiance[__instance]) : idolSpeedRadiance[__instance];
                }
                __instance.totalSpeedModifier *= (speedRad > 1f) ? __instance.speedBuffModifier * (0.75f + speedRad / 4f) : 1 + (speedRad * (__instance.speedBuffModifier - 1));
            }
            if (healthRadiance.ContainsKey(__instance))
            {
                float healthRad = healthRadiance[__instance];
                if (idolHealthRadiance.ContainsKey(__instance))
                {
                    healthRad += ConfigManager.CapBonuses.value ? Mathf.Min(ConfigManager.MaxHealthBonus.value, idolHealthRadiance[__instance]) : idolHealthRadiance[__instance];
                }
                __instance.totalHealthModifier *= (healthRad > 1f) ? __instance.healthBuffModifier * (0.75f + healthRad / 4f) : 1 + (healthRad * (__instance.healthBuffModifier - 1));
            }
            if (damageRadiance.ContainsKey(__instance))
            {
                damageRad = damageRadiance[__instance];
                if (idolDamageRadiance.ContainsKey(__instance))
                {
                    damageRad += ConfigManager.CapBonuses.value ? Mathf.Min(ConfigManager.MaxDamageBonus.value, idolDamageRadiance[__instance]) : idolDamageRadiance[__instance];
                }
            }

            if (damageRad > 0)
            {
                __instance.totalDamageModifier *= __instance.damageBuffModifier;
            }
            */
            return false;
        }
    }

    [HarmonyPatch(typeof(Deathcatcher))]
    [HarmonyPatch("RespawnPuppets")]
    class RadiantRespawn
    {
        static bool Prefix(Deathcatcher __instance, ref IEnumerator __result, ref List<CaughtEnemy> ___deadCaughtEnemies, ref EnemyIdentifier ___eid)
        {
            ___eid.UpdateBuffs();
            __result = RespawnPuppets(__instance, ___deadCaughtEnemies, ___eid);
            return false; // skip original
        }

        private static IEnumerator RespawnPuppets(Deathcatcher __instance, List<CaughtEnemy> ___deadCaughtEnemies, EnemyIdentifier ___eid)
        {
            if (!__instance.active || ___deadCaughtEnemies == null || ___deadCaughtEnemies.Count == 0)
            {
                yield break;
            }

            for (int i = ___deadCaughtEnemies.Count - 1; i >= 0; i--)
            {
                if (___deadCaughtEnemies[i] == null)
                {
                    ___deadCaughtEnemies.RemoveAt(i);
                }
                else if (___deadCaughtEnemies[i].puppet == null)
                {
                    SavedEnemy savedEnemy = ___deadCaughtEnemies[i].savedEnemy;
                    SpawnableInstance spawnableInstance = savedEnemy.Spawnable.InstantiateSpawnable(savedEnemy, __instance.transform.parent);
                    spawnableInstance.transform.position = ___deadCaughtEnemies[i].position;
                    spawnableInstance.transform.rotation = ___deadCaughtEnemies[i].rotation;
                    spawnableInstance.ApplyAlterOptions(new AlterOption[1]
                    {
                    new AlterOption
                    {
                        targetKey = "puppeted",
                        useBool = true,
                        boolValue = true
                    }
                    });
                    if (extraRadiance[___eid].speed > 0 || extraRadiance[___eid].health > 0 || extraRadiance[___eid].damage > 0)
                    {
                        EnemyIdentifier componentInChildren = spawnableInstance.GetComponentInChildren<EnemyIdentifier>(includeInactive: true);
                        float speedRad = extraRadiance[___eid].speed;
                        float healthRad = extraRadiance[___eid].health;
                        float damageRad = extraRadiance[___eid].damage;
                        if (startingRadiance.ContainsKey(___eid))
                        {
                            speedRad = ConfigManager.AdditiveRadiance.value ? speedRad + startingRadiance[___eid].speed : Mathf.Max(speedRad, startingRadiance[___eid].speed);
                            healthRad = ConfigManager.AdditiveRadiance.value ? healthRad + startingRadiance[___eid].health : Mathf.Max(healthRad, startingRadiance[___eid].health);
                            damageRad = ConfigManager.AdditiveRadiance.value ? damageRad + startingRadiance[___eid].damage : Mathf.Max(damageRad, startingRadiance[___eid].damage);
                        }
                        if ((bool)componentInChildren)
                        {
                            if (speedRad > 0) extraRadiance[componentInChildren].speed = speedRad;
                            if (healthRad > 0) extraRadiance[componentInChildren].health = healthRad;
                            if (extraRadiance[___eid].damage > 0) extraRadiance[componentInChildren].damage = damageRad;
                            var totalRadiance = ConfigManager.TierBehavior.value switch
                            {
                                ConfigManager.TierBehaviorOptions.Speed => speedRad,
                                ConfigManager.TierBehaviorOptions.Health => healthRad,
                                ConfigManager.TierBehaviorOptions.Damage => damageRad,
                                ConfigManager.TierBehaviorOptions.Highest => Mathf.Max(speedRad, healthRad, damageRad),
                                ConfigManager.TierBehaviorOptions.Average => (speedRad + healthRad + damageRad) / 3,
                                ConfigManager.TierBehaviorOptions.AverageTwo => (speedRad + healthRad + damageRad - Mathf.Min(speedRad, healthRad, damageRad)) / 2,
                                _ => Mathf.Max(speedRad, healthRad, damageRad),
                            };
                            newRadiance[componentInChildren] = totalRadiance;
                        }
                    }
                    ___deadCaughtEnemies[i].UpdatePuppet(spawnableInstance.gameObject);
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }
    }

    [HarmonyPatch(typeof(Idol))]
    [HarmonyPatch("Death")]
    class IdolDeath
    {
        static bool Prefix(Idol __instance, EnemyIdentifier ___eid, EnemyIdentifier ___target, LineRenderer ___beam, ref bool ___dead)
        {
            if (__instance.gameObject.name.EndsWith("exclude")) return true;
            ___eid.UpdateBuffs();
            float speedRad = extraRadiance[___eid].speed;
            float healthRad = extraRadiance[___eid].health;
            float damageRad = extraRadiance[___eid].damage;
            if (startingRadiance.ContainsKey(___eid))
            {
                speedRad = ConfigManager.AdditiveRadiance.value ? speedRad + startingRadiance[___eid].speed : Mathf.Max(speedRad, startingRadiance[___eid].speed);
                healthRad = ConfigManager.AdditiveRadiance.value ? healthRad + startingRadiance[___eid].health : Mathf.Max(healthRad, startingRadiance[___eid].health);
                damageRad = ConfigManager.AdditiveRadiance.value ? damageRad + startingRadiance[___eid].damage : Mathf.Max(damageRad, startingRadiance[___eid].damage);
            }
            ___eid.radianceTier = -1;
            float hp = ___eid.health;
            float maxhp;
            if (___target != null && !extraIdolRadiance.ContainsKey(___target))
            {
                Radiance radiance = new Radiance(0, 0, 0);
                extraIdolRadiance.Add(___target, radiance);
            }
            if (___eid.health == 999f) maxhp = healthRad + 1;
            else maxhp = (1000 * (healthRad + 1)) / hp;
            if (!ConfigManager.AdditiveIdols.value && ___target != null && (speedRad > 0 || damageRad > 0 || healthRad > 0))
            {
                if (speedRad > 0) extraIdolRadiance[___target].speed = Mathf.Max(speedRad, extraIdolRadiance[___target].speed);
                if (healthRad > 0) extraIdolRadiance[___target].health = Mathf.Max(healthRad, extraIdolRadiance[___target].health);
                if (damageRad > 0) extraIdolRadiance[___target].damage = Mathf.Max(damageRad, extraIdolRadiance[___target].damage);
                ___target.UpdateBuffs();
            }
            if (ConfigManager.ExtraHits.value && healthRad > 0)
            {
                if (speedRad > 0 && ConfigManager.AdditiveIdols.value)
                {
                    float num1 = speedRad / maxhp;
                    extraRadiance[___eid].speed -= num1;
                    if (extraRadiance[___eid].speed < 0f)
                    {
                        if (startingRadiance.ContainsKey(___eid)) startingRadiance[___eid].speed -= extraRadiance[___eid].speed;
                        extraRadiance[___eid].speed = 0f;
                    }
                    if (___target != null) extraIdolRadiance[___target].speed += num1;
                }
                if (damageRad > 0 && ConfigManager.AdditiveIdols.value)
                {
                    float num2 = damageRad / maxhp;
                    extraRadiance[___eid].damage -= num2;
                    if (extraRadiance[___eid].damage < 0f)
                    {
                        if (startingRadiance.ContainsKey(___eid)) startingRadiance[___eid].damage -= extraRadiance[___eid].damage;
                        extraRadiance[___eid].damage = 0f;
                    }
                    if (___target != null) extraIdolRadiance[___target].damage += num2;
                }
                for (int i = 0; i < 3; i++)
                {
                    GoreZone goreZone = GoreZone.ResolveGoreZone(__instance.transform);
                    GameObject gore = MonoSingleton<BloodsplatterManager>.Instance.GetGore(GoreType.Head, ___eid, false);
                    if (!gore)
                    {
                        break;
                    }
                    gore.transform.position = ___beam.transform.position;
                    gore.transform.SetParent(goreZone.goreZone, true);
                    gore.SetActive(true);
                    Bloodsplatter bloodsplatter;
                    if (gore.TryGetComponent<Bloodsplatter>(out bloodsplatter))
                    {
                        bloodsplatter.GetReady();
                    }
                }

                ___eid.health = 1000 * (healthRad / maxhp);
                float num = Mathf.Min(healthRad, 1);
                extraRadiance[___eid].health -= num;
                if (extraRadiance[___eid].health < 0f)
                {
                    if (startingRadiance.ContainsKey(___eid)) startingRadiance[___eid].health -= extraRadiance[___eid].health;
                    extraRadiance[___eid].health = 0f;
                }
                if (___target != null && ConfigManager.AdditiveIdols.value)
                {
                    extraIdolRadiance[___target].health += num;
                    ___target.UpdateBuffs();
                }
                ___eid.UpdateBuffs();
                ___dead = false;
                return false;
            }
            if (___target != null && ConfigManager.AdditiveIdols.value)
            {
                if (speedRad > 0)
                {
                    extraIdolRadiance[___target].speed += speedRad;
                    extraRadiance[___eid].speed = 0;
                    if (startingRadiance.ContainsKey(___eid)) startingRadiance[___eid].speed = 0;
                }
                if (damageRad > 0)
                {
                    extraIdolRadiance[___target].damage += damageRad;
                    extraRadiance[___eid].damage = 0;
                    if (startingRadiance.ContainsKey(___eid)) startingRadiance[___eid].damage = 0;
                }
                if (healthRad > 0)
                {
                    extraIdolRadiance[___target].health += healthRad;
                    extraRadiance[___eid].health = 0;
                    if (startingRadiance.ContainsKey(___eid)) startingRadiance[___eid].health = 0;
                }
                ___target.UpdateBuffs();
            }
            ___eid.speedBuff = false;
            ___eid.damageBuff = false;
            ___eid.healthBuff = false;
            return true;
        }
    }

    [HarmonyPatch(typeof(EnemyIdentifier))]
    [HarmonyPatch("ProcessDeath")]
    class AnyDeath
    {
        static void Postfix(EnemyIdentifier __instance)
        {
            if (extraRadiance.ContainsKey(__instance)) extraRadiance.Remove(__instance);
            if (startingRadiance.ContainsKey(__instance)) startingRadiance.Remove(__instance);
            if (extraIdolRadiance.ContainsKey(__instance)) extraIdolRadiance.Remove(__instance);
            if (newRadiance.ContainsKey(__instance)) newRadiance.Remove(__instance);
            if (currentRadiance.ContainsKey(__instance)) currentRadiance.Remove(__instance);
        }
    }
}