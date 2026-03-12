using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class EventSystem : MonoBehaviour
{
    public Button pauseButton;
    public Button speedUpButton;
    public Button keklikCountButton;
    public Button startGameButton;
    public Button restartGameButton;
    public Spawner spawnerObject;
    public Reporter reporter;
    public GameObject panel;
    private bool isPaused = false;
    private float previousTimeScale = 1f;
    public TMP_Text keklikCountButtonText;
    public TMP_Text speedUpText;
    public TMP_Text cycleNoText;
    public TMP_Text keklikCountText;
    public TMP_Text averageSpeedText;
    public TMP_Text averageVisionRangeText;
    public TMP_Text maleFemaleCountText;
    public TMP_Text averageMaxAgeText;
    private List<float> speedOptions = new List<float> { 1f, 3f, 5f, 10f, 20f, 30f, 50f, 100f };
    private List<int> keklikOptions = new List<int> { 10, 50, 100, 200, 500, 1000 };
    private int keklikCountIndex = 0;
    // Start is called before the first frame update
    void Start()
    {
        panel.SetActive(true);
        Time.timeScale = 0;
        isPaused = true;
        AssingButtons();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTexts();
    }
    private void AssingButtons()
    {
        pauseButton.onClick.AddListener(PauseButtonClicked);
        speedUpButton.onClick.AddListener(SpeedUpButtonClicked);
        keklikCountButton.onClick.AddListener(keklikCountButtonClicked);
        startGameButton.onClick.AddListener(startGameButtonClicked);
        restartGameButton.onClick.AddListener(restartGameButtonClicked);
    }
    private void UpdateTexts()
    {
        if (Reporter.cycleInfo == null) return;
        keklikCountText.text = "Keklik Count: " + Reporter.cycleInfo.KeklikCount;
        cycleNoText.text = "Cycle No: " + Reporter.cycleInfo.CycleNo;
        averageSpeedText.text = "Average Speed: " + Reporter.cycleInfo.AverageSpeed;
        averageVisionRangeText.text = "Average Range: " + Reporter.cycleInfo.AverageVisionRange;
        maleFemaleCountText.text = "Male/Female: " + Reporter.cycleInfo.MaleCount + "/" + Reporter.cycleInfo.FemaleCount;
        averageMaxAgeText.text = "Average Max Age: " + Reporter.cycleInfo.AverageMaxAge;
    }
    private void restartGameButtonClicked()
    {
        SceneManager.LoadScene(0);
    }
    private void startGameButtonClicked()
    {
        reporter.ResetAllReportData();
        spawnerObject.NumberOfKekliks = keklikOptions[keklikCountIndex];
        panel.SetActive(false);
        Time.timeScale = 1f;
        speedUpText.text = $"{Time.timeScale}x -> {speedOptions[(speedOptions.IndexOf(Time.timeScale) + 1) % speedOptions.Count]}x";
        spawnerObject.spawnKekliks();
        reporter.startReporter();
        isPaused = false;
    }
    private void keklikCountButtonClicked()
    {
        if (keklikCountIndex < keklikOptions.Count -1)
        {
            keklikCountIndex++;
        }
        else
        {
            keklikCountIndex = 0;
        }
        keklikCountButtonText.text = keklikOptions[keklikCountIndex].ToString() + " Kekliks";
    }
    private void SpeedUpButtonClicked()
    {
        int currentIndex = speedOptions.IndexOf(Time.timeScale);
        if (currentIndex < 0)
        {
            if (isPaused)
            {
                Debug.Log("Cannot change speed while paused.");
                return;
            }
            else
            {
                Debug.LogError("Current time scale not found in speed options.");
                return;
            }
        }

        int nextIndex = (currentIndex + 1) % speedOptions.Count;
        float nextSpeed = (float)speedOptions[nextIndex];
        Time.timeScale = nextSpeed;
        speedUpText.text = $"{nextSpeed}x -> {speedOptions[(nextIndex + 1) % speedOptions.Count]}x";
    }
    private void PauseButtonClicked()
    {
        if (isPaused)
        {
            Debug.Log("Resuming game");
            Time.timeScale = previousTimeScale;
            isPaused = false;
        }
        else
        {
            Debug.Log("Pausing game");
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            isPaused = true;
        }

        Debug.Log("Time Scale: " + Time.timeScale);
    }
}
