using UnityEngine;
using UnityEngine.Events;

public class InteractableObject : MonoBehaviour, IInteractable
{
    [SerializeField] private string interactionPrompt = "Press E to interact";
    [SerializeField] private UnityEvent<GameObject> onInteract = new();
    [SerializeField] private bool destroyOnInteract = false;

    public string GetInteractionPrompt()
    {
        return interactionPrompt;
    }

    public virtual void Interact(GameObject player)
    {
        onInteract?.Invoke(player);

        if (destroyOnInteract)
            Destroy(gameObject);
    }
}
