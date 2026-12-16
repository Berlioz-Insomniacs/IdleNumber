using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace IdleNumero;

/// <summary>Idle Number (formerly "Numéro d'idle", internal name IdleNumero kept for settings and the dev path): the number of the idle pose (/cpose) the player is in, in the server info bar (left click:
/// menu to choose the idle, right click: the floating frame) and in an optional small frame.</summary>
public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager Commands { get; private set; } = null!;
    [PluginService] internal static IObjectTable Objects { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static ICondition Condition { get; private set; } = null!;
    [PluginService] internal static IDtrBar DtrBar { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IChatGui Chat { get; private set; } = null!;
    [PluginService] internal static IPlayerState PlayerState { get; private set; } = null!;

    private const string Command = "/idlenum";

    public Configuration Config { get; }
    public IdleMenu Menu { get; }

    private readonly WindowSystem windows = new("IdleNumero");
    private readonly IdleWindow frame;
    private readonly ConfigWindow settings;
    private readonly PoseChanger changer;
    private readonly IdleDtr dtr;

    /// <summary>The running plugin, for the texts (Loc) to find the chosen language.</summary>
    internal static Plugin? Instance { get; private set; }

    public Plugin()
    {
        Config = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        Instance = this;
        if (Config.Version < Configuration.CurrentVersion)
        {
            if (Config.Version < 2)
            {
                // v1 had only the frame: the number now lives in the server info bar, the frame stays available
                Config.ShowInBar = true;
                Config.Show = false;
            }
            // up to v1.4 the plugin was in French only: keep French for those who already used it
            Config.Language ??= "fr";
            Config.Version = Configuration.CurrentVersion;
            Config.Save();
        }
        frame = new IdleWindow(Config) { IsOpen = Config.Show };
        settings = new ConfigWindow(this);
        windows.AddWindow(frame);
        windows.AddWindow(settings);
        changer = new PoseChanger();
        Menu = new IdleMenu(this, changer);

        RegisterCommand();
        PluginInterface.UiBuilder.Draw += DrawUi;
        PluginInterface.UiBuilder.OpenConfigUi += OpenSettings;
        PluginInterface.UiBuilder.OpenMainUi += ToggleFrame;
        dtr = new IdleDtr(this);
    }

    private void DrawUi()
    {
        windows.Draw();
        Menu.Draw();
    }

    public void SetFrameShown(bool shown)
    {
        frame.IsOpen = shown;
        Config.Show = shown;
        Config.Save();
    }

    public void ToggleFrame() => SetFrameShown(!frame.IsOpen);

    public void OpenSettings() => settings.IsOpen = true;

    /// <summary>Registers /idlenum with its help text in the current language.</summary>
    private void RegisterCommand()
    {
        if (commandRegistered)
            Commands.RemoveHandler(Command);
        commandRegistered = Commands.AddHandler(Command, new CommandInfo(OnCommand) { HelpMessage = Loc.T.CommandHelp });
    }

    private bool commandRegistered;

    /// <summary>Changes the language ("en", "fr", "de"): every text follows at once, the command help on the next
    /// frame (not from inside the command's own handler).</summary>
    public void SetLanguage(string code)
    {
        if (Config.Language == code)
            return;
        Config.Language = code;
        Config.Save();
        Framework.RunOnTick(RegisterCommand);
    }

    private void OnCommand(string command, string args)
    {
        var a = args.Trim().ToLowerInvariant();
        if (a is "config" or "cfg" or "settings" or "reglages" or "réglages" or "einstellungen")
            settings.Toggle();
        else if (a is "on" or "an")
            SetFrameShown(true);
        else if (a is "off" or "aus")
            SetFrameShown(false);
        else if (a is "barre" or "bar" or "leiste")
        {
            Config.ShowInBar = !Config.ShowInBar;
            Config.Save();
        }
        else if (a is "en" or "fr" or "de")
        {
            SetLanguage(a);
            Chat.Print(Loc.Get(a).LanguageName, "Idle Number");
        }
        else if (byte.TryParse(a, out var wanted))
            ChangeIdle(wanted);
        else
            ToggleFrame();
    }

    private void ChangeIdle(byte wanted)
    {
        var pose = IdleState.Read();
        if (pose == null)
            return;
        var max = IdleState.MaxIndex(pose.Value.Type);
        if (wanted > max)
        {
            Chat.PrintError(string.Format(Loc.T.OnlyIdles, max, IdleState.Kind(pose.Value.Type)), "Idle Number");
            return;
        }
        if (wanted != pose.Value.Index)
            changer.Request(pose.Value.Type, wanted);
    }

    public void Dispose()
    {
        dtr.Dispose();
        changer.Dispose();
        PluginInterface.UiBuilder.Draw -= DrawUi;
        PluginInterface.UiBuilder.OpenConfigUi -= OpenSettings;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleFrame;
        if (commandRegistered)
            Commands.RemoveHandler(Command);
        windows.RemoveAllWindows();
        Instance = null;
    }
}
