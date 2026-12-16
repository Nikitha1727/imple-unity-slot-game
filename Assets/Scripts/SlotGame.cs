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
        [SerializeField, Min(1)] private int fullCycles = 4;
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

        private void Start()
        {
            if (reels == null || reels.Length != 3 || symbols == null || symbols.Length != 4
                || startingCredits < betAmount || betAmount <= 0)
            {
                Debug.LogError("SlotGame needs three reels, four symbols, and valid credit settings.", this);
                spinButton.interactable = false;
                resetButton.interactable = false;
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
            ResetGame();
        }

        private void OnDestroy()
        {
            spinButton.onClick.RemoveListener(Spin);
            resetButton.onClick.RemoveListener(ResetGame);
        }

        public void Spin()
        {
            if (isSpinning || wallet == null || !wallet.TrySpend(betAmount)) return;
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
            if (isSpinning || wallet == null) return;
            wallet.Reset();
            for (int i = 0; i < reels.Length; i++) reels[i].Initialize(symbols, i);
            resultText.text = "Match all three symbols to win.";
            UpdateControls();
        }

        private void UpdateControls()
        {
            creditsText.text = "CREDITS  " + wallet.Balance;
            spinButton.interactable = !isSpinning && wallet.Balance >= betAmount;
            resetButton.interactable = !isSpinning;
        }
    }
}
