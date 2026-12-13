using Archipelago.MultiClient.Net.Enums;
using CreepyUtil.Archipelago;
using CreepyUtil.Archipelago.ApClient;
using JetBrains.Annotations;
using Newtonsoft.Json;
using static Pilopelago.Archipelago.ItemHandler;

namespace Pilopelago.Archipelago;

public static class PandaClient
{
    public static string[] MemoryScanBlock = [];
    public static Dictionary<string, string> LocationIdMap = [];
    public static Dictionary<string, string> EssenceIdMap = [];
    public static ApClient Client = new(new TimeSpan(0, 1, 0));
    public static ApData Data = new();

    public static void Init()
    {
        if (File.Exists("ApConnection.json"))
        {
            Data = JsonConvert.DeserializeObject<ApData>(File.ReadAllText("ApConnection.json").Replace("\r", ""));
        }

        Client.OnConnectionLost += () => Core.Log.Error("Lost Connection to Ap");

        Client.OnConnectionEvent += _ =>
        {
            try
            {
                ItemsUnlocked.Clear();
                Core.OverrideSaveFile((string)Client.SlotData["uuid"]);
            }
            catch (Exception e) { Core.Log.Error(e); }
        };

        Client.ItemHandlerInitialized += handler => { handler.OnItemReceived += (item, _) => HandleItem(item); };
        Client.OnConnectionErrorReceived += (e, _) => Core.Log.Error(e);
    }

    [CanBeNull]
    public static string[] TryConnect(string addressPort, string password, string slotName)
    {
        var addressSplit = addressPort.Split(':');

        if (addressSplit.Length != 2) return ["Address Field is incorrect"];
        if (!int.TryParse(addressSplit[1], out var port)) return ["Port is incorrect"];

        var login = new LoginInfo(port, slotName, addressSplit[0], password);

        return Client.TryConnect(login, "Pilo and the Holobook", ItemsHandlingFlags.AllItems);
    }

    public static void SaveFile() => File.WriteAllText("ApConnection.json", JsonConvert.SerializeObject(Data));

    public static void Update()
    {
        try
        {
            if (Client is null) return;
            Client.UpdateConnection();

            if (!Client.IsConnected) return;
            Client.UpdateItemHandler();
        }
        catch (Exception e) { Core.Log.Error(e); }
    }

    public static void SendLocation(string loc)
    {
        if (Client is null || !Client.IsConnected) return;
        Client.SendLocation(loc);
    }
}