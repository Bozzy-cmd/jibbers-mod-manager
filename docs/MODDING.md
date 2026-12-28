# Making mods for Jibbers Mod Manager

A mod is a .NET 8 class library (a `.dll`) that Jibbers Mod Manager loads into the game. You write it in C# with the
whole Unity API and the game's own classes, like a script in a Unity project.

## What you need

- Jibbers with Jibbers Mod Manager installed (the mod kit comes with it, in `<Jibbers>\JibbersModManager`).
- The [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- Any editor: Visual Studio, VS Code or Rider.

## Your first mod

1. Make a folder, `MyMod`, with this `MyMod.csproj` (change the path if Jibbers is somewhere else):

   ```xml
   <Project Sdk="Microsoft.NET.Sdk">
     <PropertyGroup><TargetFramework>net8.0</TargetFramework></PropertyGroup>
     <Import Project="C:\Program Files (x86)\Steam\steamapps\common\Jibbers\JibbersModManager\JibbersModManager.props" />
   </Project>
   ```

   `JibbersModManager.props` references Jibbers Mod Manager and every game and Unity library (never copied into your
   build: players have them), and copies your mod into the game's `Mods` folder after each build. Close the game
   before building, or the copy fails; `dotnet build -p:ModManagerInstall=false` builds without copying.

2. Add `MyMod.cs` (the code below), then run `dotnet build` in the folder.
3. Start Jibbers (from Steam or the app). Your mod's lines are in `jibbers_mod_manager.log`, next to `Jibbers.exe`.

Working examples: [NightLights](../examples/NightLights) (coloured lights on every lift: settings, scenes, waiting,
making objects) and [SpinCam](../examples/SpinCam) (F9 turns the camera around the rider: a hook on a game method,
the game's events, keys, drawing on screen).

## The mod kit

**Code:**

```csharp
using JibbersModManager;
using UnityEngine;

[assembly: ModInfo("My Mod", "1.0.0", "me")]

public sealed class MyMod : Mod
{
    Setting<bool> _loud;

    public override void OnLoad()                        // once, at startup
    {
        _loud = Settings.Add("Loud", false, "Loud mode");  // kept in UserData\JibbersModManager\Settings.cfg
        GameEvents.On<Il2Cpp.KnockoutEvent>(() => Log.Info("crash!"));
    }
    public override void OnSceneLoaded(int index, string name) => Log.Info("scene " + name);
    public override void OnUpdate() { }                  // every frame; also OnLateUpdate, OnFixedUpdate
    public override void OnGUI() => GUI.Label(new Rect(20, 20, 200, 30), "hello");
}
```

- **Events:** `OnLoad`, `OnGameReady` (first frame of the game), `OnUpdate`, `OnLateUpdate`, `OnFixedUpdate`,
  `OnGUI`, `OnSceneLoaded`, `OnSceneUnloaded`. Override only what you use. One mod failing never stops another.
- **Log:** `Log.Info/Warn/Error` writes `[My Mod] ...` to `jibbers_mod_manager.log` in the game folder.
- **Settings:** `Settings.Add(key, default, label, description, hidden)` gives a `Setting<T>` (`Value`, `Default`,
  `Changed` with old and new value, `Reset()`); `Settings.Save()` writes them. Players change them in the game:
  **Options > MODS** (main menu and the phone) has every mod's settings in the game's own rows: `bool` = on/off,
  `float`/`double`/`int` = slider, an `enum` = a choice, `string` = a text field. `.Range(min, max, step)` sets a
  slider's ends (without it they are guessed from the default), `.Choices("A", "B")` makes a string a choice,
  `hidden: true` keeps one off the page (still in Settings.cfg). Changes there are saved by themselves and raise
  `Changed`.
- **Routines:** `StartRoutine(IEnumerator)` gives a handle for `StopRoutine`; `yield return null` = next frame;
  `WaitForSeconds`, `WaitForSecondsRealtime`, `WaitUntil` and `WaitWhile` work as in Unity; `WaitForEndOfFrame` and
  `WaitForFixedUpdate` wait one frame. The loading screen is a
  scene too: stop a routine still waiting for the previous scene (see NightLights).
- **The game's events:** `GameEvents.On<T>(handler)` for the game's events that carry no values (`KnockoutEvent`,
  `RespawnEvent`, `EnterReplayEvent`, `ExitReplayEvent`, ...). For events with values, hook the method that raises them.
- **Hooks:** run your code before or after one of the game's methods.
  ```csharp
  Hooks.After(Hooks.Find(typeof(Il2Cpp.FollowCam), "LateUpdate"), AfterCamera);
  static void AfterCamera(Il2Cpp.FollowCam camera) { camera.transform.position += Vector3.up; }
  ```
  A hook is a static method whose values come in order: the object (left out for a static game method), then the
  method's own values. A value named `result` gets the return value (After only). A Before hook may return `false`
  to skip the game method and change `ref` values. `Hooks.Remove` takes it off.
- **Unity:** the whole Unity API and the game's own classes are there as in a Unity project: `new GameObject`,
  `AddComponent<Light>()`, `Object.FindObjectsByType<T>`, `Time`, `Input System` (`Keyboard.current`), `GUI`, ...
  Plain `Object` is Unity's (`UnityEngine.Object`), as in a Unity script. As in Unity, a destroyed object `== null`.
  `unsafe` code is allowed.
  `Camera.main` is empty on the slopes: the game's camera is the `FollowCam` (`WorldCamera`).
- **Game delegates:** where a game method takes `Il2CppSystem.Action<...>`/`Func<...>` (or the game's own delegate
  types), give it a C# one with a cast: `(System.Func<float>)(() => size)`, `(System.Action<bool>)(on => ...)`.
  Up to 6 values; numbers, true/false, text, game objects, enums and Unity structs (`Vector3`, `Color`...) pass both
  ways, also in combinations the game itself never uses (say `Action<float, int, double>`). A delegate that gives an
  answer takes up to 5 values in such a combination.
- **Game lists:** `foreach` works over the game's `Il2CppSystem.Collections.Generic.List<T>` (also `Count`, `[i]`);
  game dictionaries have `ContainsKey`, `TryGetValue` and `[key]`. Game arrays (`Il2CppArrayBase<T>`, from
  `FindObjectsByType` etc.) work like C# arrays. A C# array you hand to the game is filled in as in Unity
  (`GetWorldCorners(corners)`).
- **Paths:** `Paths.Game`, `Paths.Mods`, `Paths.UserData`, `Paths.UserLibs`.
- Game types are in namespace `Il2Cpp`. Many of the game's names are scrambled and change between game updates:
  find things by type and shape, not by scrambled name. Never touch the game's networking (`FishNet`, `Net*`).


## Things to know

- **A mod is a public class that derives from `Mod`.** Give it `[assembly: ModInfo("Name", "1.0.0", "you")]`: that
  is the name, version and author players see in the app, the log and Options > MODS (without it the file name is
  used). A `.dll` that doesn't use Jibbers Mod Manager is skipped.
- **Find the game's things by type and shape, not by scrambled names.** The game hides many of its names (`yfe`,
  `bawn`...) and they change with every Jibbers update. Readable names (`RagdollController`, `FollowCam`,
  `TrickState`...) and Unity's own stay. At startup the log lists anything your mod names that the game doesn't have
  ("Game check").
- **After a Jibbers update**, install the new Jibbers Mod Manager, then build your mod again against its mod kit. A mod
  that only uses readable names often just keeps working.
- **Limits:** hooks work on game methods with up to six values and no decimals in or out. Your own `MonoBehaviour`
  classes get Awake, OnEnable, Start, Update, LateUpdate, OnGUI, OnDisable and OnDestroy, but no FixedUpdate or
  collision messages. Unity methods the game itself left out are filled in where possible; anything else stays
  missing and says so in the log instead of crashing.
- **One mod failing never stops another**, and an error in your code is logged with the mod's name.
- **Single-player only.** Never touch the game's online play (`FishNet`, `Net*` types).

## Sharing your mod

Share the `.dll`, or a `.zip` laid out like the game folder when your mod needs more than one file:

```
Mods\YourMod.dll              the mod
UserLibs\SomeLibrary.dll      libraries it uses (found by the loader)
UserData\YourMod\...          its pictures, sounds and other files (Paths.UserData)
```

Players drag it into the Jibbers Mod Manager window (or put the files in the game folder) and switch it on in the
list. A file already in `UserData` is never overwritten, so players keep their settings and saves when they update
your mod. Your mod is yours: share or
sell it however you like (see [LICENSE.txt](../LICENSE.txt)).
