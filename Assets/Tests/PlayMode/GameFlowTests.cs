using System.Collections;
using NUnit.Framework;
using SimpleSlots;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class GameFlowTests
{
    [UnityTest]
    public IEnumerator SpinChargesOnceStopsOnGridAndResetRestoresCredits()
    {
        SceneManager.LoadScene("SlotGame");
        yield return null;
        var game = Object.FindFirstObjectByType<SlotGame>();
        var credits = GameObject.Find("Credits").GetComponent<Text>();
        var spin = GameObject.Find("Spin Button").GetComponent<Button>();
        var reset = GameObject.Find("Reset Button").GetComponent<Button>();
        Assert.That(credits.text, Is.EqualTo("CREDITS  1000"));
        game.Spin();
        game.Spin();
        game.ResetGame();
        Assert.That(credits.text, Is.EqualTo("CREDITS  990"));
        Assert.That(spin.interactable, Is.False);
        Assert.That(reset.interactable, Is.False);
        float deadline = Time.realtimeSinceStartup + 10f;
        while (!reset.interactable && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.That(reset.interactable, Is.True, "Reels should finish within ten seconds.");
        foreach (Reel reel in Object.FindObjectsByType<Reel>(FindObjectsSortMode.None))
        {
            var strip = reel.transform.Find("Moving Symbols").GetComponent<RectTransform>();
            Assert.That(strip.anchoredPosition.sqrMagnitude, Is.LessThan(0.001f));
            Assert.That(reel.IsSpinning, Is.False);
        }
        reset.onClick.Invoke();
        Assert.That(credits.text, Is.EqualTo("CREDITS  1000"));
        Assert.That(spin.interactable, Is.True);
    }
}
