using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("Lock")]
    public string requiredItemId = "Key";

    [Header("Opening")]
    public Vector3 openOffset = new Vector3(0f, 3.2f, 0f);
    public float openDuration = 1.2f;

    private bool isOpen;

    // Visszaadja, hogy az ajtó nyitva van-e (vagy most kinyílt)
    public bool TryOpen(PickupItem heldItem)
    {
        if (isOpen)
            return true;

        if (heldItem != null && heldItem.itemId == requiredItemId)
        {
            Open();
            return true;
        }

        return false;
    }

    // Kulcs nélkül is kinyitható (pl. egy NPC nyitja)
    public void Open()
    {
        if (isOpen)
            return;

        isOpen = true;
        StartCoroutine(SlideOpen());

        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayDoorOpen();

        if (GlitchEffect.Instance != null)
            GlitchEffect.Instance.Trigger(0.5f);
    }

    IEnumerator SlideOpen()
    {
        Vector3 start = transform.position;
        Vector3 end = start + openOffset;
        float t = 0f;

        while (t < openDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / openDuration);
            transform.position = Vector3.Lerp(start, end, k);
            yield return null;
        }

        transform.position = end;
    }
}