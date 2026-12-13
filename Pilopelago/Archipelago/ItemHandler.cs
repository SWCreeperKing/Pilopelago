using Archipelago.MultiClient.Net.Models;

namespace Pilopelago.Archipelago;

public static class ItemHandler
{
    public static HashSet<string> ItemsUnlocked = [];
   
    public static Dictionary<string, GLOBALS.GAME_KEYS> ItemIds = new()
    {
        ["Sticker Sonar"] = GLOBALS.GAME_KEYS.STICKER_SONAR_UNLOCK,
        ["Essence Pump"] = GLOBALS.GAME_KEYS.ESSENCE_PUMP_UNLOCK,
        ["Tar Absorbtion"] = GLOBALS.GAME_KEYS.REPOUSSE_GOUDRON_UNLOCK,
        ["Memory Scanner"] = GLOBALS.GAME_KEYS.REVELE_SOUVENIR_UNLOCK,
    };
    
    public static void HandleItem(ItemInfo item)
    {
        if (item.ItemName is "Sticker") return;
        ItemsUnlocked.Add(item.ItemName);
        
        if (ItemIds.TryGetValue(item.ItemName, out var gameKey))
        {
            SaveManager.SetKey(gameKey, 1674208609);
        }
    }
}