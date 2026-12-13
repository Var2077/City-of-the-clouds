using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DoughCutting : MonoBehaviour
{
    [Header("Cutting Settings")]
    public int piecesRequired = 5;
    private int piecesCut = 0;

    [Header("Shaping Settings")]
    public int piecesToShape = 5;
    private int piecesShaped = 0;

    [Header("UI References")]
    public Button doughButton;
    public Button shapeButton;

    public TMP_Text instructionsText;
    public TMP_Text progressText;
    public TMP_Text shapeProgressText;

    [Header("Tutorial")]
    public TutorialManager tutorialManager;

    private bool cuttingFinished = false;
    private bool shapingFinished = false;

    void Start()
    {
        piecesCut = 0;
        piecesShaped = 0;

        cuttingFinished = false;
        shapingFinished = false;

        doughButton.gameObject.SetActive(true);
        shapeButton.gameObject.SetActive(false);

        instructionsText.text = "Click the dough 5 times to cut it into pieces!";

        progressText.text = "Pieces cut: 0/5";
        shapeProgressText.text = "Pieces shaped: 0/5";

        doughButton.onClick.AddListener(CutDough);
        shapeButton.onClick.AddListener(ShapeDough);
    }

    void CutDough()
    {
        if (cuttingFinished)
        return;

        piecesCut++;

        progressText.text = "Pieces cut: " + piecesCut + "/" + piecesRequired;
        if (piecesCut >= piecesRequired)
        {
            FinishedCutting();
        }
    }

    void FinishedCutting()
    {
        cuttingFinished = true;
        instructionsText.text = "Great! Now shape your dough pieces!";

        doughButton.gameObject.SetActive(false);
        shapeButton.gameObject.SetActive(true);
    }

    void ShapeDough()
    {
        if (!cuttingFinished || shapingFinished)
        return;

        piecesShaped++;
        shapeProgressText.text = "Pieces shaped: " + piecesShaped + "/" + piecesToShape;

        if (piecesShaped >= piecesToShape)
        {
            FinishShaping();
        }
    }

    void FinishShaping()
    {
        shapingFinished = true;
        instructionsText.text = "Perfect, Dough preparation complete!";
        shapeButton.interactable = false;
        Debug.Log("DOUGH CUTTING AND SHAPING COMPLETE!");

        if (tutorialManager != null)
        {
            tutorialManager.CompleteStep(3);
        }
    }
}