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
    private string promptText = "";
    private GUIStyle textStyle;
    private GUIStyle messageStyle;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (hintTimer > 0f)
            hintTimer -= Time.deltaTime;

        UpdatePrompt();

        if (Keyboard.current.eKey.wasPressedThisFrame)
            Interact();
    }

    // Megnézi, mire nézünk (ajtó, tárgy vagy semmi)
    void GetTarget(out Door door, out PickupItem item)
    {
        door = null;
        item = null;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, reach))
        {
            door = hit.collider.GetComponentInParent<Door>();
            item = hit.collider.GetComponentInParent<PickupItem>();
        }
    }

    // Kis felirat, ami megmondja, mit lehet csinálni
    void UpdatePrompt()
    {
        GetTarget(out Door door, out PickupItem item);

        if (heldItem != null)
            promptText = door != null ? "[E] Use item" : "[E] Drop";
        else if (item != null)
            promptText = "[E] Pick up";
        else if (door != null)
            promptText = "[E] Open";
        else
            promptText = "";
    }

    void Interact()
    {
        GetTarget(out Door door, out PickupItem item);

        if (heldItem != null)
        {
            // Kézben van valami: ajtóra nézve megpróbáljuk kinyitni, különben leejtjük
            if (door != null)
            {
                if (!door.TryOpen(heldItem))
                    ShowHint("This item does not fit.");
                return;
            }

            heldItem.Drop();
            heldItem = null;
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

    void ShowHint(string text)
    {
        hintText = text;
        hintTimer = 2f;
    }

    void OnGUI()
    {
        if (textStyle == null)
        {
            textStyle = new GUIStyle(GUI.skin.label);
            textStyle.fontSize = 24;
            textStyle.alignment = TextAnchor.MiddleCenter;
            textStyle.normal.textColor = Color.white;
        }

        DrawHeldMessage();

        string text = hintTimer > 0f ? hintText : promptText;
        if (string.IsNullOrEmpty(text))
            return;

        Rect rect = new Rect(0, Screen.height / 2f + 40f, Screen.width, 40f);
        GUI.Label(rect, text, textStyle);
    }

    // A kézben tartott tárgy üzenete (pl. levél szövege)
    void DrawHeldMessage()
    {
        if (heldItem == null || string.IsNullOrEmpty(heldItem.heldMessage))
            return;

        if (messageStyle == null)
        {
            messageStyle = new GUIStyle(GUI.skin.box);
            messageStyle.fontSize = 28;
            messageStyle.wordWrap = true;
            messageStyle.alignment = TextAnchor.MiddleCenter;
            messageStyle.normal.textColor = Color.white;
            messageStyle.padding = new RectOffset(20, 20, 20, 20);
        }

        float width = Mathf.Min(Screen.width * 0.6f, 700f);
        Rect rect = new Rect((Screen.width - width) / 2f, Screen.height * 0.12f, width, 140f);
        GUI.Box(rect, heldItem.heldMessage, messageStyle);
    }
}