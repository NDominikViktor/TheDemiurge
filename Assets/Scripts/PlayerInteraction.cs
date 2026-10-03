using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public Transform cameraTransform;
    public Transform holdPoint;
    public float reach = 3f;

    private PickupItem heldItem;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (heldItem == null)
                TryPickup();
            else
                Drop();
        }
    }

    void TryPickup()
    {
        // Sugár a kamera közepébõl elõre
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, reach))
        {
            PickupItem item = hit.collider.GetComponentInParent<PickupItem>();
            if (item != null)
            {
                heldItem = item;
                heldItem.Pickup(holdPoint);
            }
        }
    }

    void Drop()
    {
        heldItem.Drop();
        heldItem = null;
    }
}