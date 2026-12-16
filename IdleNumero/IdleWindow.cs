using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Interface.Windowing;

namespace IdleNumero;

/// <summary>The small frame with the idle number.</summary>
public sealed class IdleWindow : Window
{
    private const ImGuiWindowFlags BaseFlags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize |
                                              ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoScrollbar |
                                              ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoFocusOnAppearing |
                                              ImGuiWindowFlags.NoNav | ImGuiWindowFlags.NoDocking;

    private static readonly Vector4 Grey = new(0.75f, 0.75f, 0.75f, 1f);
    private readonly Configuration config;

    public IdleWindow(Configuration config) : base("Idle Number###IdleNumeroCadre", BaseFlags)
    {
        this.config = config;
        RespectCloseHotkey = false;
        DisableWindowSounds = true;
        AllowPinning = false;
        AllowClickthrough = false;
        Position = new Vector2(200, 200);
        PositionCondition = ImGuiCond.FirstUseEver;
    }

    public override bool DrawConditions()
    {
        if (!Plugin.ClientState.IsLoggedIn || Plugin.Objects.LocalPlayer == null)
            return false;
        if (config.HideInCombat && Plugin.Condition[ConditionFlag.InCombat])
            return false;
        if (config.HideInDuty && Plugin.Condition[ConditionFlag.BoundByDuty])
            return false;
        return true;
    }

    public override void PreDraw()
    {
        Flags = config.Locked ? BaseFlags | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoInputs : BaseFlags;
        BgAlpha = config.BgAlpha;
    }

    public override void Draw()
    {
        var pose = IdleState.Read();
        if (pose == null)
            return;
        var (type, index) = pose.Value;
        ImGui.SetWindowFontScale(config.Scale);
        ImGui.TextUnformatted(Loc.T.IdleLabel(index));
        ImGui.SetWindowFontScale(1f);
        if (config.ShowDetail)
        {
            var file = IdleState.DisplayName(config, type, index);
            ImGui.TextColored(Grey, file == null ? IdleState.Kind(type) : $"{IdleState.Kind(type)} · {file}");
        }
    }
}
