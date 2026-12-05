using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace forcerad
{
    internal class EnemyMultiplier
    {
        public static Dictionary<int, List<EnemyIdentifier>> clones = [];

        [HarmonyPatch(typeof(EnemyIdentifier))]
        [HarmonyPatch("Start")]
        class CloneEnemies
        {
            static void Prefix(ref EnemyIdentifier __instance)
            {
                if (ConfigManager.EnemyMultiplier.value > 1 && !__instance.puppet && __instance.enemyType != EnemyType.Deathcatcher)
                {
                    if (!__instance.gameObject.name.Contains("duplicate"))
                    {
                        clones.Add(__instance.GetInstanceID(), []);
                        for (int i = 0; i < ConfigManager.EnemyMultiplier.value - 1; i++)
                        {
                            GameObject obj = GameObject.Instantiate(__instance.gameObject, __instance.transform.parent);
                            obj.name = __instance.gameObject.name + $"duplicate{i}";
                            obj.transform.position = __instance.transform.position;
                            if (__instance.enemyType == EnemyType.Idol) obj.transform.position += new Vector3(0f, (i + 1) * 2f, 0f);
                            if (obj.TryGetComponent<EnemyIdentifier>(out var eid))
                            {
                                obj.name += $"_iid:{eid.GetInstanceID()}";
                                clones[__instance.GetInstanceID()].Add(eid);
                                clones.Add(eid.GetInstanceID(), __instance);
                            }
                        }
                        __instance.gameObject.name += "duplicated" + __instance.GetInstanceID().ToString();
                    }
                    else if (!clones.ContainsKey(__instance.GetInstanceID()))
                    {
                        if (__instance.gameObject.name.Contains("duplicated"))
                        {
                            int oldid = Int32.Parse(__instance.gameObject.name.Split("duplicated")[1]);
                            foreach (EnemyIdentifier clone in clones[oldid])
                            {
                                clones[clone.GetInstanceID()][0] = __instance;
                                Console.WriteLine($"clone {clone.gameObject.name} dictionary rewritten");
                            }
                            clones.Add(__instance.GetInstanceID(), []);
                            __instance.gameObject.name = __instance.gameObject.name.Split(oldid.ToString())[0] + __instance.GetInstanceID();
                            Console.WriteLine($"copied {clones[oldid].Count} clones from {oldid} to {__instance.gameObject.name}");
                        }
                        else
                        {
                            int oldid = Int32.Parse(__instance.gameObject.name.Split("_iid:")[1]);
                            __instance.gameObject.name = __instance.gameObject.name.Split(oldid.ToString())[0] + __instance.GetInstanceID();
                            EnemyIdentifier parent = clones[oldid][0];
                            clones[parent.GetInstanceID()].Add(__instance);
                            clones.Add(__instance.GetInstanceID(), parent);
                            Console.WriteLine($"copied clone {__instance.gameObject.name} to parent {parent.gameObject.name}, oldid {oldid}");
                        }
                    }
                }
            }
        }
        /*
        [HarmonyPatch(typeof(EnemyIdentifier))]
        [HarmonyPatch("Bless")]
        class FixBless
        {
            static void Postfix(ref EnemyIdentifier __instance)
            {
                if (!__instance.gameObject.name.Contains("duplicated")) return;
                if (!clones.ContainsKey(__instance.GetInstanceID()))
                {
                    __instance.Invoke("Bless", 0.1f);
                    return;
                }
                for (int i = 0; i < clones[__instance.GetInstanceID()].Count; i++)
                {
                    EnemyIdentifier? targetClone = clones[__instance.GetInstanceID()][i];
                    if (targetClone != null && !targetClone.dead)
                    {
                        targetClone.blessed = true;
                    }
                }
            }
        }
        [HarmonyPatch(typeof(EnemyIdentifier))]
        [HarmonyPatch("Unbless")]
        class FixUnbless
        {
            static void Postfix(ref EnemyIdentifier __instance)
            {
                if (!__instance.gameObject.name.Contains("duplicated") || __instance.dead || __instance == null) return;
                if (!clones.ContainsKey(__instance.GetInstanceID()))
                {
                    __instance.Invoke("Unbless", 0.1f);
                    return;
                }
                Console.WriteLine($"unblessing {__instance.gameObject.name}");
                for (int i = 0; i < clones[__instance.GetInstanceID()].Count; i++)
                {
                    EnemyIdentifier? targetClone = clones[__instance.GetInstanceID()][i];
                    if (targetClone != null && !targetClone.dead)
                    {
                        Console.WriteLine($"clone found: {targetClone.gameObject.name}");
                        targetClone.blessed = false;
                        foreach (GameObject blessingGlow in targetClone.blessingGlows) UnityEngine.Object.Destroy(blessingGlow);
                        targetClone.blessingGlows.Clear();
                    }
                    else Console.WriteLine($"clone {i} is null");
                }
            }
        }
        */
        [HarmonyPatch(typeof(Idol))]
        [HarmonyPatch("ChangeTarget")]
        class IdolTarget
        {
            static void Postfix(Idol __instance, ref EnemyIdentifier ___eid, ref EnemyIdentifier ___target)
            {
                if (___eid == null || !___eid.name.Contains("duplicated")) return;
                if (clones.ContainsKey(___eid.GetInstanceID()) && ___target != null)
                {
                    Console.WriteLine($"{___eid.gameObject.name} switching targets");
                    Console.WriteLine($"has {clones[___eid.GetInstanceID()].Count} clones");
                    for (int i = 0; i < clones[___eid.GetInstanceID()].Count; i++)
                    {
                        EnemyIdentifier? targetClone = clones[___target.GetInstanceID()][i];
                        if (targetClone != null && !targetClone.dead)
                        {
                            Console.WriteLine($"clone found: {targetClone.gameObject.name}");
                            clones[___eid.GetInstanceID()][i].idol.ChangeOverrideTarget(targetClone);
                        }
                    }
                }
            }
        }
        [HarmonyPatch(typeof(ActivateNextWave))]
        [HarmonyPatch("Awake")]
        class ExtraEnemies
        {
            static void Postfix(ref ActivateNextWave __instance)
            {
                if (ConfigManager.EnemyMultiplier.value > 1)
                {
                    if (__instance.enemyCount < 10000)
                    {
                        int enemies = 0;
                        int deathmarkers = 0;
                        foreach (EnemyIdentifier enemy in __instance.gameObject.GetComponentsInChildren<EnemyIdentifier>(true))
                        {
                            enemies++;
                            Console.WriteLine(enemy.enemyType);
                        }
                        foreach (DeathMarker deathMarker in __instance.gameObject.GetComponentsInChildren<DeathMarker>(true))
                        {
                            deathmarkers++;
                            Console.WriteLine(deathMarker.gameObject.name);
                        }
                        Console.WriteLine($"wave {__instance.name} has {__instance.enemyCount} kills, {enemies} enemies and {deathmarkers} deathmarkers");
                        __instance.enemyCount *= ConfigManager.EnemyMultiplier.value;
                        foreach (MaliciousFace maurice in __instance.gameObject.GetComponentsInChildren<MaliciousFace>(true)) __instance.enemyCount -= (ConfigManager.EnemyMultiplier.value - 1);
                        foreach (Deathcatcher deathcatcher in __instance.gameObject.GetComponentsInChildren<Deathcatcher>(true)) __instance.enemyCount -= (ConfigManager.EnemyMultiplier.value - 1);
                        __instance.enemyCount += 10000;
                    }
                }
            }
        }
        [HarmonyPatch(typeof(ActivateNextWave))]
        [HarmonyPatch("AddDeadEnemy")]
        class print
        {
            static void Postfix(ref ActivateNextWave __instance)
            {
                if (ConfigManager.EnemyMultiplier.value > 1) Console.WriteLine($"{__instance.name} dead enemies: {__instance.deadEnemies} enemy count: {__instance.enemyCount % 10000}");
            }
        }
        [HarmonyPatch(typeof(DeathMarker))]
        [HarmonyPatch("OnEnable")]
        class FixDeathmarkers
        {
            static bool Prefix(ref ActivateNextWave __instance)
            {
                if (ConfigManager.EnemyMultiplier.value <= 1) return true;
                if (!__instance.activated)
                {
                    __instance.activated = true;
                    for (int i = 0; i < ConfigManager.EnemyMultiplier.value; i++) __instance.GetComponentInParent<ActivateNextWave>().AddDeadEnemy();
                }
                return false;
            }
        }
        [HarmonyPatch(typeof(ActivateNextWave))]
        [HarmonyPatch("FixedUpdate")]
        class Fix
        {
            static bool Prefix(ref ActivateNextWave __instance)
            {
                if (ConfigManager.EnemyMultiplier.value <= 1) return true;
                if (__instance.deadEnemies < 0)
                {
                    __instance.deadEnemies = 0;
                }

                if (__instance.activated || __instance.deadEnemies < __instance.enemyCount % 10000)
                {
                    return false;
                }

                __instance.activated = true;
                if (!__instance.lastWave)
                {
                    if (__instance.toActivate.Length != 0)
                    {
                        GameObject[] array = __instance.toActivate;
                        foreach (GameObject gameObject in array)
                        {
                            if (gameObject != null)
                            {
                                gameObject.SetActive(value: true);
                            }
                        }
                    }

                    if (__instance.doors.Length != 0)
                    {
                        Door[] array2 = __instance.doors;
                        foreach (Door door in array2)
                        {
                            if (door != null)
                            {
                                door.Unlock();
                            }
                        }
                    }

                    __instance.Invoke("SpawnEnemy", (!__instance.noActivationDelay) ? 1 : 0);
                }
                else
                {
                    __instance.Invoke("EndWaves", (!__instance.noActivationDelay) ? 1 : 0);
                    if (!__instance.forEnemies)
                    {
                        MonoSingleton<TimeController>.Instance.SlowDown(0.15f);
                    }
                }
                return false;
            }
        }
    }
}