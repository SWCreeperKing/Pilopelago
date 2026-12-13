using HarmonyLib;
using Pilopelago.CopyPastas;

namespace Pilopelago.Patches;

[PatchAll]
public static class ItemManipPatches
{
    // public static readonly GLOBALS.GAME_KEYS[] BlockedKeys = [GLOBALS.GAME_KEYS.ESSENCE_PUMP_UNLOCK, GLOBALS.GAME_KEYS.STICKER_SONAR_UNLOCK, ];
    public static readonly GLOBALS.GAME_KEYS[] BlockedKeys =
    [
        GLOBALS.GAME_KEYS.STICKER_SONAR_UNLOCK, GLOBALS.GAME_KEYS.ESSENCE_PUMP_UNLOCK,
        GLOBALS.GAME_KEYS.REPOUSSE_GOUDRON_UNLOCK, GLOBALS.GAME_KEYS.REVELE_SOUVENIR_UNLOCK
    ];

    [HarmonyPatch(typeof(SaveManager), "SetKey"), HarmonyPrefix]
    public static bool BlockSetKey(GLOBALS.GAME_KEYS key, ref int value)
    {
        if (BlockedKeys.Contains(key) && value is not 1674208609)
        {
            Core.Log.Msg($"Vanilla key blocked: [{key}]");
            return false;
        }
        if (value is 1674208609) value = 1;
        Core.Log.Msg($"Set key [{key}] to [{value}]");
        return true;
    }
}