using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public Camera playerCamera;
    public float interactionDistance = 3f;

    [Header("UI")]
    public TMP_Text interactionPrompt;

    private IInteractable currentInteractable;

    void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }
        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        CheckForInteractable();

        if (currentInteractable != null)
        {
            if (interactionPrompt != null)
            {
                interactionPrompt.text = currentInteractable.GetInteractionPrompt();

                interactionPrompt.gameObject.SetActive(true);
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                currentInteractable.Interact();
            }
        }
        else
        {
            if (interactionPrompt != null)
            {
                interactionPrompt.gameObject.SetActive(false);
            }
        }
    }

    void CheckForInteractable()
    {
        currentInteractable = null;
        if(playerCamera == null)
        return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance))
        {
            currentInteractable = hit.collider.GetComponentInParent<IInteractable>();
        }
    }
}