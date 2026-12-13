using HarmonyLib;
using Pilopelago.Archipelago;
using Pilopelago.CopyPastas;
using UnityEngine;

namespace Pilopelago.Patches;

[PatchAll]
public static class PlanetPatch
{
    public static Dictionary<PlanetScene.Planet, string> PlanetUnlocks = new()
    {
        [PlanetScene.Planet.RainySwamp] = "Island Unlock: Marsh of Darkness",
        [PlanetScene.Planet.SandDesert] = "Island Unlock: Vast Desert",
        [PlanetScene.Planet.Creature] = "Island Unlock: Mysterious Ecosystem",
        [PlanetScene.Planet.MotherPlanet] = "Island Unlock: Broken Planet",
    };

    [HarmonyPatch(typeof(PlanetButton), "OnClicked"), HarmonyPrefix]
    public static bool OnClicked(PlanetButton __instance, Vector3? clickPosition = null)
    {
        if (!PlanetUnlocks.TryGetValue(__instance.PlanetID, out var unlock)) return true;
        if (!ItemHandler.ItemsUnlocked.Contains(unlock)) return false;
        if (!SaveManager.GetKeyState(GLOBALS.GAME_KEYS.LAOUF_STICKERS_UNLOCK)) SaveManager.SetKey(GLOBALS.GAME_KEYS.LAOUF_STICKERS_UNLOCK, 1674208609);
        return true;
    }
}