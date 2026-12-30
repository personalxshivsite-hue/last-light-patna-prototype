using UnityEngine;

namespace LastLight
{
    public sealed partial class StationPrototype
    {
        private GUIStyle hudTitle, hudSmall, hudCard, hudButton;

        private void BuildHero()
        {
            hero = Group("Aman - original commuter", transform, Spawn);
            capsule = hero.gameObject.AddComponent<CharacterController>();
            capsule.height = 1.72f; capsule.radius = .25f; capsule.center = new Vector3(0f, .87f, 0f);
            capsule.skinWidth = .035f; capsule.stepOffset = .26f; capsule.minMoveDistance = .0001f;
            body = Group("Body and hips", hero, Vector3.zero);
            Mesh("Knit teal overshirt", PrimitiveType.Sphere, body, new Vector3(0, 1.22f, 0), new Vector3(.47f, .59f, .30f), "shirt");
            Mesh("Straight hem", PrimitiveType.Cube, body, new Vector3(0, .97f, 0), new Vector3(.326f, .15f, .25f), "denim");
            Mesh("Neck", PrimitiveType.Cylinder, body, new Vector3(0, 1.48f, 0), new Vector3(.15f, .069f, .155f), "skin");
            Mesh("Head", PrimitiveType.Sphere, body, new Vector3(0, 1.65f, .012f), new Vector3(.257f, .315f, .241f), "skin");
            Mesh("Cut hair silhouette", PrimitiveType.Sphere, body, new Vector3(.012f, 1.738f, -.011f), new Vector3(.263f, .19f, .242f), "hair");
            Mesh("Nose silhouette", PrimitiveType.Sphere, body, new Vector3(0, 1.645f, .121f), new Vector3(.053f, .058f, .055f), "skin");
            foreach (int side in new[] {-1, 1})
                Mesh("Ear", PrimitiveType.Sphere, body, new Vector3(side * .121f, 1.642f, .01f), new Vector3(.047f, .072f, .04f), "skin");
            Mesh("Canvas day bag", PrimitiveType.Sphere, body, new Vector3(.075f, 1.17f, -.194f), new Vector3(.36f, .38f, .172f), "bag");
            Box("Visible woven sling", body, -.036f, 1.261f, .159f, .057f, .43f, .018f, "strap")
                .localRotation = Quaternion.Euler(0, 0, -24f);

            armL = BuildArm(-1); armR = BuildArm(1); legL = BuildLeg(-1); legR = BuildLeg(1);
        }

        private Transform BuildArm(int side)
        {
            var arm = Group("Shoulder " + side, body, new Vector3(.197f * side, 1.377f, -.001f));
            Mesh("Sleeve", PrimitiveType.Capsule, arm, new Vector3(side * .043f, -.139f, 0), new Vector3(.147f, .19f, .139f), "shirt");
            Mesh("Forearm", PrimitiveType.Capsule, arm, new Vector3(side * .071f, -.365f, .023f), new Vector3(.105f, .13f, .102f), "skin");
            Mesh("Hand", PrimitiveType.Sphere, arm, new Vector3(side * .079f, -.475f, .041f), new Vector3(.108f, .129f, .082f), "skin");
            return arm;
        }

        private Transform BuildLeg(int side)
        {
            var leg = Group("Hip " + side, body, new Vector3(.10f * side, .94f, -.005f));
            Mesh("Trouser upper", PrimitiveType.Capsule, leg, new Vector3(0, -.22f, 0), new Vector3(.177f, .28f, .164f), "denim");
            var knee = Group("Knee pivot", leg, new Vector3(0, -.42f, 0));
            Mesh("Trouser lower", PrimitiveType.Capsule, knee, new Vector3(0, -.199f, 0), new Vector3(.14f, .24f, .14f), "denim");
            Mesh("Walking shoe", PrimitiveType.Sphere, knee, new Vector3(0, -.424f, .059f), new Vector3(.166f, .103f, .293f), "shoe");
            return leg;
        }

