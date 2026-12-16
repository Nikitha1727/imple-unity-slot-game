# Simple Unity Slot Game

A small three-reel slot machine made with the supplied assignment artwork and Unity UI.

**Current delivery status:** Source compilation and direct rules/credit checks pass. Local Unity import is blocked by its compiler-helper startup, so scene generation, Unity Test Runner checks and the playable WebGL build are still pending. See [VALIDATION.md](VALIDATION.md). This is not ready for assignment submission yet.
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

In Unity choose **Slot Game → Build WebGL**. The output goes into `Build/WebGL`.
The menu uses uncompressed WebGL files so a simple HTTP server can serve them.
Unity documentation: [WebGL compression settings](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/WebGLCompressionFormat.html).

To run an existing build from the repository root:

```sh
python3 Tools/serve_webgl.py
```

Open **http://localhost:8000** in a desktop browser. Use an HTTP server; double-clicking `index.html` does not run WebGL correctly.
If Python reports that port 8000 is already used, stop that server or change the port in the small serving script.

To build from a terminal, replace the editor path below with your local Unity executable:

```sh
/path/to/Unity -batchmode -quit -projectPath "$PWD" -executeMethod SlotProjectSetup.BuildWebGL -logFile webgl-build.log
```

## Approach and code

The game uses a few small classes with separate responsibilities:

- `SlotSymbol`: the symbol sprite, display name and payout multiplier.
- `SlotRules`: checks the three results and calculates a payout without UI dependencies.
- `CreditWallet`: tracks credits, spending and resetting.
- `Reel`: moves three images inside a masked window and eases into the chosen symbol.
- `SlotGame`: selects independent results with Unity's integer `Random.Range`, coordinates reels, pays the wallet and updates the UI.
- `SlotProjectSetup` (editor only): creates the initial scene and reusable Reel prefab and provides a WebGL build menu.

Results are selected before animation. The strip moves each frame using `Time.deltaTime` and cubic ease-out. Reels finish at staggered times and land on exact symbol positions.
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
  Scenes/          Saved game scene (created on first import if missing)
  Prefabs/         Reusable Reel prefab (created with the scene)
  Animations/      Reserved; reel animation uses a coroutine
  UI/              Reserved; UI objects are saved in the scene
  Sounds/          Reserved; no audio used
  Tests/          Rules, credit and game-flow tests
Build/WebGL/       Generated Unity browser build
Packages/          Unity package dependencies
ProjectSettings/   Unity project settings
Tools/             Local WebGL server
```

## Tests and manual checks

Open **Window → General → Test Runner**, then run both the **EditMode** and **PlayMode** tabs.
EditMode tests cover all 64 symbol combinations, payout totals, invalid input, spending, insufficient credits and reset. The PlayMode test checks duplicate-spin protection, control locking, reel alignment and reset in the actual scene.
See `VALIDATION.md` for what has actually been verified in this delivery.

Manual play checks: spin several times; confirm reels align and stop left to right; confirm repeated clicks cannot charge additional bets; check a three-symbol win against the table; spend down the balance and reset; repeat in the browser build.

## GitHub submission

The local repository contains separate commits for the project assets, core gameplay, and scene/build/documentation work.
The public repository is [Nikitha1727/imple-unity-slot-game](https://github.com/Nikitha1727/imple-unity-slot-game). The original local checkout already has its remote configured. For another checkout, use:

```sh
git remote add origin https://github.com/Nikitha1727/imple-unity-slot-game.git
git push -u origin main
```

Commit the saved Unity scene, prefab, `.meta` files and generated `Build/WebGL` files before submitting the repository link. Unity caches (`Library`, `Temp`, `Logs`) are ignored.
Artwork comes from the supplied assignment ZIP; no third-party asset ownership is claimed.
