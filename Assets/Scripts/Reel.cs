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

        public void Initialize(SlotSymbol[] availableSymbols, int initialSymbol)
        {
            symbols = availableSymbols;
            currentSymbol = initialSymbol;
            strip.anchoredPosition = Vector2.zero;
            RefreshSymbols();
        }

        public IEnumerator Spin(int targetSymbol, float duration, int fullCycles)
        {
            IsSpinning = true;
            int startSymbol = currentSymbol;
            int remainingSteps = (targetSymbol - startSymbol + symbols.Length) % symbols.Length;
            int totalSteps = fullCycles * symbols.Length + remainingSteps;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed = Mathf.Min(elapsed + Time.deltaTime, duration);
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
