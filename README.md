# Jibbers Mod Manager

Made by **Dropin**.

The mod loader and mod manager for [Jibbers](https://store.steampowered.com/app/4314170/). Install it once, drag mods
in, press Play.

## Download

Get **Jibbers Mod Manager Installer.zip** from the [latest release](https://github.com/Bozzy-cmd/jibbers-mod-manager/releases/latest),
unzip it and run **Jibbers Mod Manager Installer.exe**. It finds Jibbers through Steam, puts the mod loader in the game
and adds Jibbers Mod Manager to your PC with a desktop shortcut.

Windows may say **"Windows protected your PC"** the first time, because the installer isn't signed yet. Click
**More info**, then **Run anyway**.

## Using it

- **Add a mod:** drag its `.dll` or `.zip` into the window, or press INSTALL MOD.
- **Switch mods on and off** in the list. With no mod switched on, Jibbers starts as the normal game.
- **Mod settings** are in the game: Options > MODS.
- **Play** from the app or from Steam, as usual.
- **Uninstall** removes the mod loader and the app. Your mods, saves and settings stay.

Only install mods from people you trust: a mod can do anything a program on your PC can.

## After a Jibbers update

Each Jibbers update needs a new version of the mod manager. Until it is out, the mod loader stays off and the game
runs normally. When the new version is out, the app shows **GET VERSION**: press it, then Install. **VERSIONS** lists
every version and marks the one that fits your game.

## Making mods

Mods for Jibbers Mod Manager are .NET 8 class libraries written in C#, with the whole Unity API and the game's own
classes. The mod kit comes with Jibbers Mod Manager. Start with the **[modding guide](docs/MODDING.md)** and the
**[example mods](examples)**.

---

Single-player mods only. Jibbers Mod Manager and Dropin are not made by, endorsed by or affiliated with the makers of
Jibbers. See [LICENSE.txt](LICENSE.txt).
