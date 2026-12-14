using UnityEngine;

public class TutorialBeamController : MonoBehaviour
{
    [Header("Beam Settings")]
    public GameObject tutorialBeam;
    public Transform[] targets;

    public float height = 4f;
    void Start()
    {
        ShowTarget(0);
    }

    public void ShowTarget(int targetIndex)
    {
        if (targetIndex <0 || targetIndex >= targets.Length)
        return;

        if (targets[targetIndex] == null)
        return;

        tutorialBeam.transform.position = targets[targetIndex].position + Vector3.up * height;

        tutorialBeam.SetActive(true);
    }
    public void HideBeam()
    {
        tutorialBeam.SetActive(false);
    }
}