using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using Mods;
using UnityEngine;

namespace SkyHavenBalanceMod
{
    [BepInPlugin("net.skyhaven.balancemod", "SkyHaven Balance Mod", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        // Multiplier for the on-ground (landed) operational limit.
        public static float LandedLimitMultiplier = 2f;

        private void Awake()
        {
            Logger.LogInfo("SkyHaven Balance Mod loaded.");
            var harmony = new Harmony("net.skyhaven.balancemod");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(OperationalManager))]
    internal static class OperationalLimitPatch
    {
        // GetBaseOps returns OperationalManager.OpInfo (a struct) holding maxLanded (on-ground limit).
        // Doubling it here means every consumer (the live spawn gate and the UI readouts) sees x2,
        // while the underlying config stays untouched and reverting the plugin fully restores vanilla.
        [HarmonyPatch("GetBaseOps")]
        [HarmonyPostfix]
        private static void Postfix(ref OperationalManager.OpInfo __result)
        {
            if (Plugin.LandedLimitMultiplier != 1f)
            {
                __result.maxLanded = (int)Mathf.Round(__result.maxLanded * Plugin.LandedLimitMultiplier);
            }
        }
    }
}
