# WindowsFoulPlayer

## Personal Windows Access Alert Prototype

WindowsFoulPlayer is a personal Windows security prototype designed to help detect, document, and alert the owner about suspected unauthorized access attempts on their own Windows computer.

The application displays a verification window after launch / Windows login. If the verification fails, is cancelled, times out, or the window is closed, WindowsFoulPlayer creates a local evidence session containing logs, screenshots, optional webcam captures, optional screen recordings, optional webcam recordings, and optional Telegram alerts.

> This project is intended only for personal, defensive, educational, and authorized use.
>
> It must only be used on devices owned by the user or on systems for which the user has explicit, informed, and lawful authorization.

Unauthorized installation, monitoring, surveillance, data collection, or execution on a third-party device is strictly prohibited.

---

## Current Project Status

```text
Current stable baseline: V4
Current development branch: V5
Platform: Windows
Framework: C# / .NET Windows Forms
Status: V5 feature-complete candidate for monitoring/capture features
```

The public repository originally contained the stable **V4 milestone**. The current V5 development branch extends that stable base with major local recording features, richer webcam monitoring, improved logging, stronger Debug / Release separation, and improved Telegram session information.

The project is currently at the following stage:

```text
V4 stable baseline
        ↓
V5 development branch
        ↓
Core monitoring/capture features implemented
        ↓
Pending: full regression testing, code cleanup, UI improvement, final release packaging
```

---

## Important Safety and Privacy Notice

This software may process sensitive data depending on configuration, including:

- screenshots;
- webcam photos;
- webcam videos;
- screen recordings;
- local logs;
- device name;
- Windows username;
- timestamps;
- public IP address;
- approximate IP-based location;
- Telegram alert data.

Do not use this software on a device that you do not own or control without explicit lawful authorization.

Do not use this software to monitor another person without their knowledge and consent.

Do not commit real configuration files, Telegram tokens, chat IDs, screenshots, webcam captures, videos, logs, or generated session folders to this repository.

---

## Core Concept

WindowsFoulPlayer works around a simple flow:

```text
Application starts
        ↓
Verification window appears
        ↓
User must confirm identity with the configured password
        ↓
If verification succeeds:
    application can open configuration or exit normally

If verification fails / times out / is cancelled / window is closed:
    the protocol is triggered
        ↓
    local session folder is created
        ↓
    local evidence is collected according to configuration
        ↓
    optional Telegram alert is sent
        ↓
    optional repeated / video monitoring continues
        ↓
    manual stop shortcut can stop monitoring
```

Trigger causes currently handled include:

- wrong password;
- cancel button clicked;
- countdown timeout;
- verification window closed.

---

## Current Feature Overview

### Verification

WindowsFoulPlayer includes a verification window with:

- configurable countdown duration;
- password verification;
- confirm button;
- cancel button;
- trigger on incorrect password;
- trigger on cancellation;
- trigger on timeout;
- trigger on window close;
- optional access to the configuration form after successful verification.

### Session Creation

When the protocol is triggered, the application creates a dedicated session folder.

The session can contain:

```text
session_folder/
    logs/
    screenshots/
    webcam/
    screen_recordings/
    webcam_recordings/
```

The exact files depend on the active configuration.

### Logging

Each triggered session creates a local log file containing information such as:

- trigger cause;
- timestamp;
- Windows machine name;
- Windows username;
- session folder path;
- screenshot path if enabled;
- webcam photo path if enabled;
- screen recording folder path;
- webcam recording folder path;
- selected webcam monitoring mode;
- selected screen monitoring mode;
- public IP result if enabled;
- approximate IP-based location if enabled;
- Telegram status;
- repeated screenshot events;
- repeated webcam photo events;
- screen recording start / stop events;
- webcam recording start / stop events;
- file size limit stops;
- manual stop event.

### Screenshot Capture

The application can capture an initial screenshot when the protocol is triggered.

Screenshot behavior includes:

- enable / disable initial screenshot;
- local storage inside the session folder;
- optional sending of the initial screenshot through Telegram;
- local log entry with the screenshot path.

### Repeated Screenshots

WindowsFoulPlayer can continue taking screenshots after the protocol is triggered.

Configurable options include:

