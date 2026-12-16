using System;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.System.String;
using FFXIVClientStructs.FFXIV.Client.UI;
using PoseType = FFXIVClientStructs.FFXIV.Client.Game.Control.EmoteController.PoseType;

namespace IdleNumero;

/// <summary>Switches to a chosen idle the way the game does: it sends the real /cpose command through the chat box
/// (so the change reaches the server and other players see it), as many times as needed to cycle from the current idle
/// to the wanted one, then checks CPoseState. If the idle is not reached one second later, it tries once more, then
/// gives up with a message (/cpose refused: mounted, in an emote, ...). It stops if the posture changes meanwhile.</summary>
public sealed unsafe class PoseChanger : IDisposable
{
    private const int MaxRounds = 2;

    private byte? target;
    private PoseType targetType;
    private int rounds;
    private DateTime checkAt;

    public byte? Target => target;

    public PoseChanger()
    {
        Plugin.Framework.Update += OnUpdate;
    }

    public void Request(PoseType type, byte index)
    {
        target = index;
        targetType = type;
        rounds = 0;
        checkAt = DateTime.MinValue;
    }

    private void OnUpdate(IFramework framework)
    {
        if (target is not { } wanted)
            return;
        var pose = Plugin.ClientState.IsLoggedIn ? IdleState.Read() : null;
        if (pose == null || pose.Value.Type != targetType || pose.Value.Index == wanted)
        {
            target = null;
            return;
        }
        if (DateTime.UtcNow < checkAt)
            return;
        if (rounds >= MaxRounds)
        {
            Plugin.Chat.PrintError(string.Format(Loc.T.CannotSwitch, wanted), "Idle Number");
            target = null;
            return;
        }
        var count = IdleState.MaxIndex(targetType) + 1;
        var steps = ((wanted - pose.Value.Index) % count + count) % count;
        for (var i = 0; i < steps; i++)
            SendCommand("/cpose");
        rounds++;
        checkAt = DateTime.UtcNow.AddSeconds(1);
    }

    private static void SendCommand(string command)
    {
        var message = Utf8String.FromString(command);
        UIModule.Instance()->ProcessChatBoxEntry(message);
        message->Dtor(true);
    }

    public void Dispose()
    {
        Plugin.Framework.Update -= OnUpdate;
    }
}
