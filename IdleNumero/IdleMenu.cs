using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.Config;
using PoseType = FFXIVClientStructs.FFXIV.Client.Game.Control.EmoteController.PoseType;

namespace IdleNumero;

/// <summary>The drop-down menu opened by a left click on the server info bar entry: every idle of the current
/// posture (the current one highlighted), then the frame and the settings. It opens at the mouse, below it when the
/// bar is at the top of the screen, above it when the bar is at the bottom. A click outside closes it.
/// Right click on an idle: rename it (the name in brackets) in place; Enter saves, Escape cancels, an empty name
/// brings back the file name. Names are kept per character.</summary>
public sealed class IdleMenu
{
    private const string PopupId = "##IdleNumeroMenu";
    private static readonly Vector4 Grey = new(0.75f, 0.75f, 0.75f, 1f);

    private readonly Plugin plugin;
    private readonly PoseChanger changer;
    private volatile bool openRequested;

    private int editing = -1;
    private PoseType editingType;
    private string buffer = "";
    private bool focusEdit;

    public IdleMenu(Plugin plugin, PoseChanger changer)
    {
        this.plugin = plugin;
        this.changer = changer;
    }

    public void RequestOpen() => openRequested = true;

    public void Draw()
    {
        if (openRequested)
        {
            openRequested = false;
            editing = -1;
            var mouse = ImGui.GetMousePos();
            var below = mouse.Y < ImGui.GetIO().DisplaySize.Y / 2;
            ImGui.SetNextWindowPos(mouse + new Vector2(0, below ? 14 : -14), ImGuiCond.Always,
                                   new Vector2(0.5f, below ? 0f : 1f));
            ImGui.OpenPopup(PopupId);
        }
        if (!ImGui.BeginPopup(PopupId))
        {
            editing = -1;
            return;
        }

        var t = Loc.T;
        var pose = IdleState.Read();
        if (pose == null)
        {
            ImGui.TextUnformatted(t.NoCharacter);
            ImGui.EndPopup();
            return;
        }
        var config = plugin.Config;
        var (type, index) = pose.Value;
        if (editing >= 0 && editingType != type)
            editing = -1;
        ImGui.TextColored(Grey, string.Format(t.ChooseIdle, IdleState.Kind(type)));
        ImGui.Separator();
        var max = IdleState.MaxIndex(type);
        for (var i = 0; i <= max; i++)
        {
            var idx = (byte)i;
            if (editing == i)
            {
                DrawEditor(config, type, idx);
                continue;
            }
            var name = IdleState.DisplayName(config, type, idx);
            var label = name == null ? t.IdleLabel(i) : $"{t.IdleLabel(i)}   ({name})";
            if (changer.Target == i)
                label += "   ...";
            if (ImGui.Selectable($"{label}##idle{i}", i == index))
            {
                if (i != index)
                    changer.Request(type, idx);
                ImGui.CloseCurrentPopup();
            }
            if (ImGui.IsItemClicked(ImGuiMouseButton.Right) && IdleState.NameKey(type, idx) != null)
            {
                editing = i;
                editingType = type;
                buffer = IdleState.CustomName(config, type, idx) ?? "";
                focusEdit = true;
            }
        }
        ImGui.Separator();
        // the game's own option (Character Configuration > Control Settings > Character): the game itself cycles
        // the standing idles at random after its idle delay. A checkbox: clicking it keeps the menu open.
        if (Plugin.GameConfig.TryGet(UiConfigOption.IdleEmoteRandomType, out uint random))
        {
            var on = random != 0;
            if (ImGui.Checkbox($"{t.RandomPoses}##alterner", ref on))
                Plugin.GameConfig.Set(UiConfigOption.IdleEmoteRandomType, on ? 1u : 0u);
            ImGui.Separator();
        }
        if (ImGui.Selectable($"{(config.Show ? t.HideFrame : t.ShowFrame)}##cadre"))
        {
            plugin.ToggleFrame();
            ImGui.CloseCurrentPopup();
        }
        if (ImGui.Selectable($"{t.SettingsItem}##reglages"))
        {
            plugin.OpenSettings();
            ImGui.CloseCurrentPopup();
        }
        ImGui.TextColored(Grey, editing >= 0 ? t.EditHelp : t.RenameHelp);
        ImGui.EndPopup();
    }

    private void DrawEditor(Configuration config, PoseType type, byte index)
    {
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(Loc.T.IdleLabel(index));
        ImGui.SameLine();
        ImGui.SetNextItemWidth(ImGui.GetFontSize() * 14);
        if (focusEdit)
        {
            ImGui.SetKeyboardFocusHere();
            focusEdit = false;
        }
        var hint = IdleState.File(type, index) ?? "";
        if (ImGui.InputTextWithHint($"##nomidle{index}", hint, ref buffer, 64,
                                    ImGuiInputTextFlags.EnterReturnsTrue | ImGuiInputTextFlags.AutoSelectAll))
        {
            IdleState.SetCustomName(config, type, index, buffer);
            editing = -1;
        }
        else if (ImGui.IsKeyPressed(ImGuiKey.Escape))
        {
            editing = -1;
        }
    }
}
