using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EngineeringLab.Editor
{
    public static class SpringStudioValidation
    {
        static void FourSeconds(SpringStudio s) { for (int i = 0; i < 80; i++) s.Advance(.05, Vector2.zero); }
        [MenuItem("Tools/Engineering Lab/Validate Spring Clarity Framing")]
        public static void Clarity()
        {
            if (!Application.isPlaying) throw new Exception("Enter SpringStudio Play first.");
            var s=UnityEngine.Object.FindAnyObjectByType<SpringStudio>(); if(!s) throw new Exception("Open SpringStudio.");
            int corners=0;
            for(int job=0;job<2;job++)
            {
                s.Select(job);
                foreach(var renderer in s.stages[job].GetComponentsInChildren<MeshRenderer>(true))
                {
                    if(renderer.GetComponent<TextMesh>()) continue;
                    var b=renderer.bounds;
                    for(int i=0;i<8;i++)
                    {
                        var p=s.view.WorldToViewportPoint(new Vector3((i&1)==0?b.min.x:b.max.x,(i&2)==0?b.min.y:b.max.y,(i&4)==0?b.min.z:b.max.z));
                        if(p.z<=0||p.x<.02f||p.x>.98f||p.y<.02f||p.y>.98f) throw new Exception("Clipped Spring illustration: "+renderer.name);
                        corners++;
                    }
                }
            }
            s.Select(2); if(s.view.orthographic||s.referenceView.orthographic) throw new Exception("Follow comparison must retain actual perspective cameras.");
            s.Select(0);
            Debug.Log("SPRING_CLARITY_FRAME_PASS "+corners+" native mesh corners; Game="+s.gameWidth+"x"+s.gameHeight+". Text readability still needs physical review.");
        }
        [MenuItem("Tools/Engineering Lab/Validate Spring Response Play")]
        public static void Play()
        {
            if (!Application.isPlaying) throw new Exception("Enter SpringStudio Play first.");
            var s = UnityEngine.Object.FindAnyObjectByType<SpringStudio>(); if (!s) throw new Exception("Open SpringStudio.");
            int count = 0; Action<bool, string> check = (ok, why) => { if (!ok) throw new Exception(why); count++; };
            s.Select(0); check(!s.playing && s.elapsed == 0, "Deliberate start");
            s.SetCargo(1.2); check(s.x == s.referenceX && s.velocity == 0 && s.referenceVelocity == 0, "Same release and velocity");
            s.Tune(1, 1, 30); s.Replay(); for (int i = 0; i < 20; i++) s.Advance(.05, Vector2.zero);
            double expected = 1.2 * (1 + Math.Sqrt(30)) * Math.Exp(-Math.Sqrt(30));
            check(Math.Abs(s.referenceX - expected) < .005, "Independent critical closed form /1s");
            check(Math.Abs(s.x - s.referenceX) < 1e-6, "Equal critical responses");
            s.Impulse(); check(Math.Abs(s.velocity - s.referenceVelocity) < 1e-6, "Identical velocity impulse");
            s.ResetTrial(); s.Replay(); FourSeconds(s); check(!s.playing && Math.Abs(s.elapsed - 4) < 1e-8 && s.Accepted, "Fixed release / settle");
            s.CheckTask(); check(s.checkedTask, "Actual dock task acceptance");
            s.Tune(0, 1, 30); s.Replay(); FourSeconds(s); check(!s.Accepted && Math.Abs(s.x - s.referenceX) > .1, "Undamped failure / fixed reference");
            s.Tune(.25f, 2, 30); check(!s.checkedTask && !s.playing && s.elapsed == 0, "Tuning rewinds stale evidence");
            s.Replay(); s.Advance(10, Vector2.zero); check(Math.Abs(s.elapsed - .05) < 1e-8, "Long frame capped / fixed steps");
            s.SetMenu(true); double held = s.x; s.Advance(.05, Vector2.zero); s.SetCargo(0); check(s.x == held && !s.playing, "Menu holds model/input"); s.SetMenu(false);

            s.Select(1); double position = s.x; s.SelectTerminal(2);
            check(s.selection == 2 && s.selectionSignals[2].activeSelf && !s.selectionSignals[0].activeSelf && s.x == position, "Selection updates before highlight motion");
            s.Advance(.05, Vector2.zero); double speed = s.velocity; position = s.x; s.SelectTerminal(0);
            check(Math.Abs(speed) > .1 && s.velocity == speed && s.x == position && s.interruptedVelocity == speed, "Interrupted motion preserves position/velocity");
            s.Tune(1, 1, 55); s.Replay(); FourSeconds(s);
            check(s.commands == 3 && s.selection == 1 && s.Accepted, "Repeatable interruption script settles");
            check(Math.Abs(s.x - s.referenceX) < 1e-6, "Same command history / equal critical responses");
            s.Tune(1, 1, 55); s.SelectTerminal(2); FourSeconds(s); check(!s.playing && s.stable >= .5 && s.elapsed < 4, "Settled manual response pauses without changing lesson");
            s.Tune(0, 1, 55); s.Replay(); FourSeconds(s); check(!s.Accepted, "Undamped selection failure");

            s.Select(2); check(s.referenceView.gameObject.activeSelf && !s.playing && s.samples == 0, "Two actual cameras / no invented sample score");
            s.Tune(1, 1, 25); s.Replay(); FourSeconds(s);
            check(s.reversals > 0 && s.samples == 80 && s.Accepted, "Actual bounds / fixed reversal acceptance: " + s.VisibleFraction + "/ lag " + s.Lag + "/ speed " + s.velocity);
            check(Math.Abs(s.x - s.referenceX) < 1e-6 && Vector3.Distance(s.view.transform.position, s.referenceView.transform.position) < 1e-5, "Equal spring drives actual Camera Transforms");
            check(s.view.rect.width == .5f && s.referenceView.rect.x == .5f && Mathf.Abs(s.view.aspect - s.referenceView.aspect) < 1e-6, "Matched camera viewport aspects");
            s.Tune(0, 1, 25); s.Replay(); FourSeconds(s); check(!s.Accepted, "Undamped camera recovery failure");
            s.Select(2); s.RunTrial(); s.Advance(.05, new Vector2(1, 1));
            check(Math.Abs(s.driverX + 1.4 - .1 / Math.Sqrt(2)) < 1e-5 && Math.Abs(s.driverZ - .1 / Math.Sqrt(2)) < 1e-5, "Normalized native actor drive");
            s.SendMessage("OnApplicationFocus", false); check(!s.playing && !s.PointerCaptured, "Focus loss pauses / cancels input"); s.SendMessage("OnApplicationFocus", true);
            s.Select(0); check(!s.playing && !s.checkedTask && !s.referenceView.gameObject.activeSelf, "Reset / secondary camera disabled outside follow");
            Debug.Log("SPRING_STUDIO_PLAY_PASS " + count + " checks; Game=" + s.gameWidth + "x" + s.gameHeight + "; physical review separate.");
        }
        [MenuItem("Tools/Engineering Lab/Log Spring Response Input State")]
        public static void InputState()
        {
            var s = UnityEngine.Object.FindAnyObjectByType<SpringStudio>(); if (!s) throw new Exception("Open SpringStudio.");
            Debug.Log("SPRING_STUDIO_INPUT job=" + s.job + " t=" + s.elapsed.ToString("F4") + " running=" + s.playing + " x=" + s.x.ToString("F4") + " v=" + s.velocity.ToString("F4") + " reference=" + s.referenceX.ToString("F4") + " selected=" + s.selection + " commands=" + s.commands + " interrupted_v=" + s.interruptedVelocity.ToString("F4") + " actor=" + s.runner.position.ToString("F3") + " camera=" + s.view.transform.position.ToString("F3") + " accepted=" + s.Accepted + " checked=" + s.checkedTask + " captured=" + s.PointerCaptured);
        }
        [MenuItem("Tools/Engineering Lab/Validate Saved Spring Response Scene")]
        public static void Scene()
        {
            if (Application.isPlaying) throw new Exception("Stop Play first."); SpringStudioEditor.Open();
            var s = UnityEngine.Object.FindAnyObjectByType<SpringStudio>();
            if (!s || !s.view || !s.referenceView || !s.cargo || !s.coil || !s.referenceCoil || !s.runner || s.stages.Length != 3 || s.terminals.Length != 3 || s.selectionSignals.Length != 3) throw new Exception("Missing saved references.");
            int components = 0, renderers = 0;
            foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (var c in root.GetComponentsInChildren<Component>(true)) { if (!c) throw new Exception("Missing saved script."); components++; }
                foreach (var r in root.GetComponentsInChildren<Renderer>(true)) { if (!r.sharedMaterial || !r.sharedMaterial.shader || !r.sharedMaterial.shader.isSupported) throw new Exception("Missing/unsupported material."); renderers++; }
            }
            Debug.Log("SPRING_STUDIO_SAVED_PASS components=" + components + " renderers=" + renderers + " references/materials supported.");
        }
    }
}
