using MelonLoader;
using Pilopelago.Archipelago;
using Pilopelago.CopyPastas;
using Pilopelago.Patches;
using UnityEngine;
using UnityEngine.SceneManagement;

[assembly: MelonInfo(typeof(Pilopelago.Core), "Pilopelago", "0.1.0", "SW_CreeperKing", null)]
[assembly: MelonGame("Mudita Games", "Pilo and the Holobook")]

namespace Pilopelago;

public class Core : MelonMod
{
    public const string BaseMapPath = "MAIN CAMERA/STELLARMAP/Menu/";
    public const string DataFolder = "Mods/SW_CreeperKing.Pilopelago/Data";
    public static APGui APGui = new();
    public static MelonLogger.Instance Log;
    public static string Scene;

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;

        HarmonySetup.Init(MelonAssembly.Assembly, HarmonyInstance);

        PandaClient.MemoryScanBlock = File.ReadAllLines($"{DataFolder}/memoryScanBlock.txt");
        PandaClient.LocationIdMap = File.ReadAllLines($"{DataFolder}/locationMap.txt").Select(l => l.Split('|'))
                                        .ToDictionary(arr => arr[1], arr => arr[0]);
        PandaClient.EssenceIdMap = File.ReadAllLines($"{DataFolder}/essenceMap.txt").Select(l => l.Split('|'))
                                       .ToDictionary(arr => arr[1], arr => arr[0]);
        PandaClient.Init();
        // KeyRegistry.TryAddKey(
        //     KeyCode.P, Key.P, () => SaveManager.SetKey(GLOBALS.GAME_KEYS.STICKER_SONAR_UNLOCK, 1674208609)
        // );
        // KeyRegistry.TryAddKey(
        //     KeyCode.M, Key.M, () =>
        //     {
        //         // var objs = Object.FindObjectsByType<ThingInfo>(FindObjectsSortMode.None);
        //         // // var objs = Object.FindObjectsOfType<Thing>();
        //         // var hashed = new HashSet<string>(objs.Select(t => t.name));
        //         // // var hashed = new HashSet<string>(objs.Select(t => t.INFO.name));
        //         // Log.Msg($"objs: [{objs.Length}] dupes: [{objs.Length - hashed.Count}]");
        //
        //         // var list = QuestManager.Instance.CurrentQuests.First(q => q.Info.name is "EXTRA2_C1_WithCat_ScanAllFlowers").Info.StickerListToComplete;
        //         // File.WriteAllLines($"GameData/list_{list.name}", list.ListOfStickers.Select(t => t.name));
        //     }
        // );

        Log.Msg("Initialized.");
    }

    public override void OnUpdate()
    {
        KeyRegistry.Update();
        if (Scene is "Ending_Credits") PandaClient.Client.TryGoal();
        if (Scene is "MainMenu")
        {
            GameObject.Find("CANVAS - MAIN MENU/menu/Credits/").SetActive(false);
            return;
        }
        PandaClient.Update();
    }

    public override void OnGUI()
    {
        if (Scene is "MainMenu") APGui.Render();
    }

    // MainMenu
    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        Scene = sceneName;
        Log.Msg($"Scene was Loaded: [{sceneName}]");

        // if (ScanPatch.ScanIdToName.Count == 0) return;
        // if (!Directory.Exists("GameData")) Directory.CreateDirectory("GameData");
        // if (LastScanSize != ScanPatch.ScanIdToName.Count)
        // {
        //     File.WriteAllLines("GameData/scanids.txt", ScanPatch.ScanIdToName.Select(kv => $"{kv.Key}|-|{kv.Value}"));
        //     LastScanSize = ScanPatch.ScanIdToName.Count;
        // }
        // if (LastEssenceScanSize == ScanPatch.ScanEssenceIdToName.Count) return;
        // File.WriteAllLines("GameData/scanessenceids.txt", ScanPatch.ScanEssenceIdToName.Select(kv => $"{kv.Key}|-|{kv.Value}"));
        // LastEssenceScanSize = ScanPatch.ScanEssenceIdToName.Count;
    }
    // public static int LastScanSize;
    // public static int LastEssenceScanSize;

    public static void OverrideSaveFile(string gameId = "none")
    {
        SavePatch.Data = null;
        SavePatch.GameUUID = gameId;
        SceneManager.LoadScene("MainMenu");
    }
}