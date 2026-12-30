# Last Light | Patna curb comparison
**Unity 6.3 source prototype, not an APK.** Original assets and no account, telemetry, package downloads or browser game changes are required by the prototype itself. One small fictionally staged approach to Patna Junction; not a full city, train simulator or claim of Android performance.

**Native port 0.2.0:** Start with **[NATIVE-PORT.md](NATIVE-PORT.md)** for the new default Junction–Golghar NPC passenger ride, fares, curb exit, native save, and what remains before a full app. **[VERIFICATION.md](VERIFICATION.md)** records the actual checks for this source snapshot. No APK is enclosed.

## Open and play
1. Download the source ZIP from GitHub's Code menu and extract it, or clone the repository. The project root is the folder containing `Assets`, `Packages` and `ProjectSettings`. Select this project root in Unity Hub, not the `Assets` subfolder.
2. In Unity Hub add that folder and open with **Unity 6000.3.30f1** ([official pinned Unity release](https://unity.com/releases/editor/whats-new/6000.3.30f1)). Let the Editor finish importing. It uses the **Built-in Render Pipeline**, Unity's built-in modules and no asset-store or URP package. Use a legitimately activated Editor you already have access to.
3. Choose **Last Light → Set scene and play** from the Editor menu, or open **Assets/LastLight/Scenes/LastLightPatnaPrototype.unity** and press Play. The entry scene is intentionally empty in edit mode; the scene and original models assemble when Play starts.

### Auto to Golghar (default)

1. Cross both wet crosswalks and stop at the ochre curb. The timer starts when you first move or use an action.
2. Press **E** or tap **BOOK Rs 52** to reserve a seat for free. Wait for the auto to stop at 15 seconds, then press **E** or tap **BOARD Rs 52**. Board promptly to finish getting seated before it departs at 31 seconds.
3. Press **E** or tap **CABIN** or **WINDOW** while riding to change the view. When the auto stops at Golghar at 50 seconds, press **E** or tap **STEP OUT**. On a fresh run, the ₹52 fare settles once on exit and the sample wallet reads ₹9,948.

### Train comparison

1. Before moving, press **T** or tap **AUTO / T** to switch to Train. Cross both wet crosswalks and stand on the yellow mark at Track 1.
2. The train stops at 18 seconds and the doors start opening at 19 seconds. When they are fully open, press **E** or tap **BOARD / E**. The boarding window closes at 42 seconds and the train departs at 43 seconds.
3. Press **E** or tap **WINDOW** or **AISLE** to change the view. The comparison ends at 60 seconds.

On desktop, use **WASD** to move, **Shift** to run, and right-drag to look. On touch, drag from the lower-left to move, drag on the right to look, and hold **RUN** with a second finger. Press **R** or tap **RESET** to restart and clear the prototype's saved ride. Press **M** or tap **SOUND** to toggle audio.

## Build the Android dev APK
Use Unity Hub to add **Android Build Support**, **Android SDK & NDK Tools** and **OpenJDK** to the same Editor. In **File → Build Profiles**, switch to Android. Choose **Last Light → Build Android DEVELOPMENT APK**. Select the destination. The helper uses ARM64, Android 8+ as the requested minimum, GLES3 and the Editor's debug signing flow; this is not a store release. It calls the native Unity build pipeline and reports success or errors, rather than generating a placeholder.
  
Batch mode (adapt the path for your machine):
```
Unity -batchmode -quit -buildTarget Android -projectPath "/path/to/last-light-unity-prototype" -executeMethod LastLight.Editor.PrototypeBuild.AndroidFromCommandLine -logFile "/path/to/unity-build.log"
```
Expected output: `Builds/Last-Light-Patna-Unity-Dev.apk` under the project. On an Android test device you control, install that debug build via the normal Android developer workflow (e.g. local USB debugging and `adb install -r` with the resulting APK), and launch **Last Light - Patna Prototype**. No upload or store submission. Official [Android setup](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup) and [build pipeline](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/BuildPipeline.BuildPlayer.html).

## Evidence and comparison protocol
- **Checked in this environment:** `python3 Checks/verify_source.py` inspects project/scene consistency and simulates the deterministic route contract. It does **not compile C# or run Unity**. The Unity menu **Last Light → Verify journey rules** runs the actual C# rail/auto transition checks after the Editor has imported the project.
- **Not run here:** Editor import/Play Mode, Android build, APK install, real handset FPS. An installable native APK requires a legitimately activated matching Editor and Android toolchain; read VERIFICATION.md for this snapshot. No APK is enclosed.
- Compare on the **same physical phone**, same resolution/orientation, route, brightness/refresh-rate and no screen capture during timing. Run the train path three times cold, once after at least 10–15 minutes continuous play; use Auto separately. Record device/OS, build hash, arrival-to-board delay, dropped input, interval p95, >50 ms stutters, load time and any heat-related decline. Compare smooth walk→sprint→brake and turn animation, screen-safe independent touch controls and seat-to-window transitions. The HUD's average FPS and p95 are **local application frame intervals**, not a present-to-display trace. A reasonable initial quality gate is a sustained 30 fps with p95 at or below 40 ms, to verify on hardware.
- Read **Checks/route-contract.json** for exact axes, clocks and anchors shared with the independent engine test. Auto mode is a separate fixture; do not compare Auto runs against the baseline train.
- Visual note: this uses programmatic geometry, simple fog/daylight, synthesized ambience and wet-surface colour/specular cues. No live regional imagery, no screen-space reflections, no photoreal rig and no export of gameplay recording. This is a deliberately small native feel/performance experiment. Additional original asset packs are separate until integrated and tested by the Editor.
