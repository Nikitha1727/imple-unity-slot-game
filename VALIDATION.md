# Validation

Verified with Unity **6000.0.62f1**, Apple Silicon. Build and automated tests completed on 16 December 2026; final browser checks completed on 17 December 2026.

| Check | Result |
| --- | --- |
| Unity project import and script compilation | Passed |
| Saved scene and prefab generation | Passed |
| Unity EditMode tests | 7 passed, 0 failed |
| Unity PlayMode test | 1 passed, 0 failed |
| WebGL build | Succeeded |
| Browser loading, spinning, credits and reset | Passed |
| Smaller desktop browser layout | Complete game visible |

The EditMode suite checks every one of the 64 possible outcomes and the payout rules, invalid inputs, bet deduction, gross payouts, insufficient credits and reset. The PlayMode test loads the real saved scene and checks duplicate-spin protection, disabled controls during a spin, exact reel alignment and reset.

Unity's test reports are saved in `Verification/EditMode.xml` and `Verification/PlayMode.xml`; absolute checkout paths have been normalized.

The final WebGL build is uncompressed and served over HTTP. A browser spin produced three Bells and correctly added 100 credits (980 → 1,080); Reset then restored 1,000 credits. Browser checks cover loading the supplied artwork, spinning, changing credit balances, and resetting to 1,000 credits. The page scales to keep the full game inside a smaller desktop window.

## Compiler issue resolved

The previous command-line import failed because the restricted process launch prevented Unity's IL postprocessor from opening its local Unix socket. Running the official installed Editor with normal local process permissions resolved it. The compiler helper then responded successfully, and import, tests and builds completed. No compiler binaries, engine assemblies or system security settings were modified.

## Reproduce

Open the project in Unity 6000.0.62f1 with Web Build Support installed. Run both tabs in **Window → General → Test Runner**. Choose **Slot Game → Build WebGL** to rebuild. From the repository root, run:

```sh
python3 Tools/serve_webgl.py
```

Open http://localhost:8000 in a desktop browser. Mobile browsers were not part of this validation.

## Public deployment

The game is deployed on GitHub Pages at [https://nikitha1727.github.io/imple-unity-slot-game/](https://nikitha1727.github.io/imple-unity-slot-game/). The `gh-pages` branch contains the browser files; `main` contains the full Unity project and the same build in `Build/WebGL`.

The public HTTPS game was checked in a browser: the supplied artwork and payout table load, Spin deducts 10 credits, the reels stop aligned, the result appears, and Reset restores 1,000 credits.