- enable / disable repeated screenshots;
- screenshot interval in seconds;
- maximum monitoring duration in minutes;
- local-only storage for repeated screenshots;
- repeated screenshot entries in the session log.

Repeated screenshots are not automatically sent through Telegram.

### Screen Recording — V5

V5 adds local screen video recording using FFmpeg.

Screen monitoring now supports two main modes:

```text
1. Screenshots
2. Screen recording
```

Screen recording features include:

- local recording of the Windows desktop;
- dedicated `screen_recordings` folder inside the session;
- FFmpeg-based recording;
- screen recording mode shown in Telegram alerts;
- screen recording folder path shown in Telegram alerts;
- screen recording start / stop logs;
- manual stop support;
- Release publish support with FFmpeg included.

Supported screen recording duration modes:

```text
Whole session
    Records until manual stop or configured file size limit.

First minutes
    Records only the configured first X minutes.

Interval
    Records for a configured duration, waits a configured interval,
    then records again.
```

Screen recording also includes a configurable maximum video file size.

### Webcam Capture

The original webcam behavior captured one webcam photo at protocol start.

V5 keeps that behavior and adds advanced webcam monitoring modes.

Webcam monitoring modes:

```text
1. Initial photo only
2. Repeated photos
3. Webcam video recording
```

### Webcam Initial Photo

If webcam monitoring is enabled and the mode is not webcam video recording, the application can capture one webcam photo at protocol start.

The photo is stored locally in the session folder and can optionally be sent through Telegram.

### Repeated Webcam Photos — V5

V5 adds repeated webcam photo capture.

Configurable options include:

- enable webcam monitoring;
- select webcam device;
- choose `Repeated photos` mode;
- set interval in seconds;
- store repeated webcam photos locally;
- write each repeated webcam photo path to the session log.

Repeated webcam photos are not automatically sent through Telegram.

### Webcam Video Recording — V5

V5 adds local webcam video recording using FFmpeg and DirectShow.

Webcam video features include:

- webcam device selection in the configuration UI;
- storage of both webcam index and webcam device name;
- FFmpeg recording using the exact DirectShow webcam device name;
- dedicated `webcam_recordings` folder inside the session;
- webcam recording start / stop logs;
- webcam recording mode shown in Telegram alerts;
- webcam recording folder path shown in Telegram alerts;
- manual stop support;
- maximum file size limit.

Supported webcam recording duration modes:

```text
Whole session
    Records until manual stop or configured file size limit.

First minutes
    Records only the configured first X minutes.
```

The default webcam recording file size limit is intended to be **200 MB**.

Important design decision:

```text
If the webcam video reaches the configured maximum file size,
the webcam recording stops and does not automatically restart.
```

This is intentional to prevent uncontrolled disk usage and avoid saturating the PC storage.

### Telegram Alerts

WindowsFoulPlayer can optionally send Telegram alerts when the protocol is triggered.

Telegram features include:

- enable / disable Telegram;
- configurable bot token;
- configurable chat ID;
- test Telegram button;
- optional initial screenshot sending;
- optional initial webcam photo sending;
- local fallback logging of Telegram status;
- offline / failed alert queue support;
- Telegram alert enrichment with V5 monitoring modes.

The Telegram alert can include:

- trigger cause;
- timestamp;
- machine name;
- Windows username;
- public IP if enabled;
- approximate location if enabled;
- screen monitoring mode;
- screen recordings folder if screen recording is enabled;
- webcam monitoring mode;
- webcam recordings folder if webcam video recording is enabled;
- session folder path.

Videos are not sent through Telegram in the current V5 design.

### Offline Telegram Queue

The application includes a local outgoing queue for failed Telegram alerts.

If Telegram sending fails, the alert can be saved locally for later retry.

This helps with cases such as:

- no internet connection;
- invalid / temporarily unavailable Telegram access;
- temporary network failure;
- delayed availability after Windows login.

### Public IP and Approximate Location

The application can optionally retrieve:

- public IP address;
- approximate location based on the public IP.

The location is approximate and IP-based only. It is not GPS tracking.

If IP lookup or location lookup fails, the application uses safe fallback values such as:

```text
unavailable
disabled
```

### Manual Stop Shortcut

WindowsFoulPlayer includes a configurable manual stop shortcut.

