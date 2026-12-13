using UnityEngine;

public class TutorialBeamController : MonoBehaviour
{
    [Header("Beam Settings")]
    public GameObject tutorialBeam;
    public Transform bakeryTarget;

    public float height = 4f;
    void Start()
    {
        tutorialBeam.SetActive(true);
        UpdateBeamPosition();
    }

    void UpdateBeamPosition()
    {
        tutorialBeam.transform.position = bakeryTarget.position + Vector3.up * height;
    }

    public void HideBeam()
    {
        tutorialBeam.SetActive(false);
    }
}