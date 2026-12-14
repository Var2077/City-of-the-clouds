using UnityEngine;

public class BakingStation : MonoBehaviour, IInteractable
{
    public BakingMinigame bakingMinigame;
    public string GetInteractionPrompt()
    {
        return "Press E to start baking";
    }
    public void Interact()
    {
        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlayInteraction();
        }
        if (bakingMinigame != null)
        {
            bakingMinigame.OpenMinigame();
        }
    }
}