        private void AnimateHero(float dt, bool trulySeated)
        {
            float ease = 1f - Mathf.Exp(-dt * 13f);
            if (trulySeated)
            {
                body.localPosition = Vector3.Lerp(body.localPosition, new Vector3(0f, -.42f, 0f), ease);
                Pose(body, Quaternion.identity, ease);
                Pose(legL, Quaternion.Euler(-86f, 0, -4f), ease); Pose(legR, Quaternion.Euler(-86f, 0, 4f), ease);
                Pose(legL.GetChild(1), Quaternion.Euler(81f, 0, 0), ease); Pose(legR.GetChild(1), Quaternion.Euler(81f, 0, 0), ease);
                Pose(armL, Quaternion.Euler(-20f, 10f, 1f), ease); Pose(armR, Quaternion.Euler(-27f, -8f, -2f), ease);
                return;
            }
            phase = Mathf.Repeat(phase + dt * (1.5f + 6.6f * pace + 3.9f * sprintBlend), Mathf.PI * 2f);
            float step = Mathf.Sin(phase), sway = Mathf.Cos(phase);
            float amp = (23f + 19f * sprintBlend) * pace;
            body.localPosition = Vector3.Lerp(body.localPosition, new Vector3(.018f * sway * pace, .02f * Mathf.Abs(step) * pace, 0), ease);
            Pose(body, Quaternion.Euler(2 + 9f * sprintBlend - 7f * brakeLean, sway * 4f * pace, sway * 2f * pace), ease);
            Pose(legL, Quaternion.Euler(step * amp, 0, 0), ease); Pose(legR, Quaternion.Euler(-step * amp, 0, 0), ease);
            Pose(legL.GetChild(1), Quaternion.Euler(Mathf.Max(0f, -step) * amp * 1.22f, 0, 0), ease);
            Pose(legR.GetChild(1), Quaternion.Euler(Mathf.Max(0f, step) * amp * 1.22f, 0, 0), ease);
            Pose(armL, Quaternion.Euler(-step * amp * .78f - 10f * sprintBlend, 0, 6f), ease);
            Pose(armR, Quaternion.Euler(step * amp * .78f - 10f * sprintBlend, 0, -6f), ease);
        }

        private static void Pose(Transform target, Quaternion q, float ease) =>
            target.localRotation = Quaternion.Slerp(target.localRotation, q, ease);

        private void Layout()
        {
            Rect safe = Screen.safeArea;
            float left = Mathf.Max(10, safe.xMin + 10), right = Mathf.Min(Screen.width - 10, safe.xMax - 10);
            float top = Mathf.Max(10, Screen.height - safe.yMax + 10);
            float bottom = Mathf.Min(Screen.height - 10, Screen.height - safe.yMin - 10);
            float h = Mathf.Clamp(Mathf.Min(Screen.width, Screen.height) * .10f, 46f, 67f);
            float w = Mathf.Clamp(h * 2.6f, 128f, 178f);
            useRect = new Rect(right - w, bottom - h * 2.22f, w, h);
            runRect = new Rect(right - w, bottom - h, w, h);
            resetRect = new Rect(right - 82, top, 82, 42);
            soundRect = new Rect(right - 170, top, 80, 42);
            modeRect = new Rect(right - 126, top + 46, 126, 42);
            stickAnchor = moveId < 0 ? new Vector2(left + 67, bottom - 68) : stickAnchor;
        }
        private Vector2 TopPoint(Vector2 p) => new Vector2(p.x, Screen.height - p.y);

