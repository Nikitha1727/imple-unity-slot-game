using System;

namespace SimpleSlots
{
    // Pure game rules, independent of animation and UI.
    public static class SlotRules
    {
        public static int CalculatePayout(int[] results, int bet, int[] multipliers)
        {
            if (results == null || results.Length != 3)
                throw new ArgumentException("Exactly three reel results are required.");
            if (bet <= 0) throw new ArgumentOutOfRangeException(nameof(bet));
            if (multipliers == null || multipliers.Length == 0)
                throw new ArgumentException("Payout multipliers are required.");
            foreach (int result in results)
                if (result < 0 || result >= multipliers.Length)
                    throw new ArgumentOutOfRangeException(nameof(results));
            foreach (int multiplier in multipliers)
                if (multiplier <= 0) throw new ArgumentOutOfRangeException(nameof(multipliers));

            if (results[0] != results[1] || results[1] != results[2]) return 0;
            return checked(bet * multipliers[results[0]]);
        }
    }
}
