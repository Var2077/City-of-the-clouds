using UnityEngine;

public class TutorialAreaTrigger : MonoBehaviour
{
    public TutorialManager tutorialManager;
    public int stepToComplete;
    public TutorialBeamController tutorialBeamController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            tutorialManager.CompleteStep(stepToComplete);
            if (tutorialBeamController != null)
            {
                tutorialBeamController.HideBeam();
            }
            gameObject.SetActive(false);
        }
    }
}