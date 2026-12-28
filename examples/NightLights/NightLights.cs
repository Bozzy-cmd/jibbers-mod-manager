// Example Jibbers Mod Manager mod: coloured lights on every lift mast and station of the slope, twinkling slowly.
// Shows: settings, scene events, a routine that waits, finding the game's objects, making objects and components.
using System.Collections;
using JibbersModManager;
using Il2CppJibbers.MapTools;
using UnityEngine;

[assembly: ModInfo("Night Lights", "1.0.0", "Dropin examples")]

public sealed class NightLights : Mod
{
    private static readonly Color[] Colours = [new(1f, 0.15f, 0.1f), new(0.1f, 1f, 0.2f), new(0.2f, 0.4f, 1f), new(1f, 0.8f, 0.1f)];

    private Setting<bool> _on;
    private Setting<float> _brightness, _height;
    private readonly List<Light> _lights = [];

    public override void OnLoad()
    {
        _on = Settings.Add("On", true, "Lights on");
        _brightness = Settings.Add("Brightness", 6f, "Brightness").Range(0, 20, 0.5);
        _height = Settings.Add("Height", 9f, "Height above a mast (m)").Range(2, 20, 0.5);
        _on.Changed += (_, on) => { foreach (var light in _lights) if (light != null) light.enabled = on; };
    }

    private object _putting;

    public override void OnSceneLoaded(int index, string name)
    {
        // A new scene took the old lights with it. Stop a routine still waiting for the scene before
        // (the loading screen is a scene too), or it would light this one a second time.
        if (_putting != null) StopRoutine(_putting);
        _lights.Clear();
        _putting = StartRoutine(PutUpLights());
    }

    // A map's lifts are built a moment after its scene loads, so wait a little first.
    private IEnumerator PutUpLights()
    {
        yield return new WaitForSeconds(3);
        var masts = UnityEngine.Object.FindObjectsByType<LiftMast>(FindObjectsSortMode.None);
        var stations = UnityEngine.Object.FindObjectsByType<LiftStation>(FindObjectsSortMode.None);
        foreach (var mast in masts) Add(mast.transform.position + Vector3.up * _height.Value);
        foreach (var station in stations) Add(station.transform.position + Vector3.up * 4f);
        _putting = null;
        if (_lights.Count > 0) Log.Info($"{_lights.Count} lights on {masts.Length} masts and {stations.Length} stations");
    }

    private void Add(Vector3 where)
    {
        var thing = new GameObject("Night Lights " + _lights.Count);
        thing.transform.position = where;
        var light = thing.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = Colours[_lights.Count % Colours.Length];
        light.range = 18f;
        light.intensity = _brightness.Value;
        light.enabled = _on.Value;
        _lights.Add(light);
    }

    public override void OnUpdate()
    {
        if (!_on.Value || _lights.Count == 0) return;
        var t = Time.time;
        for (var i = 0; i < _lights.Count; i++)
            if (_lights[i] != null)
                _lights[i].intensity = _brightness.Value * (0.6f + 0.4f * Mathf.Sin(t * 2f + i));
    }
}
