// Example Jibbers Mod Manager mod: F9 swings the game's camera slowly around the rider.
// Shows: a hook on a game method, a key, the game's own events, and text on screen.
using JibbersModManager;
using Il2Cpp;
using UnityEngine;
using UnityEngine.InputSystem;

[assembly: ModInfo("Spin Cam", "1.0.0", "Dropin examples")]

public sealed class SpinCam : Mod
{
    private static SpinCam _mod;
    private Setting<bool> _spinning;
    private Setting<float> _distance, _speed;
    private float _angle;
    private bool _inReplay;

    public override void OnLoad()
    {
        _mod = this;
        _spinning = Settings.Add("Spinning", false, "Spinning (F9)");
        _distance = Settings.Add("Distance", 6f, "Distance (m)").Range(2, 20, 0.5);
        _speed = Settings.Add("Speed", 25f, "Speed (degrees a second)").Range(5, 120, 5);

        // Runs right after the game has placed its camera, so ours wins.
        Hooks.After(Hooks.Find(typeof(FollowCam), nameof(FollowCam.LateUpdate)), AfterCamera);

        // The game's own events: stay out of replays.
        GameEvents.On<EnterReplayEvent>(() => _inReplay = true);
        GameEvents.On<ExitReplayEvent>(() => _inReplay = false);
        GameEvents.On<RespawnEvent>(() => Log.Info("respawn"));
    }

    public override void OnUpdate()
    {
        if (Keyboard.current != null && Keyboard.current.f9Key.wasPressedThisFrame)
        {
            _spinning.Value = !_spinning.Value;
            Settings.Save();
            Log.Info(_spinning.Value ? "spinning" : "stopped");
        }
    }

    // A hook gets the object first (here the game's FollowCam), then the method's own values (LateUpdate has none).
    private static void AfterCamera(FollowCam camera)
    {
        var mod = _mod;
        if (mod == null || !mod._spinning.Value || mod._inReplay || camera.target == null) return;
        mod._angle += mod._speed.Value * Time.deltaTime;
        var rider = camera.target.position + Vector3.up;
        var around = Quaternion.Euler(0f, mod._angle, 0f) * new Vector3(0f, 0.35f, -1f);
        camera.transform.position = rider + around * mod._distance.Value;
        camera.transform.rotation = Quaternion.LookRotation(rider - camera.transform.position);
    }

    public override void OnGUI()
    {
        if (_spinning.Value && !_inReplay)
            GUI.Label(new Rect(20, 20, 300, 30), "SPIN CAM  (F9 to stop)");
    }
}
