# Acceptance checklist — 0.1.0

Automated checks cover timing, bounded retries, no output during delay or lost focus, re-entry, OFF behavior, settings validation and XML serialization. They do not prove physical input, GUI behavior, LMU integration or cold-start state reporting.

## Community test checklist

- [ ] Plugin appears and its settings page opens on the installed SimHub version.
- [ ] New installation is disabled and no personal controller is preselected.
- [ ] Controller refresh and manual button selection work.
- [ ] Learn detects exactly one switch; multiple changes and timeout are explained.
- [ ] Live OFF/ON display agrees with the physical switch, including inverted input.
- [ ] Settings survive a SimHub restart.
- [ ] Saving a valid mapping enables synchronization without an extra checkbox; learning pauses it until Save.
- [ ] Switch already ON before LMU starts: enter car, ignition ON after at least one second.
- [ ] Switch OFF: entry leaves ignition OFF.
- [ ] Leave car and re-enter with unchanged ON switch: ignition becomes ON again.
- [ ] Manual ON/OFF changes continue to work in the car.
- [ ] Pause/menu/replay produces no key presses; return to driving is delayed.
- [ ] Another foreground application receives no ignition key presses.
- [ ] USB disconnect/reconnect does not crash SimHub or leave a key held.
- [ ] Cold Windows/SimHub start with the switch held ON: record whether the initial state is reported.
- [ ] A second controller/button box is tested, or the limited tested hardware is clearly stated.
- [ ] Previous working DLL can be restored.

Record the test date, SimHub and LMU versions, device, outcome and relevant log lines. The one-second timing and basic synchronization of the earlier hard-coded plugin were confirmed by Christian on 23 December 2026; this is not acceptance of the new configuration UI.

## First configurable-build test, 23 December 2026

Controller learning/settings were usable, and the log showed correct button-4 ON/OFF transitions and requests via I. LMU did not respond although a physical I key worked. Code review found scan code zero in the configurable build, whereas the previously working build supplied 0x17 for I. The updated build maps the configured virtual key to its Windows scan code for both press and release. Build/logic checks pass; the corrected hardware test remains pending.

Christian subsequently confirmed the scan-code-corrected version works. Requested UI cleanup: use the neutral plugin/title name, retain Hai-o-Pai Racing as author, and start synchronization automatically when a valid mapping is saved.

Christian subsequently accepted the cleanup ("1A") and authorized publication. The configurable plugin is released as a public preview tested on our Racebox GTR/LMU rig. Unchecked items above remain a community checklist, not a claim that every edge case or other controller has been verified.
