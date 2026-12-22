using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastLight
{
    public sealed partial class StationPrototype : MonoBehaviour
    {
        public const string SceneName = "LastLightPatnaPrototype";
        private const float TrainZ = 18.2f;
        private static readonly Vector3 Spawn = new Vector3(0f, .04f, -12f);
        private static readonly Vector3 BoardingMark = new Vector3(0f, .06f, TrainZ - 2.35f);
        private CharacterController capsule;
        private Transform hero, cameraRig, train, doorL, doorR, auto, body, armL, armR, legL, legR;
        private AudioSource ambience, motor, cues;
        private Vector3 velocity;
        private float yaw, pitch = 14f, distance = 4.65f, fall, phase, runTime, previousTime, cameraPull;
        private float resetHint, pace, sprintBlend, brakeLean;
        private bool seated, window, completed, started, mute, autoMode, discardFrame;
        private string hint = "Walk through the crossings to Track 1.";
        private int moveId = -1, lookId = -1;
        private Vector2 stickAnchor, stick, mouseLast;
        private Rect useRect, resetRect, soundRect, runRect, modeRect;
        private readonly float[] intervals = new float[300];
        private readonly float[] ordered = new float[300];
        private int intervalIndex, intervalCount;
        private float hudTimer, fps, p95;
        private float elapsedAtBoard;
        private int doorsCue, crossed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (SceneManager.GetActiveScene().name != SceneName || FindAnyObjectByType<StationPrototype>() != null) return;
            new GameObject("Last Light - Patna comparison slice").AddComponent<StationPrototype>();
        }

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            CreatePalette();
            BuildWorld();
            BuildCoach();
            BuildAuto();
            BuildHero();
            BuildCamera();
            BuildDrizzle();
            BuildAudio();
            Layout();
            autoMode=true; ResetRun(); RecoverRide();
        }

        private void ResetRun()
        {
            trip = new PassengerTrip(); boarding = exiting = cancelBooking = false; transfer = 0; saveIn = 1;
            started = seated = window = completed = false; runTime = previousTime = 0f;
            turnVelocity = 0f; fall = pace = sprintBlend = brakeLean = phase = 0f; velocity = Vector3.zero;
            yaw = 0f; pitch = 14f; cameraPull = distance; doorsCue = crossed = 0;
            intervalCount = intervalIndex = 0; hudTimer = fps = p95 = 0f;
            moveId = lookId = -1; stick = Vector2.zero;
            elapsedAtBoard = 0f; resetHint = 0f; hint = autoMode ? "Cross two wet crossings to the ochre auto marker." : "Walk through the crossings to Track 1.";
            SetHero(Spawn, Quaternion.identity);
            UpdateCoach();
            UpdateAuto();
            MoveCamera(1f);
            if (motor != null) motor.volume = 0f;
        }

        private void Update()
        {
            float renderInterval = discardFrame || !Application.isFocused ? 0f : Time.unscaledDeltaTime;
            discardFrame = false;
            float dt = Mathf.Max(.0001f, Mathf.Min(.065f, renderInterval));
            Layout();
            ReadInput(out Vector2 move, out bool sprint, out bool interact, out bool reset, out bool toggleSound, out bool switchMode);
            if (switchMode && !started) { autoMode = !autoMode; ResetRun(); return; }
            if (toggleSound) { mute = !mute; UpdateAudioMute(); }
            if (reset) { ForgetRide(); ResetRun(); return; }
            if (!started && (move.sqrMagnitude > .04f || interact)) { started = true; resetHint = 2f; }
            previousTime = runTime;
            if (started && !completed)
            {
                runTime = Mathf.Min(RideSchedule.Finish, runTime + renderInterval);
                if (runTime >= RideSchedule.Finish) completed = true;
            }
            UpdateCoach();
            UpdateAuto();
            Vector3 targetMark = autoMode ? new Vector3(0f, .05f, 5.15f) : BoardingMark;
            float toward = Vector3.Distance(hero.position, targetMark);
            if (!seated && crossed == 0 && hero.position.z >= -2.6f) crossed++;
            if (!seated && crossed == 1 && hero.position.z >= 5.2f) crossed++;

            CheckRideClock(renderInterval);
            if (autoMode && interact && started) AutoAction(toward);
            else if (interact && started)
            {
                if (seated) window = !window;
                else if (RideSchedule.CanBoard(runTime, toward))
                {
                    seated = true; elapsedAtBoard = runTime; velocity = Vector3.zero; fall = 0f;
                    hint = "Aisle seat 14A. Use action to look out the window.";
                    Chime(1.23f);
                }
                else if (toward <= 2.6f)
                {
                    resetHint = 2.3f;
                    hint = runTime < RideSchedule.DoorOpen ? "Wait beside the yellow line: doors are not open." : "Boarding has ended. Restart to retry.";
                }
            }

            if (autoMode && AdvanceTransfer(dt)) { /* passenger stepping into or out of the same world vehicle */ }
            else if (seated)
            {
                if (autoMode) SetHero(AutoSeat, PassengerFacing);
                else SetHero(train.position + new Vector3(-2.4f, .20f, -.54f), Quaternion.identity);
                AnimateHero(dt, trulySeated: true);
            }
            else
            {
                Walk(move, sprint, dt);
                AnimateHero(dt, trulySeated: false);
            }
            MoveCamera(dt);
            if(drizzlePosition!=null)drizzlePosition.position=hero.position+new Vector3(0f,5.3f,0f);
            UpdateSound();
            if (resetHint > 0f) resetHint -= dt;
            if (started && !completed) TickStats(renderInterval);
        }

        private void SetHero(Vector3 p, Quaternion rotation)
        {
            capsule.enabled = false;
            hero.SetPositionAndRotation(p, rotation);
            capsule.enabled = !seated;
        }

        private void Walk(Vector2 move, bool sprint, float dt)
        {
            Vector2 stickMove = Vector2.ClampMagnitude(move, 1f);
            Vector3 input = Quaternion.Euler(0, yaw, 0) * new Vector3(stickMove.x, 0f, stickMove.y);
            float targetSpeed = sprint ? 5.15f : 2.42f;
            Vector3 previous = velocity;
            velocity = Vector3.MoveTowards(velocity, input * targetSpeed, dt * (input.sqrMagnitude < .01f ? 15f : sprint ? 12f : 10f));
            Vector3 before = hero.position;
            fall = capsule.isGrounded ? -1f : Mathf.Max(-20f, fall - dt * 22f);
            capsule.Move((velocity + Vector3.up * fall) * dt);
            Vector3 actual = dt > 0f ? (hero.position - before) / dt : Vector3.zero;
            float heading = input.sqrMagnitude > .01f ? Mathf.Atan2(input.x, input.z) * Mathf.Rad2Deg : hero.eulerAngles.y;
            hero.rotation = Quaternion.Euler(0f, Mathf.SmoothDampAngle(hero.eulerAngles.y, heading, ref turnVelocity, .10f, 850f, dt), 0f);
            pace = Mathf.MoveTowards(pace, Mathf.Clamp01(new Vector2(actual.x, actual.z).magnitude / targetSpeed), dt * 7f);
            sprintBlend = Mathf.MoveTowards(sprintBlend, sprint && velocity.magnitude > 2.5f ? 1 : 0, dt * 4.5f);
            brakeLean = Mathf.MoveTowards(brakeLean, input.sqrMagnitude < .01f && previous.sqrMagnitude > 2f ? 1f : 0f, dt * 6f);
        }
        private float turnVelocity;

        private void UpdateCoach()
        {
            train.gameObject.SetActive(!autoMode);
            if (autoMode) return;
            train.position = new Vector3(RideSchedule.CarX(runTime), .02f, TrainZ);
            float fraction = RideSchedule.DoorFraction(runTime);
            doorL.localPosition = new Vector3(-.38f - fraction * .75f, 1.17f, -1.65f);
            doorR.localPosition = new Vector3(.38f + fraction * .75f, 1.17f, -1.65f);
            if (previousTime < RideSchedule.DoorOpen && runTime >= RideSchedule.DoorOpen && doorsCue < 1)
            { doorsCue = 1; Chime(.98f); }
            if (previousTime < RideSchedule.DoorClose && runTime >= RideSchedule.DoorClose && doorsCue < 2)
            { doorsCue = 2; Chime(.74f); }
        }

        private void MoveCamera(float dt)
        {
            if (seated)
            {
                Vector3 eye = autoMode ? auto.TransformPoint(window ? new Vector3(-.63f, 1.37f, -.42f) : new Vector3(-2.82f, 1.65f, -1.18f)) :
                    train.position + (window ? new Vector3(-2.35f, 1.31f, -.97f) : new Vector3(-2.35f, 1.55f, .45f));
                Vector3 aim = autoMode ? auto.TransformPoint(window ? new Vector3(7f, 1.25f, -1.8f) : new Vector3(.8f, 1.18f, .2f)) :
                    train.position + (window ? new Vector3(-6.0f, 1.18f, -9.5f) : new Vector3(.72f, 1.47f, .45f));
                cameraRig.position = Vector3.Lerp(cameraRig.position, eye, 1f - Mathf.Exp(-dt * 15f));
                cameraRig.rotation = Quaternion.Slerp(cameraRig.rotation, Quaternion.LookRotation(aim - eye), 1f - Mathf.Exp(-dt * 12f));
                return;
            }
            Vector3 target = hero.position + new Vector3(0f, 1.39f, 0f);
            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 back = orbit * Vector3.back;
            float targetPull = distance;
            if (Physics.SphereCast(target, .20f, back, out RaycastHit hit, distance, 1 << 8, QueryTriggerInteraction.Ignore))
                targetPull = Mathf.Max(.9f, hit.distance - .15f);
            cameraPull = targetPull < cameraPull ? targetPull : Mathf.Lerp(cameraPull, targetPull, 1f - Mathf.Exp(-dt * 10f));
            Vector3 ideal = target + back * cameraPull + orbit * (Vector3.right * .38f);
            cameraRig.position = Vector3.Lerp(cameraRig.position, ideal, 1f - Mathf.Exp(-dt * 14f));
            cameraRig.rotation = Quaternion.Slerp(cameraRig.rotation, Quaternion.LookRotation(target - ideal), 1f - Mathf.Exp(-dt * 14f));
        }

        private void TickStats(float ms)
        {
            if (runTime < 1.4f || ms <= 0f) return;
            intervals[intervalIndex] = ms * 1000f;
            intervalIndex = (intervalIndex + 1) % intervals.Length;
            intervalCount = Mathf.Min(intervals.Length, intervalCount + 1);
            hudTimer += ms;
            if (hudTimer < .7f) return;
            hudTimer = 0f;
            Array.Copy(intervals, ordered, intervalCount);
            Array.Sort(ordered, 0, intervalCount);
            float sum = 0f;
            for (int i = 0; i < intervalCount; ++i) sum += ordered[i];
            fps = 1000f * intervalCount / Mathf.Max(1, sum);
            p95 = ordered[Mathf.CeilToInt(intervalCount * .95f) - 1];
        }

        private void OnApplicationPause(bool paused)
        {
            // Never carry a joystick hold across an Android interruption.
            discardFrame = true;
            if (paused) { RememberRide(); moveId = lookId = -1; stick = Vector2.zero; }
            else { intervalCount = intervalIndex = 0; }
        }
        private void OnApplicationFocus(bool focus)
        {
            discardFrame = true;
            if (!focus) { RememberRide(); moveId = lookId = -1; stick = Vector2.zero; }
        }

        private void OnApplicationQuit() => RememberRide();
        private void OnDestroy() => Screen.sleepTimeout = SleepTimeout.SystemSetting;
    }
}