        private void ReadInput(out Vector2 move, out bool sprint, out bool use, out bool reset, out bool sound, out bool switchMode)
        {
            move = new Vector2((Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0),
                (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0));
            sprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            use = Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space);
            reset = Input.GetKeyDown(KeyCode.R);
            sound = Input.GetKeyDown(KeyCode.M);
            switchMode = !started && Input.GetKeyDown(KeyCode.T);
            if(autoMode && trip.Phase==PassengerTrip.State.Booked && Input.GetKeyDown(KeyCode.C))cancelBooking=true;
            Vector2 mouse = TopPoint(Input.mousePosition);
            if (Input.touchCount == 0)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    if(autoMode && trip.Phase==PassengerTrip.State.Booked && modeRect.Contains(mouse))cancelBooking=true;
                    use |= useRect.Contains(mouse); reset |= resetRect.Contains(mouse); sound |= soundRect.Contains(mouse); switchMode |= !started && modeRect.Contains(mouse);
                }
                if (Input.GetMouseButtonDown(1)) mouseLast = mouse;
                if (Input.GetMouseButton(1)) { Orbit(mouse - mouseLast); mouseLast = mouse; }
                if (moveId >= 0) { moveId = -1; stick = Vector2.zero; }
                lookId = -1;
                return;
            }
            for (int i = 0; i < Input.touchCount; ++i)
            {
                Touch t = Input.GetTouch(i);
                Vector2 p = TopPoint(t.position);
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    if (t.fingerId == moveId) { moveId = -1; stick = Vector2.zero; }
                    if (t.fingerId == lookId) lookId = -1;
                    continue;
                }
                if (t.phase == TouchPhase.Began)
                {
                    if(autoMode && trip.Phase==PassengerTrip.State.Booked && modeRect.Contains(p)){cancelBooking=true;continue;}
                    if (useRect.Contains(p)) { use = true; continue; }
                    if (resetRect.Contains(p)) { reset = true; continue; }
                    if (soundRect.Contains(p)) { sound = true; continue; }
                    if (!started && modeRect.Contains(p)) { switchMode = true; continue; }
                    if (runRect.Contains(p)) { sprint = true; continue; }
                    if (p.x < Screen.width * .49f && p.y > Screen.height * .52f && moveId < 0)
                    { moveId = t.fingerId; stickAnchor = p; }
                    else if (lookId < 0) lookId = t.fingerId;
                }
                if (t.fingerId == moveId)
                {
                    Vector2 offset = p - stickAnchor;
                    float range = Mathf.Clamp(Mathf.Min(Screen.width, Screen.height) * .11f, 40f, 73f);
                    stick = Vector2.ClampMagnitude(new Vector2(offset.x, -offset.y) / range, 1f);
                    if (stick.sqrMagnitude < .024f) stick = Vector2.zero;
                }
                else if (t.fingerId == lookId && t.phase == TouchPhase.Moved)
                    Orbit(new Vector2(t.deltaPosition.x, -t.deltaPosition.y));
                else if (runRect.Contains(p)) sprint = true;
            }
            if (moveId >= 0) move = stick;
        }

        private void Orbit(Vector2 movement)
        {
            if (seated) return;
            float scalar = 130f / Mathf.Clamp(Mathf.Min(Screen.width, Screen.height), 420, 960);
            yaw = Mathf.Repeat(yaw + movement.x * scalar, 360f);
            pitch = Mathf.Clamp(pitch - movement.y * scalar * .54f, 5f, 47f);
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (hudTitle == null)
            {
                hudTitle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
                hudTitle.normal.textColor = new Color(1, .91f, .72f);
                hudSmall = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
                hudSmall.normal.textColor = new Color(.93f, .93f, .89f);
                hudCard = new GUIStyle(GUI.skin.box);
                hudButton = new GUIStyle(GUI.skin.box) { fontSize = 17, alignment = TextAnchor.MiddleCenter };
                hudButton.normal.textColor = new Color(1, .94f, .76f);
            }
            Rect safe = Screen.safeArea;
            float left = Mathf.Max(10, safe.xMin + 10), top = Mathf.Max(10, Screen.height - safe.yMax + 10);
            bool narrow=safe.width<550f; if(narrow)top+=95f;
            float width = narrow ? Mathf.Min(safe.width-20f,350f) : Mathf.Clamp(safe.width*.49f,204,415);
            GUI.Box(new Rect(left, top, width, 113), "", hudCard);
            GUI.Label(new Rect(left + 10, top + 3, width - 17, 31), "LAST LIGHT / PATNA", hudTitle);
            string stage = !started ? "Start walking to begin the one-minute run" :
                completed ? (seated ? "Run complete • Boarded at " + elapsedAtBoard.ToString("0.0") + " s" : "Run complete • Train missed") :
                seated ? (autoMode ? "On board • Curb auto" : window ? "14A • View through near window" : "14A • Inside Riverliner") :
                autoMode ? (runTime < RideSchedule.AutoArrival ? "Curb • Auto approaching" : runTime < RideSchedule.AutoDeparture ? "Curb • Auto stopped, ready to board" : "Curb • Auto has departed") :
                runTime < RideSchedule.DoorOpen ? "Track 1 • Opens in " + (RideSchedule.DoorOpen - runTime).ToString("0") + " s" :
                runTime < RideSchedule.DoorClose ? "Track 1 • Doors close in " + (RideSchedule.DoorClose - runTime).ToString("0") + " s" : "Track 1 • Service departing";
            if(autoMode) stage = trip.Phase==PassengerTrip.State.Paid ? "Golghar • paid Rs 52 • wallet Rs "+trip.Cash :
                trip.Phase==PassengerTrip.State.AtCurb ? "Golghar • stopped. Step out to settle Rs 52." :
                trip.Phase==PassengerTrip.State.Seated ? "Golghar passenger • Rs 52 held • wallet Rs "+trip.Cash :
                trip.Phase==PassengerTrip.State.Booked ? (runTime<RideSchedule.AutoArrival?"Booked free • wait at ochre curb":"Booked free • tap BOARD") :
                runTime<RideSchedule.AutoDeparture ? "Cross to the ochre curb • Golghar Rs 52 or walk free" : "Auto departed • walking is free";
            GUI.Label(new Rect(left + 10, top + 38, width - 17, 46), stage, hudSmall);
            string perf = saveFault ? "Checkpoint not saved" : fps > 0 ? fps.ToString("0") + " FPS • p95 " + p95.ToString("0.0") + " ms" : "Local frame timing: warming up";
            GUI.Label(new Rect(left + 10, top + 83, width - 17, 27), runTime.ToString("00.0") + "s / 60 • " + perf, hudSmall);
            GUI.Box(resetRect, "RESET", hudButton);
            GUI.Box(soundRect, mute ? "UNMUTE" : "SOUND", hudButton);
            if (!started) GUI.Box(modeRect, autoMode ? "AUTO / T" : "TRAIN / T", hudButton);
            if(autoMode && trip.Phase==PassengerTrip.State.Booked) GUI.Box(modeRect,"CANCEL / C",hudButton);
            if(autoMode) GUI.Box(useRect,trip.Phase==PassengerTrip.State.AtCurb?"STEP OUT / E":
                trip.Phase==PassengerTrip.State.Seated?(window?"CABIN / E":"WINDOW / E"):
                trip.Phase == PassengerTrip.State.Paid ? "PAID Rs 52" :
                runTime >= RideSchedule.AutoDeparture ? "DEPARTED" :
                trip.Phase == PassengerTrip.State.Booked ? "BOARD Rs 52" : "BOOK Rs 52", hudButton);
            else GUI.Box(useRect, seated ? (window ? "AISLE" : "WINDOW") : "BOARD / E", hudButton);
            if (!seated) GUI.Box(runRect, "RUN / SHIFT", hudButton);
            if (!seated && (Application.isMobilePlatform || Input.touchCount > 0))
            {
                GUI.Box(new Rect(stickAnchor.x - 42, stickAnchor.y - 42, 84, 84), "", hudCard);
                Vector2 knob = stickAnchor + new Vector2(stick.x, -stick.y) * 29f;
                GUI.Box(new Rect(knob.x - 14, knob.y - 14, 28, 28), "");
            }
            if (resetHint > 0 || !started || completed)
                GUI.Label(new Rect(left + 5, top + 124, width - 12, 85), completed ? (autoMode && seated ? "Step out at the curb. R resets this sample only." : "Press R or tap RESET to repeat.") :
                    resetHint > 0 ? hint : "WASD / left area to move. Hold right mouse or drag right to look.", hudSmall);
        }
    }
}
