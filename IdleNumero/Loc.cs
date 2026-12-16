namespace IdleNumero;

/// <summary>Every text the plugin shows, in English, French and German. The language is chosen in the settings
/// (Configuration.Language "en" / "fr" / "de"); when none is chosen yet, Dalamud's own UI language is used
/// (French or German if it is one of those, English otherwise). Plain ASCII quotes in English and German on purpose:
/// the ImGui font may lack the curly ones.</summary>
public static class Loc
{
    public static readonly string[] Codes = { "en", "fr", "de" };

    public static Strings T => Get(Code);

    /// <summary>The language in use: the one chosen in the settings, else Dalamud's.</summary>
    public static string Code
    {
        get
        {
            var chosen = Plugin.Instance?.Config.Language;
            if (chosen is "en" or "fr" or "de")
                return chosen;
            return FromDalamud();
        }
    }

    public static string FromDalamud()
    {
        var ui = Plugin.PluginInterface.UiLanguage ?? "";
        return ui.StartsWith("fr") ? "fr" : ui.StartsWith("de") ? "de" : "en";
    }

    public static Strings Get(string code) => code switch
    {
        "fr" => French,
        "de" => German,
        _ => English,
    };

    public static readonly Strings English = new()
    {
        LanguageName = "English",
        Idle = "Idle {0}",
        KindIdle = "Standing",
        KindWeaponDrawn = "Weapon drawn",
        KindSit = "Sitting (chair)",
        KindGroundSit = "Sitting on the ground",
        KindDoze = "Dozing",
        KindUmbrella = "Umbrella / parasol",
        KindAccessory = "Fashion accessory",
        BasePose = "base pose",
        TooltipClicks = "Left click: choose the idle\nRight click: show / hide the frame",
        NoCharacter = "No character.",
        ChooseIdle = "Choose the idle ({0})",
        ShowFrame = "Show the frame",
        HideFrame = "Hide the frame",
        SettingsItem = "Settings...",
        RenameHelp = "Right click on an idle: rename it",
        EditHelp = "Enter: save   Esc: cancel   (empty = original name)",
        CannotSwitch = "Cannot switch to idle {0} right now (/cpose refused?).",
        OnlyIdles = "There are only idles 0 to {0} for \"{1}\".",
        CommandHelp = "Show or hide the Idle Number frame. \"/idlenum 4\": switch to idle 4. " +
                      "\"/idlenum bar\": in the server info bar or not. \"/idlenum config\": settings. " +
                      "\"/idlenum en|fr|de\": language.",
        SettingsTitle = "Idle Number - settings",
        LanguageLabel = "Language",
        BarHeader = "Server info bar",
        ShowInBar = "Show the idle number in the server info bar",
        BarShowKind = "Add the kind of pose in the bar (\"Idle 4 · Standing\")",
        BarClicks = "In the bar: left click = choose the idle, right click = show / hide the frame.",
        BarPlace = "Its place in the bar is set in /xlsettings, \"Server Info Bar\" tab.",
        FrameHeader = "Frame",
        ShowFrameBox = "Show the frame",
        Lock = "Lock the frame (it no longer moves, clicks go through it)",
        ShowDetail = "Show the detail (kind of pose and animation file)",
        HideInCombat = "Hide in combat",
        HideInDuty = "Hide in instances (dungeons, raids...)",
        Size = "Number size",
        Opacity = "Background opacity",
        DragHint = "When unlocked, drag the frame to place it.",
        CmdFrame = "/idlenum: show or hide the frame   /idlenum bar: the server info bar",
        CmdIdle = "/idlenum 4: switch to idle 4   /idlenum config: these settings",
        CmdLang = "/idlenum en | fr | de: language",
    };

    public static readonly Strings French = new()
    {
        LanguageName = "Français",
        Idle = "Idle {0}",
        KindIdle = "Debout",
        KindWeaponDrawn = "Arme dégainée",
        KindSit = "Assis (chaise)",
        KindGroundSit = "Assis par terre",
        KindDoze = "Endormi",
        KindUmbrella = "Parapluie / ombrelle",
        KindAccessory = "Accessoire",
        BasePose = "pose de base",
        TooltipClicks = "Clic gauche : choisir l'idle\nClic droit : afficher / masquer le cadre",
        NoCharacter = "Aucun personnage.",
        ChooseIdle = "Choisir l'idle ({0})",
        ShowFrame = "Afficher le cadre",
        HideFrame = "Masquer le cadre",
        SettingsItem = "Réglages...",
        RenameHelp = "Clic droit sur un idle : le renommer",
        EditHelp = "Entrée : valider   Échap : annuler   (vide = nom d'origine)",
        CannotSwitch = "Impossible de passer à l'idle {0} pour le moment (/cpose refusé ?).",
        OnlyIdles = "Il n'y a que les idles 0 à {0} pour « {1} ».",
        CommandHelp = "Affiche ou masque le cadre d'Idle Number. « /idlenum 4 » : passer à l'idle 4. " +
                      "« /idlenum barre » : dans la barre d'info serveur ou non. « /idlenum config » : réglages. " +
                      "« /idlenum en|fr|de » : langue.",
        SettingsTitle = "Idle Number - réglages",
        LanguageLabel = "Langue",
        BarHeader = "Barre d'info serveur",
        ShowInBar = "Afficher le numéro d'idle dans la barre d'info serveur",
        BarShowKind = "Ajouter le type de pose dans la barre (« Idle 4 · Debout »)",
        BarClicks = "Dans la barre : clic gauche = choisir l'idle, clic droit = afficher / masquer le cadre.",
        BarPlace = "Sa place dans la barre se règle dans /xlsettings, onglet « Server Info Bar ».",
        FrameHeader = "Cadre",
        ShowFrameBox = "Afficher le cadre",
        Lock = "Verrouiller le cadre (ne bouge plus, les clics passent à travers)",
        ShowDetail = "Afficher le détail (type de pose et fichier d'animation)",
        HideInCombat = "Masquer en combat",
        HideInDuty = "Masquer en instance (donjons, raids...)",
        Size = "Taille du numéro",
        Opacity = "Opacité du fond",
        DragHint = "Déverrouillé, fais glisser le cadre pour le placer.",
        CmdFrame = "/idlenum : afficher ou masquer le cadre   /idlenum barre : la barre d'info serveur",
        CmdIdle = "/idlenum 4 : passer à l'idle 4   /idlenum config : ces réglages",
        CmdLang = "/idlenum en | fr | de : langue",
    };

