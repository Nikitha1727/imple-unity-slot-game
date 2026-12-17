using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SimpleSlots
{
    public class SlotGame : MonoBehaviour
    {
        [Header("Game settings")]
        [SerializeField, Min(1)] private int startingCredits = 1000;
        [SerializeField, Min(1)] private int betAmount = 10;
        [SerializeField] private SlotSymbol[] symbols;
        [Header("Reel settings")]
        [SerializeField] private Reel[] reels;
        [SerializeField, Min(0.5f)] private float spinDuration = 1.8f;
        [SerializeField, Min(0f)] private float stopDelay = 0.35f;
        [SerializeField, Range(1, 18)] private int fullCycles = 4;
        [Header("UI references")]
        [SerializeField] private Text creditsText;
        [SerializeField] private Text betText;
        [SerializeField] private Text resultText;
        [SerializeField] private Text payoutText;
        [SerializeField] private Button spinButton;
        [SerializeField] private Button resetButton;

        private CreditWallet wallet;
        private int[] multipliers;
        private bool isSpinning;
        private bool initialized;

        private void Start()
        {
            if (!HasValidSettings())
            {
                Debug.LogError("SlotGame setup is invalid. Check reel, symbol, UI, credit and timing settings.", this);
                if (spinButton != null) spinButton.interactable = false;
                if (resetButton != null) resetButton.interactable = false;
                if (resultText != null) resultText.text = "Game is unavailable.";
                enabled = false;
                return;
            }
            wallet = new CreditWallet(startingCredits);
            multipliers = new int[symbols.Length];
            string table = "THREE MATCHING SYMBOLS\n";
            for (int i = 0; i < symbols.Length; i++)
            {
                multipliers[i] = symbols[i].payoutMultiplier;
                table += symbols[i].displayName + "  x" + multipliers[i] +
                    "  =  " + (betAmount * multipliers[i]) + " credits\n";
            }
            payoutText.text = table.TrimEnd();
            betText.text = "BET  " + betAmount;
            spinButton.onClick.AddListener(Spin);
            resetButton.onClick.AddListener(ResetGame);
            initialized = true;
            ResetGame();
        }

        private bool HasValidSettings()
        {
            if (reels == null || reels.Length != 3 || symbols == null || symbols.Length != 4
                || betAmount <= 0 || startingCredits < betAmount || fullCycles < 1 || fullCycles > 18
                || !IsPositiveFinite(spinDuration) || stopDelay < 0f
                || !IsPositiveFinite(spinDuration + 2f * stopDelay)
                || creditsText == null || betText == null || resultText == null || payoutText == null
                || spinButton == null || resetButton == null || spinButton == resetButton) return false;
            for (int i = 0; i < reels.Length; i++)
            {
                if (reels[i] == null || !reels[i].IsConfigured) return false;
                for (int j = 0; j < i; j++) if (reels[i] == reels[j]) return false;
            }
            foreach (SlotSymbol symbol in symbols)
                if (symbol == null || symbol.sprite == null || string.IsNullOrWhiteSpace(symbol.displayName)
                    || symbol.payoutMultiplier <= 0 || (long)betAmount * symbol.payoutMultiplier > int.MaxValue)
                    return false;
            return true;
        }

        private static bool IsPositiveFinite(float value)
        { return value > 0f && !float.IsNaN(value) && !float.IsInfinity(value); }

        private void OnEnable()
        {
            if (initialized) UpdateControls();
        }

        private void OnDisable()
        {
            if (!initialized) return;
            if (isSpinning)
            {
                // Disabling a GameObject stops its coroutines. Return an unfinished bet once.
                StopAllCoroutines();
                wallet.AddPayout(betAmount);
                isSpinning = false;
                for (int i = 0; i < reels.Length; i++)
                    if (reels[i] != null && reels[i].IsConfigured) reels[i].Initialize(symbols, i);
                if (resultText != null) resultText.text = "Spin cancelled. Bet returned.";
            }
            UpdateControls();
        }

        private void OnDestroy()
        {
            if (spinButton != null) spinButton.onClick.RemoveListener(Spin);
            if (resetButton != null) resetButton.onClick.RemoveListener(ResetGame);
        }

        public void Spin()
        {
            if (!initialized || !isActiveAndEnabled || isSpinning || !wallet.TrySpend(betAmount)) return;
            StartCoroutine(SpinReels());
        }

        private IEnumerator SpinReels()
        {
            isSpinning = true;
            UpdateControls();
            resultText.text = "Spinning...";
            int[] results = new int[reels.Length];
            // Independent, uniform integer draws. Animation never changes the outcome.
            // Unity's integer Random.Range excludes the upper bound. No forced wins or rerolls.
            for (int i = 0; i < reels.Length; i++)
            {
                results[i] = Random.Range(0, symbols.Length);
                StartCoroutine(reels[i].Spin(results[i], spinDuration + i * stopDelay, fullCycles + i));
            }
            bool anySpinning;
            do
            {
                yield return null;
                anySpinning = false;
                foreach (Reel reel in reels) anySpinning |= reel.IsSpinning;
            } while (anySpinning);

            int payout = SlotRules.CalculatePayout(results, betAmount, multipliers);
            wallet.AddPayout(payout);
            resultText.text = payout > 0 ? "Three " + symbols[results[0]].displayName + "! Payout: " + payout
                : "No match. Try again.";
            if (wallet.Balance < betAmount) resultText.text += " Reset to play again.";
            isSpinning = false;
            UpdateControls();
        }

        public void ResetGame()
        {
            if (!initialized || !isActiveAndEnabled || isSpinning) return;
            wallet.Reset();
            for (int i = 0; i < reels.Length; i++) reels[i].Initialize(symbols, i);
            resultText.text = "Match all three symbols to win.";
            UpdateControls();
        }

        private void UpdateControls()
        {
            if (creditsText != null) creditsText.text = "CREDITS  " + wallet.Balance;
            if (spinButton != null) spinButton.interactable = isActiveAndEnabled && !isSpinning && wallet.Balance >= betAmount;
            if (resetButton != null) resetButton.interactable = isActiveAndEnabled && !isSpinning;
        }
    }
}