When the protocol is active, the stop shortcut can stop active monitoring immediately, including:

- repeated screenshot timer;
- screen recording;
- repeated webcam photo timer;
- webcam recording;
- active hotkey registration;
- local session logging.

The manual stop shortcut is designed to remain immediate and should not wait for slow network operations.

### Startup with Windows

The application can optionally be configured to start with Windows.

This is controlled through the configuration UI.

### Maintenance Tools

The configuration UI includes maintenance-related tools such as:

- open sessions folder;
- open logs folder;
- open outgoing Telegram queue folder;
- reset configuration;
- automatic cleanup of old sessions;
- session retention days.

### Configuration Recovery

The project includes logic around local configuration management and should preserve the principle that:

- real user configuration must remain local;
- sensitive values must not be committed;
- corrupted configuration should be handled safely.

Further hardening of corrupted configuration recovery remains part of the remaining work.

---

## V5 Developments Added Since V4

The following major developments have been added in the V5 branch.

### 1. Project Cleanup

- Project namespace cleaned to `WindowsFoulPlayer`.
- Project file renamed more cleanly.
- Build output cleaned.
- Debug / Release separation improved.
- Release builds ignore `DebugMode` even if enabled in `config.json`.

### 2. Improved Protocol Startup Order

The protocol now starts local monitoring earlier so that slow network operations do not unnecessarily delay local evidence collection.

In particular:

```text
initial local captures
        ↓
monitoring starts
        ↓
IP / location / Telegram operations continue
```

This improves reliability when internet, Telegram, or location lookup is slow.

### 3. Screen Recording

V5 adds local desktop video recording through FFmpeg, including:

- `screen_recordings` folder;
- whole-session mode;
- first-minutes mode;
- interval mode;
- maximum file size limit;
- logging;
- Telegram path reporting;
- manual stop integration.

### 4. Advanced Webcam Monitoring

V5 adds three webcam monitoring modes:

- initial photo only;
- repeated webcam photos;
- webcam video recording.

This includes:

- webcam device name storage;
- repeated photo interval;
- FFmpeg webcam recording;
- `webcam_recordings` folder;
- first-minutes video mode;
- whole-session video mode;
- maximum webcam video file size limit;
- stop-on-size-limit behavior;
- Telegram webcam mode reporting.

### 5. Telegram Message Enrichment

Telegram alerts now include clearer monitoring information:

- screen monitoring mode;
- screen recording folder when relevant;
- webcam monitoring mode;
- webcam recording folder when relevant;
- session folder.

### 6. Expanded Logging

The local session log now contains more information about:

- screen monitoring mode;
- webcam monitoring mode;
- webcam repeated photo interval;
- webcam recording duration mode;
- screen recording events;
- webcam recording events;
- size limit stops.

### 7. UI Configuration Expansion

The setup interface now includes additional controls for:

- screen monitoring mode;
- screen recording duration mode;
- screen recording interval settings;
- screen recording max file size;
- webcam monitoring mode;
- webcam repeated photo interval;
- webcam recording duration mode;
- webcam recording max file size.

### 8. Publish Support for FFmpeg

The project includes FFmpeg in the publish output so that recording features can run outside Visual Studio, assuming the expected FFmpeg path is present.

Expected location in the application output:

```text
tools/ffmpeg/ffmpeg.exe
```

---

## Build Types

### Debug Build

The Debug build is intended for development only.

It may include:

- debug-only message boxes;
- developer diagnostics;
- internal testing behavior;
- visible debug controls.

### Release Build

The Release build is intended for normal use.

It should enforce:

- no debug popups;
- no developer-only UI;
- `DebugMode` ignored even if manually enabled in configuration;
- clean user-facing behavior;
- local logging without intrusive technical popups.

---

## Build and Publish

### Build

From the project root:

```powershell
dotnet build
```

### Publish Release

Example publish command:

```powershell
dotnet publish .\WindowsFoulPlayer.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o C:\WFP_Publish_V5
```

After publishing, verify that the output folder contains the required application files and FFmpeg path:

```text
C:\WFP_Publish_V5\
    WindowsFoulPlayer.exe
    tools\
        ffmpeg\
            ffmpeg.exe
```

---

## Repository Safety

This repository must not include generated or sensitive local data.

Do not commit:

