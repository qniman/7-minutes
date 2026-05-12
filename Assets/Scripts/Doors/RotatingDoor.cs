using UnityEngine;

public class RotatingDoor : InteractableObject
{
    [SerializeField] private float rotationAngle = 90f;
    [SerializeField] private float rotationSpeed = 3f;

    public bool isOpen = false;

    private float targetRotation;
    private float closedRotation;

    void Start()
    {
        closedRotation = transform.eulerAngles.y;
        targetRotation = closedRotation;
    }

    void Update()
    {
        float current = transform.eulerAngles.y;
        float next = Mathf.LerpAngle(current, targetRotation, Time.deltaTime * rotationSpeed);
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, next, transform.eulerAngles.z);
    }

    public override void Interact(GameObject player)
    {
        base.Interact(player);
        isOpen = !isOpen;
        targetRotation = isOpen ? closedRotation + rotationAngle : closedRotation;
    }
}
