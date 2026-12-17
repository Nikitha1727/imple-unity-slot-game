# Validation

Latest edge-case checks completed on 17 December 2026 with Unity **6000.0.62f1**, Apple Silicon.

| Check | Result |
| --- | --- |
| Unity project compilation | Passed |
| EditMode tests | **16 passed, 0 failed** |
| PlayMode tests | **15 passed, 0 failed** |
| WebGL rebuild | Succeeded |
| Neutral public hosting deployment | Succeeded |
| Hosted browser spin, click protection and reset | Passed |
| Browser layout at 1280×720 and 800×600 | Passed |

## Automated coverage

The 31 tests cover:

- All 64 possible three-reel outcomes; exactly four winning combinations and correct gross payout totals.
- All four winning symbols through the actual scene/controller, including the final displayed sprites and awarded credits.
- All 48 start-to-target transitions across the three reels, with exact final alignment.
- Exact last-bet spending, zero credits, a balance below the bet, and 50 rapid spin/reset attempts without overspending.
- Repeated resets without duplicate button listeners or charges.
- Disabling and re-enabling the controller or its GameObject during a spin: the unfinished bet is returned once and play can resume.
- Reloading the scene during a spin without leftover state.
- Completing a spin with `Time.timeScale = 0`.
- Credit balances above the 32-bit integer limit, invalid wallet inputs and resetting the balance.
- Invalid rule arguments and arithmetic overflow rather than negative/wrapped payouts.
- Invalid reel arguments and prevention of overlapping direct reel spins.
- 26 invalid Inspector configurations, including missing references, duplicate reels/buttons, missing symbols/sprites, bad counts, invalid payouts, insufficient starting credits, invalid timing, invalid cycle counts, and missing reel images/strip. These fail safely without null-reference errors.

Unity reports are saved in `Verification/EditMode.xml` and `Verification/PlayMode.xml`. Absolute checkout paths are normalized. The exact browser-build hashes are recorded in `Verification/WebGL-SHA256.txt`.

## Fixes from this pass

1. Validate required scene references and settings before enabling play. Destruction is safe even when UI references are missing.
2. Store credit balances as `long` to avoid 32-bit overflow while keeping bets and payouts simple.
3. Cancel interrupted spins, return the bet once, clear spinning state, and restore usable controls on re-enable.
4. Use unscaled animation time so a zero time scale does not leave the spin locked.
5. Reject invalid reel targets, timing and cycle values before starting animation.

## Public game

[Play the tested game](https://simple-slot-machine-play.leisurelykoi32.chatgpt.site). The URL contains no GitHub username. The full Unity source and identical WebGL build remain in the assignment repository.

The hosted browser check loaded the artwork, started a spin, sent repeated Spin/Reset clicks during animation, confirmed only one 10-credit deduction, observed an aligned result, and restored 1,000 credits with Reset. Resizing to 800×600 kept all controls visible and functional.

## Reproduce

Open this project in Unity 6000.0.62f1 with Web Build Support. Run both tabs in **Window → General → Test Runner**. Choose **Slot Game → Build WebGL**, then run `python3 Tools/serve_webgl.py` from the repository root.

This is targeted coverage for the assignment and the discovered edge cases, not a proof of every possible engine/device state. Browser checks used a desktop browser; native mobile-device behavior and screen-reader access were not verified.
