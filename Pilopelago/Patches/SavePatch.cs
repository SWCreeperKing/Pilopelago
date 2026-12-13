using System.Globalization;
using HarmonyLib;
using Newtonsoft.Json;
using Pilopelago.CopyPastas;
using UnityEngine;

namespace Pilopelago.Patches;

[PatchAll]
public static class SavePatch
{
    public static string GameUUID = "none";
    public static Dictionary<string, string> Data = null;

    [HarmonyPatch(typeof(PlayerPrefs), "TrySetInt", typeof(string), typeof(int)), HarmonyPrefix]
    public static bool TrySetIntOverride(string key, int value, ref bool __result)
    {
        GetData();
        Data[key] = value.ToString();
        __result = true;
        return false;
    }

    [HarmonyPatch(typeof(PlayerPrefs), "TrySetFloat", typeof(string), typeof(float)), HarmonyPrefix]
    public static bool TrySetFloatOverride(string key, float value, ref bool __result)
    {
        GetData();
        Data[key] = value.ToString(CultureInfo.InvariantCulture);
        __result = true;
        return false;
    }

    [HarmonyPatch(typeof(PlayerPrefs), "TrySetSetString", typeof(string), typeof(string)), HarmonyPrefix]
    public static bool TrySetStringOverride(string key, string value, ref bool __result)
    {
        GetData();
        Data[key] = value;
        __result = true;
        return false;
    }

    [HarmonyPatch(typeof(PlayerPrefs), "GetInt", typeof(string), typeof(int)), HarmonyPrefix]
    public static bool GetIntOverride(string key, int defaultValue, ref int __result)
    {
        GetData();
        if (Data.TryGetValue(key, out var value) && int.TryParse(value, out var res)) __result = res;
        else
        {
            Data[key] = defaultValue.ToString();
            __result = defaultValue;
        }
        return false;
    }

    [HarmonyPatch(typeof(PlayerPrefs), "GetFloat", typeof(string), typeof(float)), HarmonyPrefix]
    public static bool GetFloatOverride(string key, float defaultValue, ref float __result)
    {
        GetData();
        if (Data.TryGetValue(key, out var value) && float.TryParse(value, out var res)) __result = res;
        else
        {
            Data[key] = defaultValue.ToString(CultureInfo.InvariantCulture);
            __result = defaultValue;
        }
        return false;
    }

    [HarmonyPatch(typeof(PlayerPrefs), "GetString", typeof(string), typeof(string)), HarmonyPrefix]
    public static bool GetStringOverride(string key, string defaultValue, ref string __result)
    {
        GetData();
        if (Data.TryGetValue(key, out var value)) __result = value;
        else __result = Data[key] = defaultValue;
        return false;
    }

    [HarmonyPatch(typeof(PlayerPrefs), "HasKey", typeof(string)), HarmonyPrefix]
    public static bool HasKeyOverride(string key, ref bool __result)
    {
        GetData();
        __result = Data.ContainsKey(key);
        return false;
    }

    [HarmonyPatch(typeof(PlayerPrefs), "DeleteKey", typeof(string)), HarmonyPrefix]
    public static bool DeleteKeyOverride(string key)
    {
        GetData();
        Core.Log.Msg($"Delete Key: [{key}]");
        Data.Remove(key);
        return false;
    }

    [HarmonyPatch(typeof(PlayerPrefs), "DeleteAll"), HarmonyPrefix]
    public static bool DeleteAllOverride()
    {
        GetData();
        // Core.Log.Error("WTF? THIS IS CALLED????? WHY PILO WHY??? [DeleteAll]");
        return false;
    }

    [HarmonyPatch(typeof(PlayerPrefs), "Save"), HarmonyPrefix]
    public static bool SaveOverride()
    {
        GetData();
        File.WriteAllText(GetSaveFile(), JsonConvert.SerializeObject(Data));
        return false;
    }

    public static void GetData()
    {
        if (Data is not null) return;
        var file = GetSaveFile();
        Data = File.Exists(file) ? JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file))
            : [];
    }

    public static string GetSaveFile()
    {
        var path = $"{Directory.GetCurrentDirectory()}/Archipelago/{GameUUID}";
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        return $"{path}/save.json";
    }
}