using System.Collections;
using UnityEngine;

// Add to an empty GameObject called "GameManager".
public class NightWatch : MonoBehaviour
{
    public static NightWatch Instance;

    public Anomaly[] anomalies;          // drag your changeable objects here
    public CanvasGroup blackScreen;      // full-screen black UI panel
    public int roundsToWin = 10;
    public int maxMistakes = 3;
    [Range(0f, 1f)] public float changeChance = 0.7f;

    Anomaly current;                     // null means nothing changed this round
    int round, mistakes;
    bool waitingForAnswer;

    void Awake() { Instance = this; }

    void Start()
    {
        blackScreen.alpha = 0f;
        blackScreen.blocksRaycasts = false;
        StartCoroutine(NextRound(5f));   // time to memorise the room
    }

    IEnumerator NextRound(float delay)
    {
        yield return new WaitForSeconds(delay);

        yield return Fade(1f);
        if (current != null) current.Restore();
        current = null;
        if (Random.value < changeChance)
        {
            current = anomalies[Random.Range(0, anomalies.Length)];
            current.Apply();
        }
        yield return new WaitForSeconds(0.3f);
        yield return Fade(0f);

        waitingForAnswer = true;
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
        Debug.Log($"{(correct ? "Correct" : "Wrong")} | round {round} | mistakes {mistakes}");

        if (mistakes >= maxMistakes) Debug.Log("It got you.");
        else if (round >= roundsToWin) Debug.Log("You survived the night!");
        else StartCoroutine(NextRound(1.5f));
    }
}