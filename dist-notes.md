Private test build 0.1.0 — not approved for public release.

Test update: restore keyboard scan codes for key-down and key-up. Christian confirmed the correction works. Latest UI cleanup removes branding from the plugin name/title and the redundant enable checkbox; saving a valid mapping starts synchronization. Hai-o-Pai Racing remains the plugin author. Quick UI/save retest pending.

- Configurable controller and 1-based button number, with a 15-second learn mode.
- Configurable input polarity and ignition key (A–Z, 0–9, F1–F12).
- One-second delay on driving entry and continuous switch monitoring.
- Live switch/ignition status and per-user saved settings.
- Hai-o-Pai Racing logo, English README and German instructions.
- No SimHub dependencies or personal controller mappings included in the download.

Build and automated entry/settings tests passed against the locally installed SimHub assemblies. The configurable plugin and its GUI still need the hardware acceptance checklist in docs/TESTING.md. The previous fixed-configuration version remains installed on the test rig.

Download the ZIP, close SimHub, back up any existing SimRig.LmuIgnition.dll and follow README.md. Do not load both versions simultaneously.
