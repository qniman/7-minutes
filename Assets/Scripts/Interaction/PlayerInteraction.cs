using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRange = 5f;
    [SerializeField] private KeyCode interactionKey = KeyCode.E;
    [SerializeField] private Camera playerCamera;

    [Header("UI")]
    [SerializeField] private Canvas interactionCanvas;
    [SerializeField] private TMPro.TextMeshProUGUI interactionPrompt;

    private IInteractable currentInteractable;
    private RaycastHit currentHit;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        if (interactionCanvas != null)
            interactionCanvas.enabled = false;
    }

    private void Update()
    {
        DetectInteractable();
        HandleInteraction();
    }

    private void DetectInteractable()
    {
        currentInteractable = null;

        if (playerCamera == null)
            return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out currentHit, interactionRange))
        {
            IInteractable interactable = currentHit.collider.GetComponent<IInteractable>();

            if (interactable != null)
            {
                currentInteractable = interactable;
                ShowInteractionPrompt(interactable.GetInteractionPrompt());
                return;
            }
        }

        HideInteractionPrompt();
    }

    private void HandleInteraction()
    {
        if (currentInteractable != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            currentInteractable.Interact(gameObject);
            HideInteractionPrompt();
        }
    }

    private void ShowInteractionPrompt(string prompt)
    {
        if (interactionCanvas != null)
        {
            interactionCanvas.enabled = true;
            if (interactionPrompt != null)
                interactionPrompt.text = prompt;
        }
    }

    private void HideInteractionPrompt()
    {
        if (interactionCanvas != null)
            interactionCanvas.enabled = false;
    }

    public float InteractionRange => interactionRange;
}
