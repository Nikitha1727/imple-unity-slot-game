# Simple Unity Slot Game

**[Play the game online](https://simple-slot-machine-play.leisurelykoi32.chatgpt.site/)**

A small three-reel slot machine made with the supplied assignment artwork and Unity UI.

**Included:** complete Unity project, saved game scene, reusable reel prefab, and a playable WebGL build in `Build/WebGL`. Unity tests pass: **16 EditMode + 15 PlayMode**. See [VALIDATION.md](VALIDATION.md).

Match all three **centre symbols** to win. Credits are simulated and reset when the game restarts.

## Open and play

1. Install **Unity 6.0 LTS (6000.0.62f1)** with **Web Build Support** in Unity Hub. Both are already installed on the original Mac in `/Applications/Unity/Hub/Editor/6000.0.62f1`.
2. Clone this repository, then in Hub choose **Add → Add project from disk** and select the repository folder (the folder containing `Assets`, `Packages` and `ProjectSettings`).
3. Let Unity import the assets and packages. On the first import the editor setup script creates the game scene and Reel prefab if the scene is missing.
4. Choose **Slot Game → Open Game Scene**, then press **Play**.
5. Click **SPIN**. **RESET CREDITS** starts a fresh session with 1,000 credits.

## Rules and payouts

Every spin costs **10 credits**. All four symbols have the same chance on every reel.
Reels are independent: there are 64 equally likely outcomes, including four winning outcomes.
There are no forced wins, near-miss rules, wilds or bonus features.

| Three matching symbols | Multiplier | Gross payout |
| --- | --- | --- |
| Cherries | 5× | 50 credits |
| Bells | 10× | 100 credits |
| Bars | 15× | 150 credits |
| Sevens | 20× | 200 credits |

The bet is deducted first. The payout is the total award added afterwards.
Example: 1,000 credits → spin costs 10 → three Sevens pay 200 → balance is 1,190.
With these equal probabilities and payouts the theoretical return is 78.125%; short sessions will vary.
Only the centre row counts. The partial symbols above and below are animation, not additional paylines.

## WebGL build

The public game uses a neutral Sites address without the GitHub username. The same tested Unity-generated build is included in `Build/WebGL`.

In Unity choose **Slot Game → Build WebGL**. The output goes into `Build/WebGL`.
The menu uses uncompressed WebGL files so a simple HTTP server can serve them. It also applies the CSS in `Assets/UI/WebGLPage.css` so the desktop game fits smaller browser windows.
Unity documentation: [WebGL compression settings](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/WebGLCompressionFormat.html).

To run an existing build from the repository root:

```sh
python3 Tools/serve_webgl.py
```

Open **http://localhost:8000** in a desktop browser. Use an HTTP server; double-clicking `index.html` does not run WebGL correctly.
If Python reports that port 8000 is already used, stop that server or change the port in the small serving script.

To build from a terminal, replace the editor path below with your local Unity executable:

```sh
/path/to/Unity -batchmode -quit -projectPath "$PWD" -buildTarget WebGL -executeMethod SlotProjectSetup.BuildWebGL -logFile webgl-build.log
```

## Approach and code

The game uses a few small classes with separate responsibilities:

- `SlotSymbol`: the symbol sprite, display name and payout multiplier.
- `SlotRules`: checks the three results and calculates a payout without UI dependencies.
- `CreditWallet`: tracks credits, spending and resetting.
- `Reel`: moves three images inside a masked window and eases into the chosen symbol.
- `SlotGame`: selects independent results with Unity's integer `Random.Range`, coordinates reels, pays the wallet and updates the UI.
- `SlotProjectSetup` (editor only): creates the initial scene and reusable Reel prefab and provides a WebGL build menu.

Results are selected before animation. The strip moves each frame using `Time.unscaledDeltaTime` and cubic ease-out. Reels finish at staggered times and land on exact symbol positions.
Spin and Reset are disabled during a spin. Spin is also disabled when credits are below the bet; Reset remains available afterwards.
Unity's standard pseudo-random generator is suitable for this simulation; this is not a real-money gambling implementation.

Select **Slot Game Controller** in the scene to inspect credits, bet, timing, symbols and payouts.
To change symbol dimensions or spacing, edit the Reel prefab and reel instances together. The defaults use 76-pixel images and 94-pixel spacing.
The UI scales from 1280 × 720 and uses supplied PNGs with consistent symbol sizes.
Use **Slot Game → Recreate Default Scene** only to restore the initial layout; it replaces scene customizations after offering to save.
Reel motion is coded directly, so no Animator clips are required. No sound was added.

## Folders

```text
Assets/
  Art/Provided/     Original supplied artwork
  Scripts/         Runtime C# classes
  Editor/          Scene setup and WebGL build menu
  Scenes/          Saved playable SlotGame scene
  Prefabs/         Reusable Reel prefab
  Animations/      Reserved; reel animation uses a coroutine
  UI/              WebGL page sizing CSS; game UI is saved in the scene
  Sounds/          Reserved; no audio used
  Tests/          Rules, credit and game-flow tests
Build/WebGL/       Generated Unity browser build
Packages/          Unity package dependencies
ProjectSettings/   Unity project settings
Tools/             Local WebGL server and Mac editor launcher
Verification/      Unity test reports (machine paths normalized)
```

## Tests and manual checks

Open **Window → General → Test Runner**, then run both the **EditMode** and **PlayMode** tabs.
EditMode tests cover all 64 symbol combinations, payout totals, invalid input, spending, insufficient credits and reset. The PlayMode test checks duplicate-spin protection, control locking, reel alignment and reset in the actual scene.
See `VALIDATION.md` for what has actually been verified in this delivery.

Manual play checks: spin several times; confirm reels align and stop left to right; confirm repeated clicks cannot charge additional bets; check a three-symbol win against the table; spend down the balance and reset; repeat in the browser build.

## GitHub submission

The repository contains separate commits for the project assets, core gameplay, scene setup, validation, and the final browser build.
The public repository is [Nikitha1727/imple-unity-slot-game](https://github.com/Nikitha1727/imple-unity-slot-game). The original local checkout already has its remote configured. For another checkout, use:

```sh
git remote add origin https://github.com/Nikitha1727/imple-unity-slot-game.git
git push -u origin main
```

The saved Unity scene, prefab, `.meta` files and generated `Build/WebGL` files are included. Submit this repository link. Unity caches (`Library`, `Temp`, `Logs`) are ignored.
Artwork comes from the supplied assignment ZIP; no third-party asset ownership is claimed.

## Requirements covered

The supplied assignment brief is recorded in [ASSIGNMENT.md](ASSIGNMENT.md). The game stays small so a beginner can follow and explain each class.

- [x] Unity project using the provided slot-machine and symbol artwork.
- [x] Win only when all three centre symbols match.
- [x] Independent, equal-chance RNG draws for each reel.
- [x] Smooth vertical reel motion, eased slowdown and staggered stops.
- [x] Consistent symbol sizes and exact final alignment.
- [x] Visible winning combinations, payout amounts and simulated credits.
- [x] Separate classes for game rules, credits, animation and game control.
- [x] Clear variable names, Inspector settings and comments on RNG and easing.
- [x] Organized Scripts, Prefabs, Animations, UI and Sounds folders.
- [x] Full source, saved scene/prefab and generated WebGL files in this public repository.
- [x] README with overview, run instructions, approach and bonus-feature scope.
- [x] Meaningful Git commits and saved Unity test reports.
- [x] Public playable deployment, linked at the top of this README.

Bonus features are optional and were omitted. `Animations/` and `Sounds/` are reserved folders; the reels use a coroutine and this version has no audio.

## Assignment criteria

The weights below are the assignment's evaluation weights, not a claimed score.

| Criteria | Weight | Covered by |
| --- | --- | --- |
| Core Functionality Implementation | ★★★★☆ | Independent random results, three matching centre symbols, bets, credits and payouts; rules and play tests pass. |
| Code Cleanliness & Structure | ★★★★☆ | Small classes for rules, wallet, reels and controller; private serialized settings, clear names and organized Unity folders. |
| Reel Animation & Game Feel | ★★★☆☆ | Frame-based vertical motion, eased slowdown, staggered stops and exact symbol alignment. |
| Git Commit History & Repo Quality | ★★★☆☆ | Separate progress commits, full Unity source, saved scene/prefab, WebGL build, README and verification reports. |
| Bonus Features / Creative Additions | ★★☆☆☆ | Optional bonuses omitted to keep the project simple and beginner friendly. |
| UI/UX Clarity | ★★☆☆☆ | One Spin button, fixed bet, credits, payout table, result message and Reset; controls lock during a spin and the browser page scales to fit. |

## Edge-case checks

The expanded suite passes **31 tests**. It checks all 64 symbol outcomes, all four real winning payouts, 48 reel transitions, zero credits, credits below a bet, 50 rapid spin/reset attempts, repeated resets, reload during a spin, disabled/re-enabled components and GameObjects, zero time scale, large balances, invalid reel arguments and 26 invalid Inspector configurations.

Invalid configurations stop safely. An interrupted spin returns its bet once and allows play after re-enabling. Credit balances use `long` to avoid 32-bit overflow. Reel animation uses unscaled frame time, so a zero time scale cannot leave the controls locked. These fixes do not add extra gameplay features.
