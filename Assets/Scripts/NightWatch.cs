using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Add to an empty GameObject called "GameManager".
public class NightWatch : MonoBehaviour
{
    public static NightWatch Instance;

    [Header("Gameplay")]
    public Anomaly[] anomalies;          // drag your changeable objects here
    public CanvasGroup blackScreen;      // full-screen black UI panel
    public int roundsToWin = 10;
    public int maxMistakes = 3;

    [Header("Difficulty (Day 3)")]
    [Range(0f, 1f)] public float startChangeChance = 0.5f;  // chance of a change in the first round
    [Range(0f, 1f)] public float endChangeChance = 0.85f;   // chance of a change in the last round
    public int maxQuietRounds = 2;                          // max rounds in a row where nothing changes

    [Header("UI")]
    public TMP_Text roundText;           // "Hour 3/10"
    public TMP_Text trustText;           // "Trust: 2/3"
    public TMP_Text feedbackText;        // "Correct." / "Wrong."
    public GameObject gameOverPanel;
    public GameObject winPanel;

    Anomaly current;                     // null means nothing changed this round
    Anomaly previous;                    // what changed in the round before
    int round, mistakes, quietStreak;
    bool waitingForAnswer;

    void Awake() { Instance = this; }

    void Start()
    {
        if (anomalies == null || anomalies.Length == 0)
        {
            Debug.LogError("NightWatch: the Anomalies list is empty. Assign objects on the GameManager.");
            return;
        }

        blackScreen.alpha = 0f;
        blackScreen.blocksRaycasts = false;
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);

        UpdateHud();
        SetFeedback("Memorise the room...");
        StartCoroutine(NextRound(5f));   // time to memorise the room
    }

    IEnumerator NextRound(float delay)
    {
        yield return new WaitForSeconds(delay);

        SetFeedback("");
        yield return Fade(1f);

        if (current != null) current.Restore();
        previous = current;
        current = null;

        if (ShouldChange())
        {
            current = PickAnomaly();
            current.Apply();
            quietStreak = 0;
        }
        else
        {
            quietStreak++;
        }

        yield return new WaitForSeconds(0.3f);
        yield return Fade(0f);

        waitingForAnswer = true;
    }

    // The chance of a change rises from startChangeChance to endChangeChance over the night.
    bool ShouldChange()
    {
        if (quietStreak >= maxQuietRounds) return true;   // never too many quiet rounds in a row
        float t = (float)round / Mathf.Max(1, roundsToWin - 1);
        float chance = Mathf.Lerp(startChangeChance, endChangeChance, t);
        return Random.value < chance;
    }

    // Picks a random anomaly, never the same one twice in a row.
    Anomaly PickAnomaly()
    {
        if (anomalies.Length == 1) return anomalies[0];

        Anomaly pick;
        do { pick = anomalies[Random.Range(0, anomalies.Length)]; }
        while (pick == previous);
        return pick;
    }

    IEnumerator Fade(float target)
    {
        while (!Mathf.Approximately(blackScreen.alpha, target))
        {
            blackScreen.alpha = Mathf.MoveTowards(blackScreen.alpha, target, Time.deltaTime * 5f);
            yield return null;
        }
    }

    // Called when an object is clicked.
    public void Report(Anomaly clicked)
    {
        if (waitingForAnswer) Judge(clicked == current);
    }

    // Hook this to a "Nothing changed" button.
    public void ReportNothing()
    {
        if (waitingForAnswer) Judge(current == null);
    }

    void Judge(bool correct)
    {
        waitingForAnswer = false;
        if (!correct) mistakes++;
        round++;

        UpdateHud();
        SetFeedback(correct ? "Correct." : "Wrong.");

        if (mistakes >= maxMistakes) EndGame(false);
        else if (round >= roundsToWin) EndGame(true);
        else StartCoroutine(NextRound(1.5f));
    }

    void EndGame(bool won)
    {
        if (won)
        {
            if (winPanel) winPanel.SetActive(true);
        }
        else
        {
            if (gameOverPanel) gameOverPanel.SetActive(true);
        }
    }

    void UpdateHud()
    {
        int hour = Mathf.Min(round + 1, roundsToWin);
        if (roundText) roundText.text = $"Hour {hour}/{roundsToWin}";
        if (trustText) trustText.text = $"Trust: {maxMistakes - mistakes}/{maxMistakes}";
    }

    void SetFeedback(string message)
    {
        if (feedbackText) feedbackText.text = message;
    }

    // Hook this to the Restart buttons.
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}