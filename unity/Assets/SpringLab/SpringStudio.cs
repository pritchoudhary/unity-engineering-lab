using System;
using UnityEngine;

namespace EngineeringLab
{
    public sealed partial class SpringStudio : MonoBehaviour
    {
        public GameObject[] stages;
        public Camera view, referenceView;
        public Transform cargo, referenceCargo, highlight, referenceHighlight, runner;
        public Transform[] terminals;
        public GameObject[] selectionSignals;
        public LineRenderer coil, referenceCoil;
        public int job, selection, commands, reversals;
        public float mass = 1, stiffness = 30, ratio = 1;
        public bool playing, replay, checkedTask;
        [NonSerialized] public double x, velocity, referenceX, referenceVelocity, z, vz, referenceZ, referenceVz;
        [NonSerialized] public double driverX, driverZ, elapsed, stable, interruptedVelocity, maxError;
        [NonSerialized] public int gameWidth, gameHeight, samples, visibleSamples;
        public string feedback = "Drag the orange carriage, then release the trial with Run.";
        double accumulator, initial = 1.5, previousDirection, driverIdle;
        bool menu, help, dragging, resumeAfterDrag, focused = true;
        Vector3 dragOffset;
        Renderer[] actorRenderers;
        readonly Vector3[][] framingPoints = new Vector3[2][];
        readonly Vector3[] coilPoints = new Vector3[241];
        public float Damping => 2 * ratio * Mathf.Sqrt(mass * stiffness);
        public double ReferenceK => job == 2 ? 25 : stiffness;
        public double ReferenceMass => job == 2 ? 1 : mass;
        public double ReferenceDamping => 2 * Math.Sqrt(ReferenceMass * ReferenceK);
        public double Lag => Math.Sqrt((x - driverX) * (x - driverX) + (z - driverZ) * (z - driverZ));
        public double ReferenceLag => Math.Sqrt((referenceX - driverX) * (referenceX - driverX) + (referenceZ - driverZ) * (referenceZ - driverZ));
        public double VisibleFraction => samples == 0 ? 0 : (double)visibleSamples / samples;
        public bool Accepted => job == 0 ? stable >= .5 : job == 1 ? commands >= 2 && stable >= .3 : samples > 0 && reversals > 0 && VisibleFraction >= .95 && Lag < .15 && Math.Sqrt(velocity * velocity + vz * vz) < .1;
        public bool PointerCaptured => dragging;

