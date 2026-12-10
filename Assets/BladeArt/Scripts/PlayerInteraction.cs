using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;
    private IInteractable currentInteractable;

    void Start()
    {
        if (playerCamera == null)
        playerCamera = GetComponentInChildren<Camera>();
    }
    void Update()
    {
        CheckForInteractable();
        
        if (currentInteractable != null)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            {
                currentInteractable.Interact();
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