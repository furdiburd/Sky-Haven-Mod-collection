using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace SkyHavenBalanceMod
{
    [BepInPlugin("net.skyhaven.balancemod", "Sky Haven Balance Mod", "1.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ConfigEntry<float> LandedLimitMultiplier;

        private void Awake()
        {
            LandedLimitMultiplier = Config.Bind(
                "General",
                "LandedLimitMultiplier",
                4f,
                "Multiplier applied to the on-ground (landed) operational limit (the game's 'max ground airplane' cap).\n" +
                "e.g. 2 = double, 4 = quadruple. The game already enforces a base limit per time-of-day plus bonuses from the ATC/radar facilities you've built, so this scales whatever the current value would be.\n" +
                "Change it in this config file and restart the game (or press F3 in-game to reload BepInEx config).");
            // BepInEx 5 auto-saves config to BepInEx/config/net.skyhaven.balancemod.cfg
            Logger.LogInfo($"SkyHaven Balance Mod loaded. Landed limit multiplier = {LandedLimitMultiplier.Value}");
            var harmony = new Harmony("net.skyhaven.balancemod");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(OperationalManager))]
    internal static class OperationalLimitPatch
    {
        // GetBaseOps returns OperationalManager.OpInfo (a struct) holding maxLanded (on-ground limit).
        // Scaling it here means every consumer (the live spawn gate and the UI readouts) sees the
        // multiplied value, while the underlying config stays untouched and removing the plugin
        // fully restores vanilla.
        [HarmonyPatch("GetBaseOps")]
        [HarmonyPostfix]
        private static void Postfix(ref OperationalManager.OpInfo __result)
        {
            float mult = Plugin.LandedLimitMultiplier?.Value ?? 1f;
            if (mult != 1f)
            {
                __result.maxLanded = (int)Mathf.Round(__result.maxLanded * mult);
            }
        }
    }
}
