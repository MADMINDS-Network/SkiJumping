# Play the first jump

[Issue #2](https://github.com/MADMINDS-Network/SkiJumping/issues/2) covers one automatic jump on K120 / H135. The player starts the run and chooses Retry. Take-off, ski closure and landing are automatic for this ticket. Tilt, timed taps and judges come in later tickets.

## In Unity

Open the repository root with Unity **6000.7.1f1**. Open `Assets/Scenes/Hill.unity`, choose a landscape Game view and press Play. The scene creates the hill and skier on startup. Click to start and click **Retry** on the results screen. Space also performs either action in the editor.

## Build and test on Windows

Install Android Build Support with the SDK, NDK and OpenJDK modules for this editor through Unity Hub. Close the project in the editor before running the commands below from the repository root. The script looks under `D:\Programs\Unity\Hub\Editor`. Set `UNITY_EDITOR` to the full path to `Unity.exe` for another location.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools\Unity.ps1 -Action Test
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools\Unity.ps1 -Action Capture
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools\Unity.ps1 -Action Android
```

- **Test** runs the Edit Mode suite and writes `Builds/EditMode.xml`. Each test drives an attempt with timestamped inputs through `JumpAttempt.Advance`. The scene test checks the camera, stage labels, score and Retry in a temporary copy of the hill.
- **Capture** renders the sequence to `Builds/Frames` using the editor's graphics device. These images help check framing and text. They do not exercise phone input.
- **Android** builds `Builds/SkiJumping.apk` for ARM64 with IL2CPP. The first build may need to download Gradle dependencies. Each command writes its log under `Builds/`.

## On a phone

Copy the APK to an ARM64 Android phone running Android 8.0 or later and open it to install. With a USB debugging connection and an authorised device, you can instead run `adb install -r Builds\SkiJumping.apk`. Launch **Ski Jumping**.

1. Check that the gate appears in landscape and the camera faces the seated skier. Tap anywhere to start.
2. Watch the speed increase during the inrun. The skis leave the lip, open into a V and close before contact. The flight readout shows progress along the hill. The landing distance should stay fixed during the outrun.
3. Check for **140.0 m** and **96.0 distance points** with the current automatic settings. These are a repeatability check for this build. Flight tuning can change the distance. The initial 0.3-second ski closure and rounding up on exact ties are provisional playtest choices.
4. Tap **Retry**. The gate should reappear with no previous score. Start another run and compare the results.
