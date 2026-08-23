using BepInEx;
using HarmonyLib;
using UnityEngine.Rendering.PostProcessing;

namespace SkyHavenMotionBlurFix
{
    [BepInPlugin("net.skyhaven.motionblurfix", "SkyHaven Motion Blur Fix", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            Logger.LogInfo("SkyHaven Motion Blur Fix loaded.");
            var harmony = new Harmony("net.skyhaven.motionblurfix");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(PostProcessVolume))]
    internal static class MotionBlurDisablePatch
    {
        // Whenever a PostProcessVolume is enabled, force its MotionBlur effect off.
        // The game forces motion blur on; this makes it follow the in-game toggle instead.
        [HarmonyPatch("OnEnable")]
        [HarmonyPostfix]
        private static void DisableMotionBlur(PostProcessVolume __instance)
        {
            if (__instance == null || __instance.profile == null)
            {
                return;
            }
            if (__instance.profile.TryGetSettings<MotionBlur>(out var motionBlur))
            {
                motionBlur.active = false;
            }
        }
    }
}
