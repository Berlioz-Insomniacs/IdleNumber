using System;
using Dalamud.Game.Gui.Dtr;
using Dalamud.Plugin.Services;

namespace IdleNumero;

/// <summary>The entry in the game's server info bar (DTR bar): "Idle 4", tooltip with the kind of pose and the file.
/// Left click: drop-down menu to choose the idle. Right click: show / hide the frame.
/// The entry is created only once a pose can be read, with its text and shown from the start, and it is never hidden
/// through Shown: toolbars that copy the DTR entries (Umbra) build their slot when the entry appears and keep its
/// visibility from then on, so an entry born hidden and empty stayed an empty slot (v1.1). To hide it, it is removed;
/// it is created again when wanted.</summary>
public sealed class IdleDtr : IDisposable
{
    public const string Title = "Idle Number";

    private readonly Plugin plugin;
    private IDtrBarEntry? entry;
    private string lastText = "";
    private string lastTooltip = "";

    public IdleDtr(Plugin plugin)
    {
        this.plugin = plugin;
        Plugin.Framework.Update += OnUpdate;
    }

    private void OnClick(DtrInteractionEvent ev)
    {
        if (ev.ClickType == MouseClickType.Right)
            plugin.ToggleFrame();
        else
            plugin.Menu.RequestOpen();
    }

    private void OnUpdate(IFramework framework)
    {
        if (!plugin.Config.ShowInBar)
        {
            RemoveEntry();
            return;
        }
        var pose = Plugin.ClientState.IsLoggedIn ? IdleState.Read() : null;
        if (pose == null)
            return;                                     // keep the last text (the bar is not drawn out of the game)
        var (type, index) = pose.Value;
        var file = IdleState.DisplayName(plugin.Config, type, index);
        var kind = IdleState.Kind(type);
        var t = Loc.T;
        var text = plugin.Config.BarShowKind ? $"{t.IdleLabel(index)} · {kind}" : t.IdleLabel(index);
        var tooltip = (file == null ? kind : $"{kind} · {file}") + "\n" + t.TooltipClicks;
        if (entry == null)
        {
            entry = Plugin.DtrBar.Get(Title, text);
            entry.Tooltip = tooltip;
            entry.OnClick = OnClick;
            entry.Shown = true;
            lastText = text;
            lastTooltip = tooltip;
            return;
        }
        if (text != lastText)
        {
            entry.Text = text;
            lastText = text;
        }
        if (tooltip != lastTooltip)
        {
            entry.Tooltip = tooltip;
            lastTooltip = tooltip;
        }
    }

    private void RemoveEntry()
    {
        if (entry == null)
            return;
        entry.Remove();
        entry = null;
        lastText = "";
        lastTooltip = "";
    }

    public void Dispose()
    {
        Plugin.Framework.Update -= OnUpdate;
        RemoveEntry();
    }
}
