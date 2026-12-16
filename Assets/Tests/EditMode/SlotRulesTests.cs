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
}
