using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public TMP_Text tutorialText;
    public TutorialBeamController beamController;
    public GameObject tutorialPanel;
    private int currentStep = 0;
    private bool tutorialFinished = false;

    private string[] tutorialSteps = 
    {
        "Follow the yellow beam towards the bakery",

        "This is your workspace. Begin baking by heading into the baker's room",

        "Knead your first batch of dough",

        "Perfect! now head over to the cutting board and cut the shape of your dough",

        "Almost done, bake some bread in the oven",

        "Good job, Now head over to the delivery board and check today's deliveries. remember to follow the yellow beam,thats the tutorial,Enjoy!"
    };

    void Start()
    {
        ShowCurrentStep();
        if (beamController != null)
        {
            beamController.ShowTarget(currentStep);
        }
    }
    public void CompleteStep(int completedStep)
    {
        if (tutorialFinished)
        return;

        if (completedStep != currentStep)
        return;

        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlayTutorialDing();
        }

        currentStep++;
        if (currentStep >= tutorialSteps.Length - 1)
        {
            currentStep = tutorialSteps.Length - 1;
            tutorialFinished = true;
        }
        ShowCurrentStep();
        if (beamController != null)
        {
            beamController.ShowTarget(currentStep);
        }
    }
    
    void ShowCurrentStep()
    {
        tutorialText.text = tutorialSteps[currentStep];
    }

    public void HideTutorial()
    {
        tutorialPanel.SetActive(false);
        if (beamController != null)
        {
            beamController.HideBeam();
        }
    }
}