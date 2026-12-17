using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using SimpleSlots;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;

public class CornerCaseTests
{
    private SlotGame game;
    private Random.State randomState;
    private float timeScale;
    private Text Credits => GameObject.Find("Credits").GetComponent<Text>();
    private Text Result => GameObject.Find("Result").GetComponent<Text>();
    private Button SpinButton => GameObject.Find("Spin Button").GetComponent<Button>();
    private Button ResetButton => GameObject.Find("Reset Button").GetComponent<Button>();

    [SetUp]
    public void SaveGlobalState() { randomState = Random.state; timeScale = Time.timeScale; }

    [TearDown]
    public void RestoreGlobalState() { Random.state = randomState; Time.timeScale = timeScale; }

    private static T Get<T>(object instance, string name)
    { return (T)instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance); }

    private static void Set(object instance, string name, object value)
    { instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(instance, value); }

    private IEnumerator LoadGame(Action<SlotGame> configure = null)
    {
        // sceneLoaded runs before Start, so tests can exercise genuine startup settings.
        UnityAction<Scene, LoadSceneMode> loaded = (scene, mode) =>
        {
            game = Object.FindFirstObjectByType<SlotGame>();
            Set(game, "spinDuration", 0.06f);
            Set(game, "stopDelay", 0.01f);
            Set(game, "fullCycles", 1);
            configure?.Invoke(game);
        };
        SceneManager.sceneLoaded += loaded;
        try { SceneManager.LoadScene("SlotGame"); yield return null; yield return null; }
        finally { SceneManager.sceneLoaded -= loaded; }
        Assert.That(game, Is.Not.Null);
    }

    private IEnumerator WaitForSpin()
    {
        float deadline = Time.realtimeSinceStartup + 5f;
        while (!ResetButton.interactable && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.That(ResetButton.interactable, Is.True, "Spin must finish without leaving controls locked.");
    }

    private static void ChooseOutcome(int symbol)
    {
        // Deterministic test seeds only. Production RNG is never forced or reseeded.
        for (int seed = 0; seed < 100000; seed++)
        {
            Random.InitState(seed);
            int a = Random.Range(0, 4), b = Random.Range(0, 4), c = Random.Range(0, 4);
            if (symbol >= 0 ? a == symbol && b == symbol && c == symbol : a != b || b != c)
            { Random.InitState(seed); return; }
        }
        Assert.Fail("Could not find a deterministic test seed.");
    }

    private IEnumerator VerifyWin(int symbol)
    {
        yield return LoadGame();
        SlotSymbol[] symbols = Get<SlotSymbol[]>(game, "symbols");
        ChooseOutcome(symbol);
        game.Spin();
        yield return WaitForSpin();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  " + (990 + 10 * symbols[symbol].payoutMultiplier)));
        Assert.That(Result.text, Does.Contain("Payout: " + 10 * symbols[symbol].payoutMultiplier));
        foreach (Reel reel in Get<Reel[]>(game, "reels"))
            Assert.That(Get<Image[]>(reel, "symbolImages")[1].sprite, Is.EqualTo(symbols[symbol].sprite));
    }

    [UnityTest] public IEnumerator SevensPayCorrectly() { yield return VerifyWin(0); }
    [UnityTest] public IEnumerator CherriesPayCorrectly() { yield return VerifyWin(1); }
    [UnityTest] public IEnumerator BellsPayCorrectly() { yield return VerifyWin(2); }
    [UnityTest] public IEnumerator BarsPayCorrectly() { yield return VerifyWin(3); }

    [UnityTest]
    public IEnumerator LastBetAndClickSpamCannotOverspend()
    {
        yield return LoadGame(g => Set(g, "startingCredits", 10));
        ChooseOutcome(-1);
        for (int i = 0; i < 50; i++) { game.Spin(); game.ResetGame(); }
        Assert.That(Credits.text, Is.EqualTo("CREDITS  0"));
        yield return WaitForSpin();
        Assert.That(SpinButton.interactable, Is.False);
        Assert.That(Result.text, Does.Contain("Reset to play again"));
        game.Spin();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  0"));
        ResetButton.onClick.Invoke();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  10"));
        Assert.That(SpinButton.interactable, Is.True);
    }

    [UnityTest]
    public IEnumerator CreditsBelowTheBetDisableSpin()
    {
        yield return LoadGame(g => Set(g, "startingCredits", 15));
        ChooseOutcome(-1); game.Spin(); yield return WaitForSpin();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  5"));
        Assert.That(SpinButton.interactable, Is.False);
        game.ResetGame();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  15"));
    }

    private IEnumerator VerifyCancellation(bool disableObject)
    {
        yield return LoadGame();
        game.Spin();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  990"));
        if (disableObject) game.gameObject.SetActive(false); else game.enabled = false;
        game.Spin(); game.ResetGame();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  1000"));
        Assert.That(SpinButton.interactable, Is.False);
        foreach (Reel reel in Get<Reel[]>(game, "reels")) Assert.That(reel.IsSpinning, Is.False);
        yield return new WaitForSecondsRealtime(0.15f);
        if (disableObject) game.gameObject.SetActive(true); else game.enabled = true;
        Assert.That(SpinButton.interactable, Is.True);
        ChooseOutcome(-1); game.Spin(); yield return WaitForSpin();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  990"));
    }

    [UnityTest] public IEnumerator DisabledComponentReturnsUnfinishedBet() { yield return VerifyCancellation(false); }
    [UnityTest] public IEnumerator DisabledObjectCanResumePlaying() { yield return VerifyCancellation(true); }

    [UnityTest]
    public IEnumerator SpinFinishesWhenTimeScaleIsZero()
    {
        yield return LoadGame();
        Time.timeScale = 0f;
        ChooseOutcome(-1); game.Spin(); yield return WaitForSpin();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  990"));
    }

    [UnityTest]
    public IEnumerator EveryReelTransitionLandsOnTheChosenSprite()
    {
        yield return LoadGame();
        SlotSymbol[] symbols = Get<SlotSymbol[]>(game, "symbols");
        foreach (Reel reel in Get<Reel[]>(game, "reels"))
        for (int start = 0; start < 4; start++)
        for (int target = 0; target < 4; target++)
        {
            reel.Initialize(symbols, start);
            yield return reel.Spin(target, 0.01f, 1);
            Assert.That(reel.IsSpinning, Is.False);
            Assert.That(Get<RectTransform>(reel, "strip").anchoredPosition.sqrMagnitude, Is.LessThan(0.001f));
            Assert.That(Get<Image[]>(reel, "symbolImages")[1].sprite, Is.EqualTo(symbols[target].sprite));
        }
    }

    [UnityTest]
    public IEnumerator ReloadingDuringSpinStartsACleanSession()
    {
        yield return LoadGame(); game.Spin();
        yield return LoadGame();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  1000"));
        Assert.That(SpinButton.interactable, Is.True);
    }

    [UnityTest]
    public IEnumerator RepeatedResetsDoNotAddDuplicateCharges()
    {
        yield return LoadGame();
        for (int i = 0; i < 20; i++) game.ResetGame();
        ChooseOutcome(-1); SpinButton.onClick.Invoke(); yield return WaitForSpin();
        Assert.That(Credits.text, Is.EqualTo("CREDITS  990"));
    }

    [UnityTest]
    public IEnumerator InvalidInspectorSettingsFailWithoutNullReferenceErrors()
    {
        for (int scenario = 0; scenario < 26; scenario++)
        {
            LogAssert.Expect(LogType.Error, "SlotGame setup is invalid. Check reel, symbol, UI, credit and timing settings.");
            yield return LoadGame(g =>
            {
                Reel[] reels = Get<Reel[]>(g, "reels");
                SlotSymbol[] symbols = Get<SlotSymbol[]>(g, "symbols");
                switch (scenario)
                {
                    case 0: Set(g, "spinButton", null); break;
                    case 1: reels[0] = null; break;
                    case 2: symbols[0] = null; break;
                    case 3: symbols[0].sprite = null; break;
                    case 4: symbols[0].payoutMultiplier = 0; break;
                    case 5: Set(g, "startingCredits", 5); break;
                    case 6: Set(g, "betAmount", int.MaxValue); Set(g, "startingCredits", int.MaxValue); break;
                    case 7: Set(g, "spinDuration", float.NaN); break;
                    case 8: Set(g, "stopDelay", -1f); break;
                    case 9: Set(g, "stopDelay", float.PositiveInfinity); break;
                    case 10: Set(g, "fullCycles", 0); break;
                    case 11: reels[1] = reels[0]; break;
                    case 12: Set(reels[0], "strip", null); break;
                    case 13: Set(reels[0], "symbolSpacing", 0f); break;
                    case 14: Set(g, "creditsText", null); break;
                    case 15: Set(g, "betAmount", 0); break;
                    case 16: Set(g, "spinDuration", 0f); break;
                    case 17: symbols[0].displayName = " "; break;
                    case 18: Set(reels[0], "symbolImages", null); break;
                    case 19: Set(g, "fullCycles", int.MaxValue); break;
                    case 20: Set(g, "resetButton", Get<Button>(g, "spinButton")); break;
                    case 21: Set(g, "stopDelay", float.NaN); break;
                    case 22: symbols[0].payoutMultiplier = -1; break;
                    case 23: Set(g, "resultText", null); break;
                    case 24: Set(g, "symbols", new SlotSymbol[0]); break;
                    case 25: Set(g, "reels", new Reel[0]); break;
                }
            });
            Assert.That(game.enabled, Is.False, "Invalid setting scenario " + scenario);
            game.Spin(); game.ResetGame();
        }
    }

    [UnityTest]
    public IEnumerator InvalidReelArgumentsDoNotStartOrOverlapSpins()
    {
        yield return LoadGame();
        Reel reel = Get<Reel[]>(game, "reels")[0];
        SlotSymbol[] symbols = Get<SlotSymbol[]>(game, "symbols");
        Assert.Throws<ArgumentException>(() => reel.Initialize(null, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => reel.Initialize(symbols, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => reel.Initialize(symbols, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => reel.Spin(-1, 0.1f, 1).MoveNext());
        Assert.Throws<ArgumentOutOfRangeException>(() => reel.Spin(4, 0.1f, 1).MoveNext());
        Assert.Throws<ArgumentOutOfRangeException>(() => reel.Spin(0, 0f, 1).MoveNext());
        Assert.Throws<ArgumentOutOfRangeException>(() => reel.Spin(0, float.NaN, 1).MoveNext());
        Assert.Throws<ArgumentOutOfRangeException>(() => reel.Spin(0, float.PositiveInfinity, 1).MoveNext());
        Assert.Throws<ArgumentOutOfRangeException>(() => reel.Spin(0, 0.1f, 0).MoveNext());
        Assert.Throws<ArgumentOutOfRangeException>(() => reel.Spin(0, 0.1f, 21).MoveNext());
        Assert.That(reel.IsSpinning, Is.False);
        IEnumerator first = reel.Spin(1, 0.02f, 1);
        Assert.That(first.MoveNext(), Is.True);
        Assert.Throws<InvalidOperationException>(() => reel.Spin(2, 0.02f, 1).MoveNext());
        yield return first;
        Assert.That(reel.IsSpinning, Is.False);
    }
}
