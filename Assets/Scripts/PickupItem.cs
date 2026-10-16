using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PickupItem : MonoBehaviour
{
    [Header("Identity")]
    public string itemId = "Item";

    [Header("Message")]
    [TextArea]
    public string heldMessage; // shown on screen while held

    [Header("Materials")]
    public Material cheapMaterial; // PS2 look, when lying in the world
    public Material niceMaterial;  // detailed look, when held

    [Header("Pop effect")]
    public float popAmount = 0.3f;
    public float popDuration = 0.25f;

    // Ha igaz, a világ már kész: minden tárgy mindig szép
    public static bool worldRevealed;

    private Rigidbody rb;
    private Collider[] colliders;
    private Renderer[] renderers;
    private Vector3 originalScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
        renderers = GetComponentsInChildren<Renderer>();
        originalScale = transform.localScale;

        SetMaterial(cheapMaterial);
    }

    public void Pickup(Transform holdPoint)
    {
        // Fizika ki, hogy ne lökje el a játékost és ne essen el
        rb.isKinematic = true;
        foreach (Collider c in colliders)
            c.enabled = false;

        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        SetMaterial(niceMaterial);
        PlayEffect(0.8f);

        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayPickup();
    }

    public void Drop()
    {
        transform.SetParent(null);

        foreach (Collider c in colliders)
            c.enabled = true;
        rb.isKinematic = false;

        SetMaterial(cheapMaterial);
        PlayEffect(0.4f);

        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayDrop();
    }

    void PlayEffect(float flashStrength)
    {
        if (SwapEffect.Instance != null)
            SwapEffect.Instance.Flash(flashStrength);

        if (GlitchEffect.Instance != null)
            GlitchEffect.Instance.Trigger(flashStrength * 0.35f);

        StopAllCoroutines();
        StartCoroutine(PopRoutine());
    }

    // A tárgy egy pillanatra megnõ, aztán visszaáll
    IEnumerator PopRoutine()
    {
        float t = 0f;
        while (t < popDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Sin(Mathf.Clamp01(t / popDuration) * Mathf.PI);
            transform.localScale = originalScale * (1f + popAmount * k);
            yield return null;
        }
        transform.localScale = originalScale;
    }

    public void ForceNice()
    {
        SetMaterial(niceMaterial);
    }

    void SetMaterial(Material mat)
    {
        if (worldRevealed)
            mat = niceMaterial;

        if (mat == null)
            return;

        foreach (Renderer r in renderers)
            r.sharedMaterial = mat;
    }
}