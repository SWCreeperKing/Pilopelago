using HarmonyLib;
using Pilopelago.Archipelago;
using Pilopelago.CopyPastas;

namespace Pilopelago.Patches;

[PatchAll]
public static class ScanPatch
{
    // public static Dictionary<string, string> ScanIdToName = [];
    // public static Dictionary<string, string> ScanEssenceIdToName = [];

    // [HarmonyPatch(typeof(HolobookManager), "HoldThingInfoForFutureStick"), HarmonyPrefix]
    // public static void OnStickerAdded(ThingInfo thingInfo)
    // [HarmonyPatch(typeof(ThingInfo), "AddThisToHolobook"), HarmonyPrefix]
    // public static void OnStickerAdded(ThingInfo __instance)
    // [HarmonyPatch(typeof(EchantiRayon), "SampleTarget"), HarmonyPrefix]
    // public static void OnStickerAdded(EchantiRayon __instance)
    [HarmonyPatch(typeof(Thing), "OnScan"), HarmonyPrefix]
    public static void OnStickerAdded(Thing __instance)
    {
        var status = __instance.GetCurrentScanStatus();
        if (status is Thing.CurrentScanStatus.all_known) return;
        var info = __instance.INFO;
        // var id = $"{Core.Scene}={info.name}";

        // if (ScanIdToName.ContainsKey(id))
        // {
        //     Core.Log.Error($"Dupe Key?? [{id}]");
        //     return;
        // }
        //
        // ScanIdToName[id] = info.name;
        if (!PandaClient.LocationIdMap.TryGetValue(info.name, out var locationName))
        {
            if (info.name is "Sticker_Maliverne") return;
            Core.Log.Error($"Unknown Scanable: [{info.name}]!!!");
            return;
        }

        if (PandaClient.MemoryScanBlock.Contains(locationName)
            && !ItemHandler.ItemsUnlocked.Contains("Memory Scanner")) return;
        
        PandaClient.SendLocation(locationName);
        
        if (!ItemHandler.ItemsUnlocked.Contains("Essence Pump") || info.EssenceInfo is null
                                                                || info.EssenceInfo.name is "") return;
        
        if (!PandaClient.EssenceIdMap.TryGetValue(info.EssenceInfo.name, out var essenceLocation))
        {
            Core.Log.Error($"Unknown Scanable Essence: [{info.name}]:[{info.EssenceInfo.name}]");
            return;
        }
        
        PandaClient.SendLocation(essenceLocation);

        // if (ScanEssenceIdToName.ContainsKey(id))
        // {
        //     Core.Log.Error($"Dupe Essence Key?? [{id}]");
        //     return;
        // }
        //
        // ScanEssenceIdToName[id] = info.EssenceInfo.name;
    }
}