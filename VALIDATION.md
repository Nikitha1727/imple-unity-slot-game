# Validation status

## Verified

- Both supplied ZIPs are byte-for-byte identical. Artwork was copied unchanged.
- Unity 6.0 LTS 6000.0.62f1 (Apple Silicon) and Web Build Support were downloaded from Unity and installed in `/Applications/Unity/Hub/Editor/6000.0.62f1`. Both installer checksums matched Unity's published MD5 checksums.
- The runtime C# scripts and editor scene/build setup compile successfully against the installed Unity libraries using Unity's Roslyn compiler through Mono. The compiler reports only expected warnings for Inspector-assigned serialized fields.
- An executable C# check ran the actual `SlotRules` and `CreditWallet` source through Unity's Mono runtime: all 64 outcomes, exactly four winning outcomes, aggregate gross payout 500 across the 64 outcomes at bet 10, correct win balance, rejection of overspending, credit reset and rejection of negative spending passed.
- Source and setup instructions are published in the public GitHub repository.

## Blocked / not verified

- Unity Editor import cannot complete through this session: its IL postprocessor runner never creates its expected local Unix socket. The log repeatedly reports `Connectivity with IL Post Processor runner cannot be established yet` and `Can't find file /tmp/ilpp.sock-...`.
- Attempts to inspect the native Unity Hub also failed because the computer-control connection timed out. macOS Launch Services additionally returned `kLSNoExecutableErr` when asked to open the app bundle, even though the Unity executable exists and runs directly.
- Scene and prefab generation, Unity Test Runner execution, visual gameplay checks and WebGL generation have **not** completed. The direct compilation and rules check do not substitute for these checks.
- `Build/WebGL` currently contains a status note only, not a playable browser build. This repository is **not yet ready for assignment submission**.

## Continue on this machine

1. Close any running Unity Editor windows. Open the SlotGame project from Unity Hub using the installed 6000.0.62f1 Editor. If Hub retains an old installation path, use Locate to select `/Applications/Unity/Hub/Editor/6000.0.62f1/Unity.app`.
2. Alternatively, double-click `Tools/OpenSlotGame.command` to launch the installed executable directly.
3. Once Unity imports successfully, choose **Slot Game → Open Game Scene**. It creates `Assets/Scenes/SlotGame.unity` and `Assets/Prefabs/Reel.prefab` if needed. Press Play.
4. Run the EditMode and PlayMode tests in Unity Test Runner.
5. Choose **Slot Game → Build WebGL**. Serve it with `python3 Tools/serve_webgl.py` and check it in a browser.
6. Commit the generated scene, prefab, `.meta` files and WebGL files, and push them to GitHub before submitting.
