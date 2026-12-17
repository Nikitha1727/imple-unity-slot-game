using System;
using NUnit.Framework;
using SimpleSlots;

public class SlotRulesTests
{
    private readonly int[] multipliers = { 20, 5, 10, 15 };

    [Test]
    public void EveryPossibleOutcomePaysOnlyForThreeMatches()
    {
        int wins = 0;
        int totalPayout = 0;
        for (int a = 0; a < 4; a++)
        for (int b = 0; b < 4; b++)
        for (int c = 0; c < 4; c++)
        {
            int actual = SlotRules.CalculatePayout(new[] { a, b, c }, 10, multipliers);
            int expected = a == b && b == c ? 10 * multipliers[a] : 0;
            Assert.That(actual, Is.EqualTo(expected), $"Outcome {a},{b},{c}");
            if (actual > 0) wins++;
            totalPayout += actual;
        }
        Assert.That(wins, Is.EqualTo(4));
        Assert.That(totalPayout, Is.EqualTo(500));
    }

    [TestCase(-1)]
    [TestCase(4)]
    public void InvalidSymbolIsRejected(int symbol)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SlotRules.CalculatePayout(new[] { symbol, 0, 0 }, 10, multipliers));
    }

    [Test]
    public void InvalidBetAndReelCountAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SlotRules.CalculatePayout(new[] { 0, 0, 0 }, 0, multipliers));
        Assert.Throws<ArgumentException>(() =>
            SlotRules.CalculatePayout(new[] { 0, 0 }, 10, multipliers));
    }

    [Test]
    public void WalletChargesOnceAndAddsTheGrossPayout()
    {
        var wallet = new CreditWallet(1000);
        Assert.That(wallet.TrySpend(10), Is.True);
        wallet.AddPayout(200);
        Assert.That(wallet.Balance, Is.EqualTo(1190));
    }

    [Test]
    public void WalletRejectsOverspendAndCanReset()
    {
        var wallet = new CreditWallet(10);
        Assert.That(wallet.TrySpend(10), Is.True);
        Assert.That(wallet.TrySpend(10), Is.False);
        Assert.That(wallet.Balance, Is.Zero);
        wallet.Reset();
        Assert.That(wallet.Balance, Is.EqualTo(10));
    }

    [Test]
    public void WalletRejectsNegativeAmounts()
    {
        var wallet = new CreditWallet(100);
        Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TrySpend(-10));
        Assert.Throws<ArgumentOutOfRangeException>(() => wallet.AddPayout(-10));
        Assert.That(wallet.Balance, Is.EqualTo(100));
    }

    [Test]
    public void MissingResultsAndMultipliersAreRejected()
    {
        Assert.Throws<ArgumentException>(() => SlotRules.CalculatePayout(null, 10, multipliers));
        Assert.Throws<ArgumentException>(() => SlotRules.CalculatePayout(new int[0], 10, multipliers));
        Assert.Throws<ArgumentException>(() => SlotRules.CalculatePayout(new int[4], 10, multipliers));
        Assert.Throws<ArgumentException>(() => SlotRules.CalculatePayout(new[] { 0, 0, 0 }, 10, null));
        Assert.Throws<ArgumentException>(() => SlotRules.CalculatePayout(new[] { 0, 0, 0 }, 10, new int[0]));
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void InvalidSymbolInAnyReelIsRejected(int reel)
    {
        int[] results = { 0, 0, 0 };
        results[reel] = 4;
        Assert.Throws<ArgumentOutOfRangeException>(() => SlotRules.CalculatePayout(results, 10, multipliers));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void InvalidMultiplierIsRejected(int multiplier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SlotRules.CalculatePayout(new[] { 0, 0, 0 }, 10, new[] { multiplier }));
    }

    [Test]
    public void PayoutOverflowIsRejectedInsteadOfWrapping()
    {
        Assert.Throws<OverflowException>(() =>
            SlotRules.CalculatePayout(new[] { 0, 0, 0 }, int.MaxValue, new[] { 20 }));
    }

    [Test]
    public void WalletSupportsBalancesAboveTheIntegerLimit()
    {
        var wallet = new CreditWallet(int.MaxValue);
        Assert.That(wallet.TrySpend(10), Is.True);
        wallet.AddPayout(200);
        Assert.That(wallet.Balance, Is.EqualTo((long)int.MaxValue + 190));
        wallet.Reset();
        Assert.That(wallet.Balance, Is.EqualTo(int.MaxValue));
    }

    [Test]
    public void WalletHandlesZeroCreditsAndRejectsInvalidAmounts()
    {
        var wallet = new CreditWallet(0);
        Assert.That(wallet.TrySpend(1), Is.False);
        wallet.AddPayout(0);
        wallet.Reset();
        Assert.That(wallet.Balance, Is.Zero);
        Assert.Throws<ArgumentOutOfRangeException>(() => new CreditWallet(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TrySpend(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => wallet.AddPayout(-1));
    }
}
