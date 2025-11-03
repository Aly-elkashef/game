using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinishLine : MonoBehaviour
{
    private bool raceFinished = false;


    public GameTimer timer;
    public GameObject finishPanel;
    public TextMeshProUGUI finalTimeText;

    void OnTriggerEnter(Collider other)
    {
        if (raceFinished) return;
        if (other.CompareTag("Player"))
        {
            raceFinished = true;
            timer.StopTimer();
            ShowResults();
        }
    }

    void ShowResults()
    {
        if (finishPanel)
        {
            finishPanel.SetActive(true);
            if (finalTimeText)
            {
                finalTimeText.text = "Final Time: " + timer.GetFormattedTime();
            }
        }
    }

    public void RestartRace()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
