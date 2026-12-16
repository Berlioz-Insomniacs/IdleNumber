using System;
using System.Collections.Generic;
using Dalamud.Configuration;

namespace IdleNumero;

[Serializable]
public sealed class Configuration : IPluginConfiguration
{
    public const int CurrentVersion = 3;

    public int Version { get; set; } = CurrentVersion;

    /// <summary>Language of the plugin's texts (v3): "en", "fr" or "de"; null = Dalamud's UI language.</summary>
    public string? Language = null;

    /// <summary>The idle number is shown in the server info bar (v2).</summary>
    public bool ShowInBar = true;

    /// <summary>The bar entry also gives the kind of pose ("Idle 4 · Debout").</summary>
    public bool BarShowKind = false;

    /// <summary>The frame is shown. Off by default since v2: the server info bar replaces it.</summary>
    public bool Show = false;

    /// <summary>Locked: the frame can no longer be moved and clicks go through it.</summary>
    public bool Locked = false;

    /// <summary>Second line: kind of pose and animation file.</summary>
    public bool ShowDetail = true;

    public bool HideInCombat = false;

    /// <summary>Hide the frame while bound by duty (dungeons, raids...).</summary>
    public bool HideInDuty = false;

    /// <summary>Size of the number line.</summary>
    public float Scale = 1.6f;

    /// <summary>Background opacity, 0 = transparent.</summary>
    public float BgAlpha = 0.6f;

    /// <summary>Custom idle names (v1.3), per character since each one has its own idle mods:
    /// key "contentId:poseType:index" (IdleState.NameKey), value the name shown instead of the file (pose04...).</summary>
    public Dictionary<string, string> IdleNames = new();

    public void Save() => Plugin.PluginInterface.SavePluginConfig(this);
}
