using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Control;
using PoseType = FFXIVClientStructs.FFXIV.Client.Game.Control.EmoteController.PoseType;

namespace IdleNumero;

/// <summary>Reads the local player's current idle pose (EmoteController.CurrentPoseType and CPoseState).</summary>
public static unsafe class IdleState
{
    public readonly record struct Pose(PoseType Type, byte Index);

    public static Pose? Read()
    {
        var player = Plugin.Objects.LocalPlayer;
        if (player == null || player.Address == nint.Zero)
            return null;
        var chara = (Character*)player.Address;
        return new Pose(ReadType(chara), chara->EmoteController.CPoseState);
    }

    /// <summary>The kind of pose the player is in. In the base idle (no /cpose played yet, or after moving) the game
    /// leaves CurrentPoseType at 255 = none: then ask the game for the posture, with the function /cpose itself uses.
    /// It answers -1 when no pose is possible (mounted, in an emote...): then standing, or weapon drawn.</summary>
    private static PoseType ReadType(Character* chara)
    {
        var type = chara->EmoteController.CurrentPoseType;
        if (IsKnown(type))
            return type;
        var kind = chara->EmoteController.GetPoseKind();
        if (kind >= 0 && IsKnown((PoseType)kind))
            return (PoseType)kind;
        return chara->IsWeaponDrawn ? PoseType.WeaponDrawn : PoseType.Idle;
    }

    private static bool IsKnown(PoseType type) => type <= PoseType.AvalancheGatlingGun;

    /// <summary>The last valid idle index for this kind of pose (count - 1), from the game.</summary>
    public static byte MaxIndex(PoseType type)
        => IsKnown(type) ? EmoteController.GetAvailablePoses(type) : (byte)0;

    public static string Kind(PoseType type)
    {
        var t = Loc.T;
        return type switch
        {
            PoseType.Idle => t.KindIdle,
            PoseType.WeaponDrawn => t.KindWeaponDrawn,
            PoseType.Sit => t.KindSit,
            PoseType.GroundSit => t.KindGroundSit,
            PoseType.Doze => t.KindDoze,
            PoseType.Umbrella => t.KindUmbrella,
            PoseType.Accessory => t.KindAccessory,
            _ => type.ToString(),
        };
    }

    /// <summary>The animation file of the pose: index 0 is the base pose, n the file whose number is n
    /// (bt_common/emote/pose0n, s_pose0n, j_pose0n, l_pose0n).</summary>
    public static string? File(PoseType type, byte index)
    {
        var prefix = type switch
        {
            PoseType.Idle => "pose",
            PoseType.Sit => "s_pose",
            PoseType.GroundSit => "j_pose",
            PoseType.Doze => "l_pose",
            _ => null,
        };
        if (prefix == null)
            return null;
        return index == 0 ? Loc.T.BasePose : $"{prefix}{index:00}";
    }

    /// <summary>Key of a custom name: per character (content id), kind of pose and index. Null when no character.</summary>
    public static string? NameKey(PoseType type, byte index)
    {
        var id = Plugin.PlayerState.IsLoaded ? Plugin.PlayerState.ContentId : 0UL;
        return id == 0 ? null : $"{id:X16}:{(int)type}:{index}";
    }

    public static string? CustomName(Configuration config, PoseType type, byte index)
        => NameKey(type, index) is { } key && config.IdleNames.TryGetValue(key, out var name) ? name : null;

    /// <summary>Sets (or, when empty, removes) the custom name of an idle, and saves.</summary>
    public static void SetCustomName(Configuration config, PoseType type, byte index, string name)
    {
        if (NameKey(type, index) is not { } key)
            return;
        name = name.Trim();
        if (name.Length == 0)
            config.IdleNames.Remove(key);
        else
            config.IdleNames[key] = name;
        config.Save();
    }

    /// <summary>What is shown next to "Idle N": the custom name if there is one, else the animation file.</summary>
    public static string? DisplayName(Configuration config, PoseType type, byte index)
        => CustomName(config, type, index) ?? File(type, index);
}
