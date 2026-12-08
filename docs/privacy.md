# Privacy policy

Voice Without Borders shares your microphone and computer sound with **one other computer that you choose**, on your own local network. It has no accounts, no servers, no ads and no analytics.

## What leaves your computer

- **Audio** from the microphone and the sound output you pick, only while streaming is on, and only to the computer you entered (name or address on your local network). Every packet is encrypted and authenticated with AES-256-GCM using a key derived from your shared key. Nothing is recorded or stored.
- **Small control messages** to that same computer: a heartbeat once a second while streaming (to show whether the link works), and *Find* requests on your local network when you look for the other computer. They carry this computer's name and a random id, encrypted the same way.
- **Update check** (copies downloaded from GitHub only): when the app opens or you press *Check for updates*, it asks GitHub (`api.github.com`) for the latest release, and downloads the installer from GitHub if you choose *Update now*. GitHub sees your IP address, as with any web request; see [GitHub's privacy statement](https://docs.github.com/site-policy/privacy-policies/github-general-privacy-statement). The Microsoft Store version never does this: the Store updates it.

Nothing is sent to the developer or anyone else.

## What stays on your computer

Your settings (device choices, the other computer's name, hotkeys, overlay position) are saved in `%AppData%\VoiceWithoutBorders\settings.json`. The shared key in that file is encrypted with Windows DPAPI under your user account. Uninstalling the app and deleting that folder removes everything.

## Microphone access

Windows asks for, and lets you revoke, microphone access in **Settings > Privacy & security > Microphone**. The app uses the microphone only while it is streaming with *Microphone on*.

## Contact

Questions or concerns: open an issue at <https://github.com/Lunat1q/VoiceWithoutBorders/issues>.

*Last updated: 7 December 2026.*
