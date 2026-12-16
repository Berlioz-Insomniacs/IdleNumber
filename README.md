# Idle Number

<img src="IdleNumero/images/icon.png" width="128" align="right" alt="Idle Number icon">

**Show and choose your IDLE number in two clicks.**

A [Dalamud](https://github.com/goatcorp/Dalamud) plugin for FINAL FANTASY XIV: it shows the number of your current
idle pose (`/cpose`) in the server info bar, and lets you pick your idle from a menu.

## Features

- **"Idle 4" in the server info bar** (also in toolbars that copy it, such as Umbra). The tooltip gives the kind of
  pose (standing, weapon drawn, sitting on a chair, sitting on the ground, dozing) and the animation file
  (`pose04`, `s_pose02`...).
- **Left click: choose your idle.** The menu lists every idle of your current posture. Pick one and the plugin sends
  `/cpose` as many times as needed, just as if you typed it, so other players see the change.
- **"Randomize idle standing animation" on / off** right in the menu: the game's own option, which makes the game
  switch between your standing idles at random.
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
| `/idlenum` | settings (language, server info bar, frame) |
| `/idlenum [number]` | change idle, e.g. `/idlenum 4` (works in macros) |

## Français

Affiche et choisis ton numéro d'idle en deux clics. Le numéro de ton idle (`/cpose`) s'affiche dans la barre
d'info serveur. Clic gauche : menu pour choisir ton idle, avec la case « Alterner les poses aléatoirement ».
Clic droit sur un idle du menu : le renommer. Clic droit sur l'entrée : petit cadre flottant.
`/idlenum` : réglages. `/idlenum [numéro]` : changer d'idle.
Installation : `/xlsettings`, onglet **Experimental**, section **Custom Plugin Repositories** : colle l'adresse
ci-dessus, clique sur **+**, coche **Enabled**, puis **Save and Close**. Ensuite `/xlplugins`, cherche
**Idle Number** et installe-le. Langue : dans les réglages (`/idlenum`).
(Les noms des onglets peuvent être traduits selon la langue de Dalamud.)

## Deutsch

Zeige und wähle deine Idle-Nummer mit zwei Klicks. Die Nummer deiner Idle-Haltung (`/cpose`) erscheint in der
Serverinfoleiste. Linksklick: Menü zur Auswahl des Idles, mit dem Kästchen „Stehposenwechsel bei Untätigkeit
aktivieren“. Rechtsklick auf ein Idle im Menü: umbenennen. Rechtsklick auf den Eintrag: kleiner schwebender Rahmen.
`/idlenum`: Einstellungen. `/idlenum [Nummer]`: Idle wechseln.
Installation: `/xlsettings`, Reiter **Experimental**, Abschnitt **Custom Plugin Repositories**: die Adresse oben
einfügen, auf **+** klicken, **Enabled** anhaken, dann **Save and Close**. Danach `/xlplugins`, nach
**Idle Number** suchen und installieren. Sprache: in den Einstellungen (`/idlenum`).
(Die Namen der Reiter können je nach Dalamud-Sprache übersetzt sein.)

## Build

Needs XIVLauncher with Dalamud (API 15) installed: the project references the Dalamud
DLLs in `%APPDATA%\XIVLauncher\addon\Hooks\dev\`.

```
dotnet build IdleNumero/IdleNumero.csproj -c Release -p:Platform=x64
```

The plugin zip is written to `IdleNumero/bin/x64/Release/IdleNumero/latest.zip`.

Author: Berlioz
