# Dote-a-base
FFXIV plugin for seeing who you've doted and who's doted you. Ideal for when arriving/leaving events.

At an event in one of the cities? Use the scan range to reduce how many players you see to only those near you.

Done all your dotes after arriving somewhere? Use the Reset List button to clear everyone's status so you're ready for the next dote war!

## Hiding characters

Some people you just don't want in the list. Hold **Control** and the Target and Dote buttons are replaced by a crossed-out eye button ("Ignore character for now"). Click it while still holding Control to hide that character from the list. The ignorelist only lasts until the game or plugin is closed and is never saved. To bring everybody back, hold Control and press "Clear ignorelist" in the settings. Note that "Reset List" does not clear the ignorelist, and the status bar counter still counts dotes from hidden characters.

## Dote all

Hold **Control** and the filters are replaced by a **Dote all** button. It dotes everyone currently listed (within the scan range, passing the filters and not ignored), one after the other in the order shown. People shown as "I Doted" or "Mutual" are doted again, so hide those with the filters if you want to skip them. "Missed" entries are left out, as there is nobody there to dote.

The list is taken when you press the button, so later changes to the list, filters or range don't affect the run. Someone who has left, or who is no longer your target when it is their turn to be doted, is skipped. While the run is going, **Stop doting all** takes the place of the filters. Your previous target is restored after the last delay.

The delay between dotes can be set from 1 to 10 seconds in the settings (default 2.5), and a random extra of up to 250 ms is added each time. Dote all doesn't start in combat, duties, PvP, cutscenes or while changing areas, or if you haven't unlocked /dote, and a run is cancelled if one of these comes up.

## Styles and settings

Open the settings from the cogwheel in the title bar of the main window, or via the "Open Settings" button of Dote-a-base in Dalamud's Plugin Installer. The settings window lets you pick how the plugin looks:

- **Strawberry Milk** (default): a pink, light kawaii style with cat ears, hearts and a gingham panel.
- **Blackberry Milk**: the dark plum version of Strawberry Milk.
- **Hot Caramel Milk**: a warm, medium-to-dark style in caramel and cocoa.
- **Santa's Mistletoe Milk**: a Christmas style in snow white, holly red, mistletoe green and gold, with a Santa hat on the window. It is only available from 24 December 00:00 until 27 December 00:00 (your local time), every year.
- **Use Dalamud's default (boooring!!)**: no custom look; the plugin follows whatever theme you have set in Dalamud.

The custom styles are self-contained: they look the same whichever Dalamud theme, UI scale or font size you use, and they only affect Dote-a-base's own windows. The "Use custom font" option switches the rounded font used by these styles on or off (it follows Dalamud's font size setting, drawn slightly larger because its glyphs are small).

The settings window also has "Show entry in the server info bar" (on by default), which shows or hides the missed dotes counter at the top of the screen.

## Seasonal styles

Santa's Mistletoe Milk switches itself on when its season starts (24 December, 00:00), unless you use Dalamud's default, and switches back to the style you had before when the season ends (27 December, 00:00). You can pick another style during the season and it stays. If you don't want the automatic switch, turn off "Auto-switch to seasonal themes" in the settings; you can still pick a seasonal style by hand while it is available, and the switch back at the end still happens. Turning the option on again during the season switches right away.

## Installation

To download, go into Dalamud > Settings > Experimental > scroll down to "Custom Plugin Repositories" and add an entry for https://raw.githubusercontent.com/TenaciousDaveBlack/Dote-a-base/main/XIVPlugins/repo.json
You should then be able to find Dote-a-base in available plugins.

## Credits

The rounded font used by the custom styles is [M PLUS Rounded 1c](https://fonts.google.com/specimen/M+PLUS+Rounded+1c), licensed under the SIL Open Font License 1.1 (see `XIVPlugins/Dote-a-base/Assets/OFL.txt`).

AI was used for some initial code and realization of the additional UI themes, though almost all of this has been removed or heavily altered.
