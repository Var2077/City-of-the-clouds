using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DoughKneading : MonoBehaviour
{
    [Header("Minigame Settings")]
    public int clicksRequired = 20;
    public int currentClicks = 0;

    [Header("UI References")]
    public Button kneadButton;
    public Slider progressBar;
    public TMP_Text progressText;
    public TMP_Text instructionsText;

    [Header("Tutorial")]
    public TutorialManager tutorialManager;

    [Header("Delivery System")]
    public DeliveryBoard deliveryBoard;

    private bool minigameFinished = false;

    void Start()
    {
        currentClicks = 0;
        minigameFinished = false;

        progressBar.minValue = 0;
        progressBar.maxValue = 100;
        progressBar.value = 0;

        progressText.text = "Kneading: 0%";

        instructionsText.text = "Click the dough repeatedly to knead it!";

        kneadButton.onClick.AddListener(KneadDough);
    }

    void KneadDough()
    {
        if (minigameFinished)
        return;

        currentClicks++;
        if (currentClicks == 1 && GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlayKneading();
        }

        float progress = (float)currentClicks / clicksRequired * 100f;

        progressBar.value = progress;

        progressText.text = "Kneading: " + Mathf.RoundToInt(progress) + "%";

        if (currentClicks >= clicksRequired)
        {
            FinishKneading();
        }
    }

    void FinishKneading()
    {
        minigameFinished = true;
        progressBar.value = 100;
        progressText.text = "Kneading: 100%";
        instructionsText.text = "Excellent! Your dough is ready!";
        kneadButton.interactable = false;
        if (deliveryBoard != null)
        {
            deliveryBoard.CompleteKneading();
        }

        if (tutorialManager != null)
        {
            tutorialManager.CompleteStep(2);
        }
    }
    public void ResetKneading()
    {
        currentClicks = 0;
        minigameFinished = false;
        progressBar.value = 0;
        progressText.text = "Kneading: 0%";
        instructionsText.text = "Click the dough repeatedly to knead it!";

        kneadButton.interactable = true;
    }
}