# Idle Number

<img src="IdleNumero/images/icon.png" width="128" align="right" alt="Idle Number icon">

A [Dalamud](https://github.com/goatcorp/Dalamud) plugin for FINAL FANTASY XIV: it shows the number of your current
idle pose (`/cpose`) in the server info bar, and lets you pick your idle from a menu.

## Features

- **"Idle 4" in the server info bar** (also in toolbars that copy it, such as Umbra). The tooltip gives the kind of
  pose (standing, weapon drawn, sitting on a chair, sitting on the ground, dozing) and the animation file
  (`pose04`, `s_pose02`...).
- **Left click: choose your idle.** The menu lists every idle of your current posture. Pick one and the plugin sends
  `/cpose` as many times as needed, just as if you typed it, so other players see the change.
- **Your own names.** In the menu, right click on an idle to rename it (Enter saves, Esc cancels, empty = original
  name). Names are saved per character.
- **Right click: a small floating frame** with the number (lockable, size and opacity settings, can hide in combat
  or in instances).
- **English, French and German.**

## Install

1. In game, type `/xlsettings` and open the **Experimental** tab.
2. Under **Custom Plugin Repositories**, paste this address, click **+**, make sure **Enabled** is ticked, then
   **Save and Close**:
   ```
   https://raw.githubusercontent.com/Berlioz-Insomniacs/IdleNumber/main/repo.json
   ```
3. Type `/xlplugins`, search for **Idle Number** and install it.

## Commands

| Command | Effect |
|---|---|
| `/idlenum` | show or hide the frame |
| `/idlenum 4` | switch to idle 4 (works in macros) |
| `/idlenum bar` | show the number in the server info bar or not |
| `/idlenum config` | settings |
| `/idlenum en` / `fr` / `de` | language |

## Français

Affiche le numéro de ton idle (`/cpose`) dans la barre d'info serveur. Clic gauche : menu pour choisir ton idle.
Clic droit sur un idle du menu : le renommer. Clic droit sur l'entrée : petit cadre flottant.
Installation : `/xlsettings`, onglet **Experimental**, section **Custom Plugin Repositories** : colle l'adresse
ci-dessus, clique sur **+**, coche **Enabled**, puis **Save and Close**. Ensuite `/xlplugins`, cherche
**Idle Number** et installe-le. Langue : `/idlenum fr` ou dans les réglages.
(Les noms des onglets peuvent être traduits selon la langue de Dalamud.)

## Deutsch

Zeigt die Nummer deiner Idle-Haltung (`/cpose`) in der Serverinfoleiste. Linksklick: Menü zur Auswahl des Idles.
Rechtsklick auf ein Idle im Menü: umbenennen. Rechtsklick auf den Eintrag: kleiner schwebender Rahmen.
Installation: `/xlsettings`, Reiter **Experimental**, Abschnitt **Custom Plugin Repositories**: die Adresse oben
einfügen, auf **+** klicken, **Enabled** anhaken, dann **Save and Close**. Danach `/xlplugins`, nach
**Idle Number** suchen und installieren. Sprache: `/idlenum de` oder in den Einstellungen.
(Die Namen der Reiter können je nach Dalamud-Sprache übersetzt sein.)

## Build

Needs XIVLauncher with Dalamud (API 15) installed: the project references the Dalamud
DLLs in `%APPDATA%\XIVLauncher\addon\Hooks\dev\`.

```
dotnet build IdleNumero/IdleNumero.csproj -c Release -p:Platform=x64
```

The plugin zip is written to `IdleNumero/bin/x64/Release/IdleNumero/latest.zip`.

Author: Berlioz
