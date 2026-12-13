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

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        Scene = sceneName;
    }

    public static void OverrideSaveFile(string gameId = "none")
    {
        SavePatch.Data = null;
        SavePatch.GameUUID = gameId;
        SceneManager.LoadScene("MainMenu");
    }
}