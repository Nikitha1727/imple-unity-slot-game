using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SimpleSlots
{
    public class Reel : MonoBehaviour
    {
        [SerializeField] private RectTransform strip;
        // Ordered top, middle, bottom inside a masked window.
        [SerializeField] private Image[] symbolImages;
        [SerializeField, Min(1f)] private float symbolSpacing = 94f;
        private SlotSymbol[] symbols;
        private int currentSymbol;
        public bool IsSpinning { get; private set; }
        public bool IsConfigured => strip != null && symbolImages != null && symbolImages.Length == 3
            && symbolImages[0] != null && symbolImages[1] != null && symbolImages[2] != null
            && symbolImages[0] != symbolImages[1] && symbolImages[0] != symbolImages[2]
            && symbolImages[1] != symbolImages[2] && symbolSpacing > 0f
            && !float.IsNaN(symbolSpacing) && !float.IsInfinity(symbolSpacing);

        public void Initialize(SlotSymbol[] availableSymbols, int initialSymbol)
        {
            if (!IsConfigured || availableSymbols == null || availableSymbols.Length == 0)
                throw new ArgumentException("A reel needs a strip, three images and symbols.");
            if (initialSymbol < 0 || initialSymbol >= availableSymbols.Length)
                throw new ArgumentOutOfRangeException(nameof(initialSymbol));
            foreach (SlotSymbol symbol in availableSymbols)
                if (symbol == null || symbol.sprite == null)
                    throw new ArgumentException("Every symbol needs a sprite.");
            IsSpinning = false;
            symbols = availableSymbols;
            currentSymbol = initialSymbol;
            strip.anchoredPosition = Vector2.zero;
            RefreshSymbols();
        }

        public IEnumerator Spin(int targetSymbol, float duration, int fullCycles)
        {
            if (symbols == null) throw new InvalidOperationException("Initialize the reel first.");
            if (IsSpinning) throw new InvalidOperationException("The reel is already spinning.");
            if (targetSymbol < 0 || targetSymbol >= symbols.Length)
                throw new ArgumentOutOfRangeException(nameof(targetSymbol));
            if (duration <= 0f || float.IsNaN(duration) || float.IsInfinity(duration))
                throw new ArgumentOutOfRangeException(nameof(duration));
            if (fullCycles < 1 || fullCycles > 20)
                throw new ArgumentOutOfRangeException(nameof(fullCycles));
            IsSpinning = true;
            int startSymbol = currentSymbol;
            int remainingSteps = (targetSymbol - startSymbol + symbols.Length) % symbols.Length;
            int totalSteps = fullCycles * symbols.Length + remainingSteps;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed = Mathf.Min(elapsed + Time.unscaledDeltaTime, duration);
                float t = elapsed / duration;
                // Cubic ease-out gives a smooth slowdown and an exact final position.
                float progress = 1f - Mathf.Pow(1f - t, 3f);
                float travel = progress * totalSteps;
                int completedSteps = Mathf.FloorToInt(travel);
                currentSymbol = (startSymbol + completedSteps) % symbols.Length;
                RefreshSymbols();
                strip.anchoredPosition = Vector2.down * ((travel - completedSteps) * symbolSpacing);
                yield return null;
            }
            currentSymbol = targetSymbol;
            strip.anchoredPosition = Vector2.zero;
            RefreshSymbols();
            IsSpinning = false;
        }

        private void RefreshSymbols()
        {
            // The next symbol enters from above as the strip moves down.
            symbolImages[0].sprite = symbols[(currentSymbol + 1) % symbols.Length].sprite;
            symbolImages[1].sprite = symbols[currentSymbol].sprite;
            symbolImages[2].sprite = symbols[(currentSymbol - 1 + symbols.Length) % symbols.Length].sprite;
        }
    }
}
