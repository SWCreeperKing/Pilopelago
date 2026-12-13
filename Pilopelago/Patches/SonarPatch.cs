using HarmonyLib;
using Pilopelago.CopyPastas;

namespace Pilopelago.Patches;

[PatchAll]
public static class SonarPatch
{
    [HarmonyPatch(typeof(StickerSonar), "Start"), HarmonyPostfix]
    public static void ExtendSonar(StickerSonar __instance) => __instance.RaycastDistance = 250;
}