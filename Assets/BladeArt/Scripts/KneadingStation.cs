using UnityEngine;

public class KneadingStation : MonoBehaviour, IInteractable
{
    [Header("Minigame")]
    public GameObject kneadingPanel;

    [Header("Player")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;
    public string GetInteractionPrompt()
    {
        return "Press E to begin kneading dough";
    }
    public void Interact()
    {
        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlayInteraction();
        }
        OpenMinigame();
    }

    public void OpenMinigame()
    {
        if(kneadingPanel == null)
        return;

        kneadingPanel.SetActive(true);

        if (playerMovement != null)
        playerMovement.enabled = false;

        if (playerInteraction != null)
        playerInteraction.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void CloseMinigame()
    {
        kneadingPanel.SetActive(false);
        if (playerMovement != null)
        playerMovement.enabled = true;

        if (playerInteraction != null)
        playerInteraction.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

