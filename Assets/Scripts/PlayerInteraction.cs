using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public Transform cameraTransform;
    public Transform holdPoint;
    public float reach = 3f;

    private PickupItem heldItem;
    private string hintText = "";
    private float hintTimer;
    private GUIStyle hintStyle;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (hintTimer > 0f)
            hintTimer -= Time.deltaTime;

        if (Keyboard.current.eKey.wasPressedThisFrame)
            Interact();
    }

    void Interact()
    {
        // Sugár a kamera közepébõl elõre
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        bool didHit = Physics.Raycast(ray, out RaycastHit hit, reach);

        Door door = didHit ? hit.collider.GetComponentInParent<Door>() : null;
        PickupItem item = didHit ? hit.collider.GetComponentInParent<PickupItem>() : null;

        if (heldItem != null)
        {
            // Kézben van valami: ajtóra nézve megpróbáljuk kinyitni, különben leejtjük
            if (door != null)
            {
                if (!door.TryOpen(heldItem))
                    ShowHint("This item does not fit.");
                return;
            }

            Drop();
            return;
        }

        // Üres a kéz
        if (item != null)
        {
            heldItem = item;
            heldItem.Pickup(holdPoint);
        }
        else if (door != null)
        {
            if (!door.TryOpen(null))
                ShowHint("The door is locked.");
        }
    }

    void Drop()
    {
        heldItem.Drop();
        heldItem = null;
    }

    void ShowHint(string text)
    {
        hintText = text;
        hintTimer = 2f;
    }

    void OnGUI()
    {
        if (hintTimer <= 0f)
            return;

        if (hintStyle == null)
        {
            hintStyle = new GUIStyle(GUI.skin.label);
            hintStyle.fontSize = 24;
            hintStyle.alignment = TextAnchor.MiddleCenter;
            hintStyle.normal.textColor = Color.white;
        }

        Rect rect = new Rect(0, Screen.height / 2f + 40f, Screen.width, 40f);
        GUI.Label(rect, hintText, hintStyle);
    }
}