    public static readonly Strings German = new()
    {
        LanguageName = "Deutsch",
        Idle = "Idle {0}",
        KindIdle = "Stehend",
        KindWeaponDrawn = "Waffe gezogen",
        KindSit = "Sitzend (Stuhl)",
        KindGroundSit = "Am Boden sitzend",
        KindDoze = "Dösend",
        KindUmbrella = "Regenschirm / Sonnenschirm",
        KindAccessory = "Accessoire",
        BasePose = "Grundhaltung",
        TooltipClicks = "Linksklick: Idle auswählen\nRechtsklick: Rahmen ein- / ausblenden",
        NoCharacter = "Kein Charakter.",
        ChooseIdle = "Idle auswählen ({0})",
        ShowFrame = "Rahmen einblenden",
        HideFrame = "Rahmen ausblenden",
        SettingsItem = "Einstellungen...",
        RenameHelp = "Rechtsklick auf ein Idle: umbenennen",
        EditHelp = "Enter: speichern   Esc: abbrechen   (leer = Originalname)",
        CannotSwitch = "Wechsel zu Idle {0} gerade nicht möglich (/cpose abgelehnt?).",
        OnlyIdles = "Für \"{1}\" gibt es nur die Idles 0 bis {0}.",
        CommandHelp = "Blendet den Rahmen von Idle Number ein oder aus. \"/idlenum 4\": zu Idle 4 wechseln. " +
                      "\"/idlenum leiste\": in der Serverinfoleiste anzeigen oder nicht. \"/idlenum config\": Einstellungen. " +
                      "\"/idlenum en|fr|de\": Sprache.",
        SettingsTitle = "Idle Number - Einstellungen",
        LanguageLabel = "Sprache",
        BarHeader = "Serverinfoleiste",
        ShowInBar = "Idle-Nummer in der Serverinfoleiste anzeigen",
        BarShowKind = "Haltungsart in der Leiste anzeigen (\"Idle 4 · Stehend\")",
        BarClicks = "In der Leiste: Linksklick = Idle auswählen, Rechtsklick = Rahmen ein- / ausblenden.",
        BarPlace = "Die Position in der Leiste stellst du in /xlsettings ein, Reiter \"Server Info Bar\".",
        FrameHeader = "Rahmen",
        ShowFrameBox = "Rahmen anzeigen",
        Lock = "Rahmen sperren (bewegt sich nicht mehr, Klicks gehen hindurch)",
        ShowDetail = "Details anzeigen (Haltungsart und Animationsdatei)",
        HideInCombat = "Im Kampf ausblenden",
        HideInDuty = "In Instanzen ausblenden (Dungeons, Raids...)",
        Size = "Größe der Nummer",
        Opacity = "Deckkraft des Hintergrunds",
        DragHint = "Entsperrt kannst du den Rahmen durch Ziehen platzieren.",
        CmdFrame = "/idlenum: Rahmen ein- oder ausblenden   /idlenum leiste: die Serverinfoleiste",
        CmdIdle = "/idlenum 4: zu Idle 4 wechseln   /idlenum config: diese Einstellungen",
        CmdLang = "/idlenum en | fr | de: Sprache",
    };
}

/// <summary>One language's texts. "{0}" / "{1}" are filled with string.Format.</summary>
public sealed class Strings
{
    public required string LanguageName;
    public required string Idle;
    public required string KindIdle, KindWeaponDrawn, KindSit, KindGroundSit, KindDoze, KindUmbrella, KindAccessory;
    public required string BasePose;
    public required string TooltipClicks;
    public required string NoCharacter, ChooseIdle, ShowFrame, HideFrame, SettingsItem, RenameHelp, EditHelp;
    public required string CannotSwitch, OnlyIdles, CommandHelp;
    public required string SettingsTitle, LanguageLabel;
    public required string BarHeader, ShowInBar, BarShowKind, BarClicks, BarPlace;
    public required string FrameHeader, ShowFrameBox, Lock, ShowDetail, HideInCombat, HideInDuty, Size, Opacity;
    public required string DragHint, CmdFrame, CmdIdle, CmdLang;

    public string IdleLabel(int index) => string.Format(Idle, index);
}
