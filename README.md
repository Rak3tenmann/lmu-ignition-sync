<p align="center"><img src="assets/hai-o-pai-racing.png" width="260" alt="Hai-o-Pai Racing"></p>

# LMU Ignition Sync

A small SimHub plugin by **Hai-o-Pai Racing** that makes a maintained ON/OFF ignition switch follow its position in **Le Mans Ultimate**.

**0.1.0 public preview.** The configurable plugin has been tested on our LMU rig with a Racebox GTR button box. Other controllers and unusual startup/reconnect sequences need wider community testing; see the acceptance checklist below.

When you enter driving mode, the plugin waits **one second**, then compares the controller switch with LMU's reported ignition. If they differ, it presses your configured ignition key. During driving, changing the switch continues to synchronize the ignition. Matching states produce no key press.

## Requirements

- Windows, SimHub and Le Mans Ultimate.
- A maintained controller/button-box switch that reports a joystick button state.
- A keyboard binding for **Ignition** in LMU, for example **I**.
- SimHub running at the same privilege level as LMU.

No additional service, scheduled task or background application is installed. There is no network code or telemetry upload in this plugin.

## Installation and setup

1. Close SimHub. If replacing our earlier local build, back up `SimRig.LmuIgnition.dll` first.
2. Copy **only** `SimRig.LmuIgnition.dll` from the test package into the SimHub installation folder, alongside `SimHubWPF.exe`.
3. Start SimHub and enable **LMU Ignition Sync** in its plugin list if required. The author is **Hai-o-Pai Racing**.
4. Open **LMU Ignition Sync** in SimHub. Select your controller.
5. Click **Learn switch**, leave the switch OFF briefly, then move it ON within 15 seconds. The detected button uses **1-based numbering**. You can also enter the button number manually.
6. Select the ignition key that matches LMU's binding. Default: **I**. Supported: A–Z, 0–9, F1–F12, without modifiers.
7. Click **Save settings** to start synchronization automatically. Check the live switch display in both physical positions. Use **Invert switch** if necessary, then save again.
8. Start LMU, leave the ignition switch ON, enter the car and wait one second. LMU must have keyboard focus.

Learning pauses synchronization until you save settings again. No additional enable checkbox is required. To disable the plugin completely, use SimHub's plugin list. Settings are stored per Windows user in `%LOCALAPPDATA%\HaiOPaiRacing\LmuIgnitionSync\settings.xml`.

## Testing and known limits

See the [acceptance checklist](docs/TESTING.md) and [German instructions](docs/ANLEITUNG-DE.md).

- Entry detection uses SimHub's LMU running/menu/pause/replay state. Its exact behavior across sessions and LMU versions still needs testing.
- Some controllers do not immediately supply an already-held input after acquisition. Verify the live state after a cold start; the plugin cannot reconstruct a physical state that the device has not reported.
- Keys are sent only while LMU is the foreground application. VR users must also keep the game window focused.
- Two bounded attempts per mismatch are allowed, separated by at least 1.5 seconds. A new driving entry or switch change rearms the check. It does not spam keys indefinitely.
- Unavailable ignition telemetry blocks key output. A reported value of zero is treated as OFF; stale telemetry remains a possible integration limitation.
- Controller instance identity is saved. After changing USB ports, select and save the device again if necessary.
- Only LMU is supported. This does not start the engine or operate the starter.

## Build from source

Run `powershell -File .\build.ps1` on Windows with SimHub installed, or pass `-SimHubPath 'D:\SimHub'`. The script uses the Windows .NET Framework compiler, compiles against your local SimHub/SharpDX assemblies, runs the logic/settings tests and produces `dist/LMU-Ignition-Sync-0.1.0-test.zip`.

Proprietary SimHub assemblies and third-party libraries are **not** redistributed. The plugin uses the host's existing assemblies. The DLL name deliberately matches the earlier local version so the two are not loaded side by side.

## Uninstall / rollback

Close SimHub, remove `SimRig.LmuIgnition.dll`, or replace it with your backed-up version. Restart SimHub. Optionally remove the settings directory above. No LMU configuration is changed by installing or removing the plugin.

## Contributing and license

Ideas, bug reports and pull requests are welcome. Please include SimHub/LMU versions, controller name, exact switch sequence and the relevant `[Hai-o-Pai LMU Ignition]` log lines; remove personal details first.

Source code: [MIT](LICENSE). Logo and branding: [separate terms](BRANDING.md). This is an independent community project, not affiliated with SimHub or Motorsport Games.
