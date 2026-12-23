First public preview of **LMU Ignition Sync**, a SimHub plugin by Hai-o-Pai Racing.

Use a maintained controller switch for LMU ignition. On driving entry the plugin waits one second, compares switch and ignition state, and sends the configured ignition key only when needed.

- Configurable controller and 1-based button number, with a 15-second learn mode.
- Configurable input polarity and ignition key (A–Z, 0–9, F1–F12).
- One-second delay on driving entry and continuous switch monitoring.
- Live switch/ignition status and per-user saved settings.
- Hai-o-Pai Racing logo, English README and German instructions.
- No SimHub dependencies or personal controller mappings included in the download.

Tested on our LMU rig with a Racebox GTR button box. Automated timing/settings tests pass. Other controllers and cold-start/reconnect cases need broader testing; reports and pull requests are welcome. This is a **pre-release**, not a claim of compatibility with every controller. Source code is MIT-licensed.

**Installation:** Download `LMU-Ignition-Sync-0.1.0-test.zip`, close SimHub, back up any existing `SimRig.LmuIgnition.dll`, then copy the supplied DLL into the SimHub program folder. Start SimHub and follow README.md. Only one version of the plugin should be installed.
