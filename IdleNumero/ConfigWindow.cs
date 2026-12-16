using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace IdleNumero;

/// <summary>The settings, in the chosen language (English / Français / Deutsch, first line).</summary>
public sealed class ConfigWindow : Window
{
    private const string WindowId = "###IdleNumeroReglages";
    private readonly Plugin plugin;

    public ConfigWindow(Plugin plugin)
        : base(Loc.T.SettingsTitle + WindowId, ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        this.plugin = plugin;
    }

    public override void PreDraw()
    {
        WindowName = Loc.T.SettingsTitle + WindowId;
    }

    public override void Draw()
    {
        var c = plugin.Config;
        var t = Loc.T;
        var changed = false;

        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(t.LanguageLabel);
        ImGui.SameLine();
        ImGui.SetNextItemWidth(160);
        if (ImGui.BeginCombo("##langue", t.LanguageName))
        {
            foreach (var code in Loc.Codes)
            {
                if (ImGui.Selectable(Loc.Get(code).LanguageName, code == Loc.Code))
                    plugin.SetLanguage(code);
            }
            ImGui.EndCombo();
        }
        t = Loc.T;

        ImGui.Separator();
        ImGui.TextUnformatted(t.BarHeader);
        changed |= ImGui.Checkbox($"{t.ShowInBar}##barre", ref c.ShowInBar);
        changed |= ImGui.Checkbox($"{t.BarShowKind}##type", ref c.BarShowKind);
        ImGui.TextUnformatted(t.BarClicks);
        ImGui.TextUnformatted(t.BarPlace);

        ImGui.Separator();
        ImGui.TextUnformatted(t.FrameHeader);
        var show = c.Show;
        if (ImGui.Checkbox($"{t.ShowFrameBox}##cadre", ref show))
            plugin.SetFrameShown(show);

        changed |= ImGui.Checkbox($"{t.Lock}##verrou", ref c.Locked);
        changed |= ImGui.Checkbox($"{t.ShowDetail}##detail", ref c.ShowDetail);
        changed |= ImGui.Checkbox($"{t.HideInCombat}##combat", ref c.HideInCombat);
        changed |= ImGui.Checkbox($"{t.HideInDuty}##instance", ref c.HideInDuty);
        ImGui.SetNextItemWidth(220);
        changed |= ImGui.SliderFloat($"{t.Size}##taille", ref c.Scale, 1f, 4f, "%.1f");
        ImGui.SetNextItemWidth(220);
        changed |= ImGui.SliderFloat($"{t.Opacity}##opacite", ref c.BgAlpha, 0f, 1f, "%.2f");

        ImGui.Separator();
        ImGui.TextUnformatted(t.DragHint);
        ImGui.TextUnformatted(t.CmdFrame);
        ImGui.TextUnformatted(t.CmdIdle);
        ImGui.TextUnformatted(t.CmdLang);

        if (changed)
            c.Save();
    }
}
