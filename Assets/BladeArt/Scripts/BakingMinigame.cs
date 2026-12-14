using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BakingMinigame : MonoBehaviour
{
    [Header("Baking Settings")]
    public float bakingDuration = 10f;

    private float bakingTimer = 0f;
    private bool isBaking = false;
    private bool bakingComplete = false;

    [Header("UI References")]
    public GameObject bakingPanel;
    public Slider bakingProgress;
    public TMP_Text instructionsText;
    public TMP_Text progressText;
    public TMP_Text collectText;

    [Header("Player Refrences")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    [Header("Tutorial")]
    public TutorialManager tutorialManager;

    [Header("Delivery System")]
    public DeliveryBoard deliveryBoard;

    void Start()
    {
        bakingPanel.SetActive(false);
        collectText.gameObject.SetActive(false);
    }
    void Update()
    {
        if (!isBaking && !bakingComplete)
        return;

        if (!bakingComplete)
        {
            bakingTimer += Time.deltaTime;

            float progress = Mathf.Clamp01(
                bakingTimer / bakingDuration
            );

            bakingProgress.value = progress;
            progressText.text = Mathf.RoundToInt(progress * 100) + "%";

            if (progress >= 1f)
            {
                FinishBaking();
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                CollectBread();
            }
        }
    }
    public void OpenMinigame()
    {
        bakingPanel.SetActive(true);
        bakingTimer = 0f;
        isBaking = true;

        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.StartOvenSound();
        }

        bakingComplete = false;
        bakingProgress.value = 0f;
        progressText.text = "0%";
        instructionsText.text = "Your bread is baking...";
        collectText.gameObject.SetActive(false);

        if (playerMovement != null)
        playerMovement.enabled = false;

        if (playerInteraction != null)
        playerInteraction.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void FinishBaking()
    {
        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.StopOvenSound();
        }
        isBaking = false;
        bakingComplete = true;
        instructionsText.text = "Your bread is ready!";

        collectText.gameObject.SetActive(true);
    }
    void CollectBread()
    {
        bakingPanel.SetActive(false);
        isBaking = false;
        bakingComplete = false;

        if (playerMovement != null)
        playerMovement.enabled = true;

        if (playerInteraction != null)
        playerInteraction.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (deliveryBoard != null)
        {
            deliveryBoard.CompleteBaking();
        }

        if (tutorialManager != null)
        {
            tutorialManager.CompleteStep(4);
        }
    }

    public void ResetBaking()
    {
        bakingTimer = 0f;
        isBaking = false;
        bakingComplete = false;

        bakingProgress.value = 0f;
        progressText.text = "0%";
        instructionsText.text = "Your bread is baking...";
        collectText.gameObject.SetActive(false);

        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.StopOvenSound();
        }
    }
}