- real `config.json`;
- Telegram bot tokens;
- Telegram chat IDs;
- screenshots;
- webcam photos;
- screen recordings;
- webcam recordings;
- logs;
- session folders;
- outgoing Telegram queue files;
- published builds;
- compiled executables;
- `bin/`;
- `obj/`;
- `.vs/`.

Use a `.gitignore` file to exclude generated and sensitive local files.

If a sensitive file was already committed previously, adding it to `.gitignore` is not enough. It must also be removed from Git tracking.

---

## Suggested Session Folder Structure

A triggered session may look like this:

```text
sessions/
    2026-xx-xx_xx-xx-xx_trigger-cause/
        logs/
            session_log.txt
        screenshots/
            screenshot_yyyy-mm-dd_hh-mm-ss.png
        webcam/
            webcam_yyyy-mm-dd_hh-mm-ss.png
        screen_recordings/
            screen_recording_yyyy-mm-dd_hh-mm-ss.mp4
        webcam_recordings/
            webcam_recording_yyyy-mm-dd_hh-mm-ss.mp4
```

Actual folder names and files may vary depending on the current implementation and active configuration.

---

## Known Limitations

The current V5 development branch is functional but not yet final.

Known limitations / points to verify include:

- full V5 regression testing is not yet complete;
- UI remains visually basic WinForms styling;
- some large form files still need formatting and cleanup;
- FFmpeg failure logs could be more detailed;
- webcam availability errors could be clearer;
- configuration recovery could be hardened further;
- Telegram setup is still manual;
- no dedicated Telegram setup assistant yet;
- videos are not sent via Telegram;
- repeated screenshots and repeated webcam photos are local-only;
- webcam video stops at file size limit and does not restart automatically by design;
- screen recording and webcam recording rely on FFmpeg being present in the expected output path.

---

## Remaining Work / Roadmap

### Priority 1 — Full V5 Regression Testing

Before merging V5 into the main stable branch or publishing it as a final release, test the main combinations:

```text
1. Screenshots only + webcam disabled
2. Screenshots only + initial webcam photo
3. Repeated screenshots + initial webcam photo
4. Repeated screenshots + repeated webcam photos
5. Repeated screenshots + webcam video
6. Screen recording + webcam disabled
7. Screen recording + initial webcam photo
8. Screen recording + repeated webcam photos
9. Screen recording + webcam video
10. Manual stop during repeated screenshots
11. Manual stop during screen recording
12. Manual stop during repeated webcam photos
13. Manual stop during webcam recording
14. Telegram enabled
15. Telegram disabled
16. Telegram with invalid credentials / offline queue
17. Public IP enabled / disabled
18. Approximate location enabled / disabled
19. Release build
20. Published executable outside Visual Studio
21. Windows virtual machine test
```

### Priority 2 — Code Cleanup

The V5 branch should be cleaned before final release:

- apply consistent indentation;
- remove excessive blank lines;
- shorten or wrap long lines;
- format large files;
- use `.editorconfig`;
- run `dotnet format`;
- review `VerificationForm.cs`;
- review `SetupForm.cs`;
- keep UI code and service code clearly separated.

### Priority 3 — UI Styling and Usability

The current UI is functional but visually basic.

Possible improvements:

- create a centralized `UiStyleService`;
- apply consistent fonts;
- improve margins and spacing;
- modernize buttons;
- make sections look like cards;
- improve tab layout;
- make the verification window more polished;
- make the setup form more readable;
- improve labels and explanatory helper text;
- avoid adding heavy external UI dependencies unless necessary.

Recommended direction for the next UI step:

```text
Keep native WinForms
+ add a custom style service
+ improve layout progressively
```

### Priority 4 — Telegram Setup Assistant

Planned improvement:

- guide the user through BotFather setup;
- paste bot token;
- send `/start` to the bot;
- retrieve chat ID automatically through Telegram API;
- save token and chat ID;
- test message sending;
- handle invalid token / no update / wrong chat ID cases.

### Priority 5 — Better Error Diagnostics

Improve logs and user-visible setup messages for:

- missing FFmpeg executable;
- FFmpeg starts then exits immediately;
- webcam already in use;
- webcam device name missing;
- invalid webcam device;
- failure to capture screenshot;
- failure to capture webcam photo;
- permission or path errors;
- Telegram failures;
- IP lookup timeout;
- location lookup timeout.