        void Start()
        {
            actorRenderers = runner.GetComponentsInChildren<Renderer>(true);
            SuppressLegacyLabels(); Select(0);
        }
        void OnEnable() { SuppressLegacyLabels(); }
        void SuppressLegacyLabels()
        {
            if (stages == null) return;
            // Keep the saved art, but replace its oblique raster lettering with native-pixel HUD labels.
            foreach (var stage in stages) if (stage) foreach (var label in stage.GetComponentsInChildren<TextMesh>(true)) label.GetComponent<Renderer>().enabled = false;
        }
        public void Select(int next)
        {
            job = Mathf.Clamp(next, 0, 2); mass = 1; stiffness = job == 0 ? 30 : job == 1 ? 55 : 25; ratio = job == 2 ? .7f : .25f;
            initial = job == 0 ? 1.5 : -1.4; menu = help = false;
            for (int i = 0; i < stages.Length; i++) stages[i].SetActive(i == job);
            ResetTrial();
        }
        public void ResetTrial()
        {
            playing = replay = checkedTask = dragging = resumeAfterDrag = false;
            elapsed = accumulator = stable = maxError = interruptedVelocity = previousDirection = driverIdle = 0;
            velocity = referenceVelocity = vz = referenceVz = z = referenceZ = 0;
            driverX = x = referenceX = initial; driverZ = 0; commands = reversals = samples = visibleSamples = selection = 0;
            feedback = job == 0 ? "Drag orange to set the release. Mint starts at the same position. Run releases both."
                : job == 1 ? "Select a station. Its content changes immediately; the highlight follows with retained velocity."
                : "Drive the actor with WASD/arrows or click the floor. Both real cameras observe the same actor. Replay gives a fixed reversal.";
            Apply(); Frame();
        }
        public void Tune(float newRatio, float newMass, float newK)
        {
            ratio = Mathf.Clamp(newRatio, 0, 2); mass = Mathf.Clamp(newMass, .5f, 2); stiffness = Mathf.Clamp(newK, 15, 55);
            ResetTrial(); feedback = "Tuning rewound both views to the same input. Run or Replay when ready.";
        }
        public void SetCargo(double position)
        {
            if (menu || help) return;
            initial = Math.Max(-2, Math.Min(2, position)); x = referenceX = initial; velocity = referenceVelocity = stable = elapsed = accumulator = 0;
            checkedTask = false; Apply();
        }
        public void RunTrial()
        {
            if (menu || help) return;
            playing = !playing; replay = false; checkedTask = false; accumulator = 0;
            feedback = playing ? "Running. Pause to inspect; no scenario changes automatically." : "Paused. Positions and velocities are held.";
        }
        public void Replay()
        {
            if (menu || help) return;
            ResetTrial(); replay = playing = true;
            if (job == 1) SelectTerminal(2, true);
            feedback = job == 0 ? "Fixed release: four seconds, identical start and no impulses." : job == 1 ? "Fixed commands: station 3 at0s, station1 at0.35s, station2 at0.70s."
                : "Fixed actor path: run right, reverse at1.5s, stop at3s. Both cameras receive the same input.";
        }
        public void SelectTerminal(int index, bool scripted = false)
        {
            if (menu || help || job != 1) return;
            index = Mathf.Clamp(index, 0, 2); if (index == selection) return;
            interruptedVelocity = velocity; selection = index; commands++; stable = 0; checkedTask = false;
            if (!scripted) { replay = false; playing = true; }
            Apply(); // Selection changes before the spring's next integration step.
            feedback = "Selected " + TerminalNames[index] + " immediately. Highlight keeps velocity " + interruptedVelocity.ToString("F2") + " m/s.";
        }
        public void SetActor(double px, double pz)
        {
            if (menu || help || job != 2) return;
            driverX = Math.Max(-2, Math.Min(2, px)); driverZ = Math.Max(-1.5, Math.Min(1.5, pz));
            replay = false; playing = true; checkedTask = false; Apply();
        }
        public void Impulse()
        {
            if (job != 0 || !playing || menu || help) return;
            velocity += 2; referenceVelocity += 2; stable = 0; checkedTask = false;
            feedback = "Same +2 m/s velocity impulse applied to both carriages.";
        }
        static void Integrate(ref double position, ref double speed, double goal, double m, double k, double damping)
        {
            double error = position - goal;
            SpringModel.Step(ref error, ref speed, m, k, damping);
            position = goal + error;
        }
        public void Advance(double seconds, Vector2 input)
        {
            if (!playing || menu || help) return;
            accumulator += Math.Min(.05, Math.Max(0, seconds));
            while (accumulator + 1e-12 >= SpringModel.StepSize)
            {
                double dt = SpringModel.StepSize;
                if (replay && job == 1)
                {
                    if (elapsed + 1e-9 >= .70) SelectTerminal(1, true);
                    else if (elapsed + 1e-9 >= .35) SelectTerminal(0, true);
                }
                if (job == 2)
                {
                    double oldX = driverX, oldZ = driverZ;
                    if (replay) { driverX = elapsed < 1.5 ? -1.4 + 1.9 * elapsed : elapsed < 3 ? 1.45 - 1.9 * (elapsed - 1.5) : -1.4; driverZ = 0; }
                    else { var move = Vector2.ClampMagnitude(input, 1); driverX = Math.Max(-2, Math.Min(2, driverX + move.x * 2 * dt)); driverZ = Math.Max(-1.5, Math.Min(1.5, driverZ + move.y * 2 * dt)); }
                    driverIdle = Math.Abs(driverX - oldX) + Math.Abs(driverZ - oldZ) < 1e-8 ? driverIdle + dt : 0;
                    double direction = Math.Sign(driverX - oldX);
                    if (direction != 0) { if (previousDirection != 0 && direction != previousDirection) reversals++; previousDirection = direction; }
                }
                double goal = job == 0 ? 0 : job == 1 ? (selection - 1) * 1.4 : driverX;
                Integrate(ref x, ref velocity, goal, mass, stiffness, Damping);
                Integrate(ref referenceX, ref referenceVelocity, goal, ReferenceMass, ReferenceK, ReferenceDamping);
                if (job == 2)
                {
                    Integrate(ref z, ref vz, driverZ, mass, stiffness, Damping);
                    Integrate(ref referenceZ, ref referenceVz, driverZ, ReferenceMass, ReferenceK, ReferenceDamping);
                }
                double error = Math.Abs(x - goal); maxError = Math.Max(maxError, error);
                stable = error < .03 && Math.Abs(velocity) < .04 ? stable + dt : 0;
                elapsed += dt; accumulator -= dt;
                if (replay && elapsed + 1e-9 >= 4) { playing = replay = false; feedback = "Four-second replay complete. Inspect the result or check the task."; break; }
                bool settled = job == 2 ? driverIdle > .4 && Lag < .01 && ReferenceLag < .01 && Math.Abs(velocity) + Math.Abs(vz) + Math.Abs(referenceVelocity) + Math.Abs(referenceVz) < .04
                    : stable >= .5 && Math.Abs(referenceX - goal) < .03 && Math.Abs(referenceVelocity) < .04;
                if (!replay && settled) { playing = false; accumulator = 0; feedback = "Settled — paused. Positions and velocities are held; another input starts the response again."; break; }
                if (job != 2 && Math.Abs(x) > 2.7) { playing = replay = false; feedback = "Motion exceeded the illustrated rail. This custom spring has no collision stops; reset or add damping."; break; }
            }
            Apply(); Frame();
            if (job == 2)
            {
                if (actorRenderers == null) actorRenderers = runner.GetComponentsInChildren<Renderer>(true);
                Bounds bounds = actorRenderers[0].bounds;
                for (int i = 1; i < actorRenderers.Length; i++) bounds.Encapsulate(actorRenderers[i].bounds);
                bool visible = true;
                for (int i = 0; i < 8; i++)
                {
                    var point = new Vector3((i & 1) == 0 ? bounds.min.x : bounds.max.x, (i & 2) == 0 ? bounds.min.y : bounds.max.y, (i & 4) == 0 ? bounds.min.z : bounds.max.z);
                    var p = view.WorldToViewportPoint(point); visible &= p.z > 0 && p.x >= .05 && p.x <= .95 && p.y >= .05 && p.y <= .95;
                }
                samples++; if (visible) visibleSamples++;
            }
        }
        void Apply()
        {
            if (job == 0)
            {
                cargo.position = new Vector3((float)x, .57f, -.55f); referenceCargo.position = new Vector3((float)referenceX, .57f, .55f);
                Coil(coil, cargo.position); Coil(referenceCoil, referenceCargo.position);
            }
            else if (job == 1)
            {
                highlight.position = new Vector3((float)x, .34f, -.82f); referenceHighlight.position = new Vector3((float)referenceX, .24f, -.82f);
                for (int i = 0; i < selectionSignals.Length; i++) selectionSignals[i].SetActive(i == selection);
            }
            else runner.position = new Vector3((float)driverX, 0, (float)driverZ);
        }
        void Coil(LineRenderer line, Vector3 end)
        {
            if (line.positionCount != coilPoints.Length) { line.positionCount = coilPoints.Length; line.numCornerVertices = 2; line.numCapVertices = 4; line.startWidth = line.endWidth = .035f; }
            for (int i = 0; i < coilPoints.Length; i++)
            {
                float u = i / (float)(coilPoints.Length - 1), radius = i == 0 || i == coilPoints.Length - 1 ? 0 : .08f;
                coilPoints[i] = Vector3.Lerp(new Vector3(-2.65f, .57f, end.z), end, u) + new Vector3(0, Mathf.Cos(u * Mathf.PI * 20) * radius, Mathf.Sin(u * Mathf.PI * 20) * radius);
            }
            line.SetPositions(coilPoints);
        }
        void Frame()
        {
            float width = gameWidth > 0 ? gameWidth : Screen.width, height = gameHeight > 0 ? gameHeight : Screen.height;
            float scale = Mathf.Max(1, width / 1280f), bottom = (Footer + 8) * scale / height, top = (Header + 8) * scale / height;
            var rect = new Rect(0, bottom, job == 2 ? .5f : 1, Mathf.Max(.1f, 1 - top - bottom)); view.rect = rect; view.aspect = width * rect.width / (height * rect.height);
            referenceView.gameObject.SetActive(job == 2);
            if (job == 2)
            {
                referenceView.rect = new Rect(.5f, bottom, .5f, rect.height); referenceView.aspect = view.aspect;
                view.orthographic = referenceView.orthographic = false;
                view.transform.position = new Vector3((float)x, 3, (float)z - 6); view.transform.LookAt(new Vector3((float)x, .6f, (float)z));
                referenceView.transform.position = new Vector3((float)referenceX, 3, (float)referenceZ - 6); referenceView.transform.LookAt(new Vector3((float)referenceX, .6f, (float)referenceZ));
            }
            else
            {
                // Stable orthographic instruments: keep the full illustrated travel visible without perspective shrinking the reference rail.
                var center = new Vector3(0, .55f, 0);
                view.orthographic = true; view.transform.position = center + new Vector3(1.2f, 3.3f, -6.5f); view.transform.LookAt(center);
                if (framingPoints[job] == null)
                {
                    var corners = new System.Collections.Generic.List<Vector3>();
                    foreach (var renderer in stages[job].GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (renderer.GetComponent<TextMesh>()) continue;
                        var bounds = renderer.bounds;
                        for (int i = 0; i < 8; i++) corners.Add(new Vector3((i & 1) == 0 ? bounds.min.x : bounds.max.x,
                            (i & 2) == 0 ? bounds.min.y : bounds.max.y, (i & 4) == 0 ? bounds.min.z : bounds.max.z));
                    }
                    framingPoints[job] = corners.ToArray();
                }
                float left = float.PositiveInfinity, right = float.NegativeInfinity, low = float.PositiveInfinity, high = float.NegativeInfinity;
                foreach (var corner in framingPoints[job])
                {
                    var local = view.transform.InverseTransformPoint(corner);
                    left = Mathf.Min(left, local.x); right = Mathf.Max(right, local.x); low = Mathf.Min(low, local.y); high = Mathf.Max(high, local.y);
                }
                if (framingPoints[job].Length > 0)
                {
                    view.transform.position += view.transform.right * ((left + right) * .5f) + view.transform.up * ((low + high) * .5f);
                    view.orthographicSize = Mathf.Max((high - low) * .5f / .84f, (right - left + .4f) * .5f / (view.aspect * .84f));
                }
            }
        }
        void CancelPointer() { dragging = resumeAfterDrag = false; }
        void OnApplicationFocus(bool focus) { focused = focus; if (!focus) { playing = false; CancelPointer(); } }
        void OnDisable() { CancelPointer(); }
        public void SetMenu(bool value) { menu = value; help = false; playing = false; CancelPointer(); }
        void Update()
        {
            Frame();
            if (!focused) return;
            if (Input.GetKeyDown(KeyCode.Escape)) { menu = help = false; CancelPointer(); return; }
            if (menu || help || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand) || Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)) return;
            if (Input.GetKeyDown(KeyCode.Space)) { if (job == 0 && playing) Impulse(); else RunTrial(); }
            Vector2 input = new Vector2((Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0), (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0) - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0));
            if (job == 2 && input != Vector2.zero) { if (!playing) accumulator = 0; playing = true; replay = false; checkedTask = false; }
            if (job == 0 && !playing)
            { if (Input.GetKeyDown(KeyCode.LeftArrow)) SetCargo(initial - .1); if (Input.GetKeyDown(KeyCode.RightArrow)) SetCargo(initial + .1); }
            Advance(Time.unscaledDeltaTime, input);
        }
        public void CheckTask()
        {
            checkedTask = Accepted;
            feedback = checkedTask ? "Task checked from the actual state. Change one setting and compare the same input again."
                : job == 0 ? "Not yet: hold within3cm and4cm/s for0.5s." : job == 1 ? "Interrupt at least once, then settle the highlight within3cm /4cm/s for0.3s. Selection is already active."
                : "Try a reversal, then pause near the actor: at least95% full-body safe-frame samples, lag below15cm and camera speed below10cm/s.";
        }
    }
}
