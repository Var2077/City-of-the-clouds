using UnityEngine;

public class DoughCuttingStation : MonoBehaviour, IInteractable
{
    [Header("Minigame")]
    public GameObject cuttingPanel;

    [Header("Player")]
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;

    public string GetInteractionPrompt()
    {
        return "Press E to start cutting dough";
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
        if (cuttingPanel == null)
        return;

        cuttingPanel.SetActive(true);

        if (playerMovement != null)
        playerMovement.enabled = false;

        if (playerInteraction != null)
        playerInteraction.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void CloseMinigame()
    {
        cuttingPanel.SetActive(false);

        if (playerMovement != null)
        playerMovement.enabled = true;

        if (playerInteraction != null)
        playerInteraction.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}