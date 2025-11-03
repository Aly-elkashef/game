using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public Text timerText;          // UI text reference in the Canvas
    private float elapsedTime = 0f; // running race time in seconds
    private bool isRunning = true;  // true while race is active

    void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;

            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);

            timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
        }
    }

    // Call this at race start if you ever want to restart the timer
    public void ResetTimer()
    {
        elapsedTime = 0f;
        isRunning = true;
    }

    // Call this at finish line
    public void StopTimer()
    {
        isRunning = false;
    }

    // Useful if you need raw time in seconds
    public float GetElapsedTime()
    {
        return elapsedTime;
    }

    // Call this when you hit a cone
    public void AddPenalty(float seconds)
    {
        elapsedTime += seconds;
        Debug.Log("⏱️ Penalty added: +" + seconds + " seconds");
    }

    // This is what FinishLine will use to show the final time nicely
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
