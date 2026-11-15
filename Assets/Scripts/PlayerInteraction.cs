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
    private TouchSwap lastTouch;
    private WorkerNpc lastWorker;
    private ChoppableTree lastTree;
    private WorkerNpc selectedWorker;
    private WorkerNpc heldWorker;
    private Vector3 lastHitPoint;
    private bool lastHitSomething;
    private GUIStyle textStyle;
    private GUIStyle messageStyle;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // Szünetben nincs interakció
        if (Time.timeScale == 0f)
            return;

        if (hintTimer > 0f)
            hintTimer -= Time.deltaTime;

        UpdatePrompt();

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (heldWorker != null)
                ShowHint("Place the worker first.", 2f);
            else
                Interact();
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
            GrabOrPlaceWorker();
    }

    // Megnézi, mire nézünk (ajtó, tárgy, NPC vagy semmi)
    void GetTarget(out Door door, out PickupItem item, out NpcReceiver npc)
    {
        door = null;
        item = null;
        npc = null;
        lastTouch = null;
        lastWorker = null;
        lastTree = null;
        lastHitSomething = false;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, reach))
        {
            door = hit.collider.GetComponentInParent<Door>();
            item = hit.collider.GetComponentInParent<PickupItem>();
            npc = hit.collider.GetComponentInParent<NpcReceiver>();
            lastTouch = hit.collider.GetComponentInParent<TouchSwap>();
            lastWorker = hit.collider.GetComponentInParent<WorkerNpc>();
            lastTree = hit.collider.GetComponentInParent<ChoppableTree>();
            lastHitPoint = hit.point;
            lastHitSomething = true;
        }
    }

    // Kis felirat, ami megmondja, mit lehet csinálni
    void UpdatePrompt()
    {
        GetTarget(out Door door, out PickupItem item, out NpcReceiver npc);

        // Amire nézünk, az szép lesz, amíg hozzáérünk
        if (lastTouch != null)
            lastTouch.Touch();

        // A kézben tartott dolgozó szép, amint leteszed, visszaesik PS2-re
        if (heldWorker != null)
        {
            TouchSwap heldTouch = heldWorker.GetComponent<TouchSwap>();
            if (heldTouch != null)
                heldTouch.Touch();
        }

        if (heldWorker != null)
            promptText = "[F] Place worker";
        else if (heldItem != null)
        {
            if (npc != null)
                promptText = "[E] Give item";
            else if (door != null)
                promptText = "[E] Use item";
            else
                promptText = "[E] Drop";
        }
        else if (item != null)
            promptText = "[E] Pick up";
        else if (npc != null)
            promptText = "[E] Talk";
        else if (door != null)
            promptText = "[E] Open";
        else if (lastTree != null && selectedWorker != null)
            promptText = lastTree.resourceType == ResourceType.Food ? "[E] Gather food" : "[E] Chop this tree";
        else if (lastWorker != null)
            promptText = "[E] Select worker    [F] Grab";
        else if (selectedWorker != null && lastHitSomething)
            promptText = "[E] Send worker here";
        else
            promptText = "";
    }

    void Interact()
    {
        GetTarget(out Door door, out PickupItem item, out NpcReceiver npc);

        // Beszélgetés közben az NPC tovább marad szép
        if (lastTouch != null)
            lastTouch.Touch(npc != null ? 4f : 1f);

        if (heldItem != null)
        {
            // NPC-nek adjuk a tárgyat
            if (npc != null)
            {
                if (npc.TryGive(heldItem, out string response))
                {
                    if (SwapEffect.Instance != null)
                        SwapEffect.Instance.Flash(0.6f);

                    if (GlitchEffect.Instance != null)
                        GlitchEffect.Instance.Trigger(0.6f);

                    Destroy(heldItem.gameObject);
                    heldItem = null;
                }
                if (GameAudio.Instance != null)
                    GameAudio.Instance.PlayNpcTalk();

                ShowHint(response, 4f);
                return;
            }

            // Ajtóra nézve megpróbáljuk kinyitni
            if (door != null)
            {
                if (!door.TryOpen(heldItem))
                    ShowHint("This item does not fit.", 2f);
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
        else if (npc != null)
        {
            if (GameAudio.Instance != null)
                GameAudio.Instance.PlayNpcTalk();

            ShowHint(npc.Talk(), 5f);
        }
        else if (door != null)
        {
            if (!door.TryOpen(null))
                ShowHint("The door is locked.", 2f);
        }
        else if (lastTree != null && selectedWorker != null)
        {
            selectedWorker.ChopTree(lastTree);
            ShowHint("Chopping.", 1.5f);
        }
        else if (lastWorker != null)
        {
            SelectWorker(lastWorker);
            ShowHint("Worker selected.", 1.5f);
        }
        else if (selectedWorker != null && lastHitSomething)
        {
            selectedWorker.MoveTo(lastHitPoint);
        }
    }

    // F: a dolgozó felvétele, illetve letevése
    void GrabOrPlaceWorker()
    {
        GetTarget(out Door door, out PickupItem item, out NpcReceiver npc);

        if (heldWorker != null)
        {
            if (lastHitSomething && heldWorker.Release(lastHitPoint))
            {
                if (GameAudio.Instance != null)
                    GameAudio.Instance.PlayDrop();
                heldWorker = null;
            }
            else
            {
                ShowHint("Cannot place there.", 1.5f);
            }
            return;
        }

        if (heldItem == null && lastWorker != null)
        {
            heldWorker = lastWorker;
            SelectWorker(lastWorker);
            heldWorker.Grab(holdPoint);

            if (GameAudio.Instance != null)
                GameAudio.Instance.PlayPickup();
            if (GlitchEffect.Instance != null)
                GlitchEffect.Instance.Trigger(0.25f);
        }
    }

    // Csak egy dolgozó lehet kijelölve, annak látszik a jele
    void SelectWorker(WorkerNpc worker)
    {
        if (selectedWorker != null && selectedWorker != worker)
            selectedWorker.SetSelected(false);

        selectedWorker = worker;
        selectedWorker.SetSelected(true);
    }

    void ShowHint(string text, float duration)
    {
        hintText = text;
        hintTimer = duration;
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