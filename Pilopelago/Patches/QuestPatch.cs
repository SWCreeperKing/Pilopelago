using HarmonyLib;
using Pilopelago.CopyPastas;

namespace Pilopelago.Patches;

// [PatchAll]
public static class QuestPatch
{
    [HarmonyPatch(typeof(QuestManager), "StartNewQuest"), HarmonyPrefix]
    public static void StartNewQuest(QuestManager __instance, QuestInfo questInfo)
    {
        if (questInfo is null) return;
        if (questInfo.IsSubQuest && !__instance.IsQuestStarted(questInfo.ParentQuest)) return;
        Core.Log.Msg($"Starting Quest: [{questInfo.name}]");
    }

    [HarmonyPatch(typeof(QuestManager), "CompleteQuest", typeof(ActiveQuest)), HarmonyPrefix]
    public static void CompleteQuest(ActiveQuest quest)
    {
        Core.Log.Msg($"Quest Completed: [{quest.Info.name}]");
    }
}