### Priority 6 — Session Summary

Add a clear `session_summary.txt` file for each triggered session.

Possible content:

- trigger time;
- trigger cause;
- machine name;
- Windows username;
- public IP result;
- approximate location result;
- screenshot status;
- webcam photo status;
- number of repeated screenshots;
- number of repeated webcam photos;
- screen recording files;
- webcam recording files;
- Telegram status;
- stop reason;
- errors encountered.

### Priority 7 — Configuration Hardening

Improve local configuration handling:

- detect corrupted `config.json`;
- back up corrupted config as `.bak`;
- recreate safe default config;
- notify through setup UI;
- validate values more strictly;
- prevent invalid recording intervals or impossible combinations;
- protect sensitive values from accidental logging.

### Priority 8 — Release Packaging

Before a final V5 release:

- publish Release build;
- verify `DebugMode` cannot show debug behavior;
- verify FFmpeg is present;
- verify clean startup on a fresh Windows machine / VM;
- verify no private config is included;
- verify `.gitignore`;
- verify README and license;
- tag the release;
- attach or document published build process.

### Priority 9 — Documentation

Documentation should be completed before public release:

- update README;
- update license / restrictive use notice;
- add build instructions;
- add configuration instructions;
- add Telegram setup guide;
- add troubleshooting section;
- add privacy and safety notice;
- add release notes;
- add changelog.

---

## Development Branch Strategy

Recommended Git workflow:

```text
main
    Stable public branch, currently representing V4 or the latest stable release.

v5-dev
    Development branch containing V5 changes.
```

Recommended process:

```text
1. Keep main stable.
2. Develop and test V5 on v5-dev.
3. Commit V5 changes in logical commits.
4. Push v5-dev to GitHub.
5. Test the branch.
6. Open a Pull Request into main.
7. Merge only after tests pass.
8. Tag the stable V5 release.
```

Suggested tags:

```text
v4.0-stable
v5.0-release-candidate
v5.0-stable
```

---

## Third-Party Components

### FFmpeg

The V5 recording features rely on FFmpeg.

Expected path:

```text
tools/ffmpeg/ffmpeg.exe
```

FFmpeg is a third-party component. Its licensing and redistribution requirements must be reviewed before distributing builds that include FFmpeg.

### DirectShow / OpenCV

Webcam handling uses Windows webcam device access and OpenCV-based photo capture.

The webcam video path uses FFmpeg DirectShow input and depends on the exact webcam device name.

---

## Troubleshooting Notes

### Screen or Webcam Recording Does Not Start

Check:

- `tools/ffmpeg/ffmpeg.exe` exists in the output folder;
- the application has permission to create session folders;
- the selected webcam is available;
- the webcam is not already used by another application;
- the webcam device name is correctly saved in configuration;
- the log contains `failed to start`.

### Webcam Turns On Then Off Immediately

This usually indicates FFmpeg started and exited immediately.

The webcam recording command should avoid forcing an unsupported input framerate before the DirectShow input.

The more compatible approach is to allow the webcam input to open normally and apply the output frame rate after input selection.

### Telegram Does Not Send

Check:

- Telegram is enabled;
- bot token is valid;
- chat ID is valid;
- the user has started the bot;
- internet connection is available;
- outgoing queue folder contains pending alerts.

### Published Build Does Not Record

Check:

- FFmpeg is copied to the publish output;
- the publish command did not omit the `tools` folder;
- the executable is launched from the expected folder structure.

---

## License

This project is distributed under a restrictive personal-use license.

See the `LICENSE.md` file for details.

This is not a standard open-source license. Usage is limited to personal, educational, defensive, and authorized environments only.

---

## Disclaimer

The author does not condone, encourage, support, or authorize any illegal, abusive, intrusive, deceptive, or non-consensual use of this software.

The software is provided “as is”, without warranty of any kind.

The author accepts no responsibility or liability for misuse, damage, loss, legal consequences, privacy violations, unauthorized activity, or any other consequence resulting from the use, misuse, modification, distribution, or execution of this project.

Users are solely responsible for complying with all applicable laws, regulations, privacy rules, cybersecurity rules, and consent requirements.
