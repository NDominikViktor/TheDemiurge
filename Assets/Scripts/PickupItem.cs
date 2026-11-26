using System.Collections;
using System.Collections.Generic;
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

    [Header("Model while held (optional)")]
    public GameObject heldModel;   // az igazi modell, ez jelenik meg a kezedben
    public float heldScale = 0.4f; // a modell leghosszabb oldala a kézben (méter)
    public Vector3 heldEuler = Vector3.zero;
    public Vector3 heldOffset = Vector3.zero;
    public bool tuneLive;          // hangoláshoz: Play közben azonnal frissíti a kéz beállításait

    [Header("Pop effect")]
    public float popAmount = 0.3f;
    public float popDuration = 0.25f;

    // Ha igaz, a világ már kész: minden tárgy mindig szép
    public static bool worldRevealed;

    private Rigidbody rb;
    private Collider[] colliders;
    private Renderer[] renderers;
    private Vector3 originalScale;
    private bool isHeld;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;

        if (heldModel != null && !heldModel.scene.IsValid())
        {
            Debug.LogError("PickupItem on '" + name + "': Held Model is a Project asset, not an object in the scene. " +
                           "Drag the model from the Hierarchy (it must be a child of this object), not from the Project window.");
        }

        // A kézben tartott modell elemei nem tartoznak a földön látható alakhoz
        List<Renderer> baseRenderers = new List<Renderer>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (heldModel == null || !r.transform.IsChildOf(heldModel.transform))
                baseRenderers.Add(r);
        }
        renderers = baseRenderers.ToArray();

        List<Collider> baseColliders = new List<Collider>();
        foreach (Collider c in GetComponentsInChildren<Collider>(true))
        {
            if (heldModel == null || !c.transform.IsChildOf(heldModel.transform))
                baseColliders.Add(c);
        }
        colliders = baseColliders.ToArray();

        if (heldModel != null)
        {
            foreach (Collider c in heldModel.GetComponentsInChildren<Collider>(true))
                c.enabled = false;
            heldModel.SetActive(false);
        }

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

        isHeld = true;
        SetMaterial(niceMaterial);
        ShowHeldModel(true);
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

        isHeld = false;
        SetMaterial(cheapMaterial);
        ShowHeldModel(false);
        PlayEffect(0.4f);

        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayDrop();
    }

    // Kézben az igazi modell látszik, a földön a PS2-es alak
    void Update()
    {
        // Hangolás: a kézben tartott modell minden képkockán újraigazodik
        if (tuneLive && isHeld && heldModel != null)
            ShowHeldModel(true, false);
    }

    void ShowHeldModel(bool show, bool log = true)
    {
        if (heldModel == null)
            return;

        foreach (Renderer r in renderers)
            r.enabled = !show;

        if (show)
        {
            heldModel.SetActive(true);

            Transform t = heldModel.transform;
            t.localScale = Vector3.one;
            t.localRotation = Quaternion.Euler(heldEuler);

            Renderer[] modelRenderers = heldModel.GetComponentsInChildren<Renderer>();
            if (modelRenderers.Length > 0)
            {
                // 1. A modell leghosszabb oldala pontosan heldScale méter legyen
                Bounds b = GetBounds(modelRenderers);
                float largest = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
                if (largest > 0.0001f)
                    t.localScale = t.localScale * (heldScale / largest);

                // 2. A modell közepe a kéz pontjára (és az eltolásra) kerül
                b = GetBounds(modelRenderers);
                t.position += (transform.position + heldOffset) - b.center;
            }
            else
            {
                Debug.LogWarning("Held model '" + heldModel.name + "' has no renderers (nothing to show).");
            }
        }
        else
        {
            heldModel.SetActive(false);
        }
    }


    Bounds GetBounds(Renderer[] rs)
    {
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++)
            b.Encapsulate(rs[i].bounds);
        return b;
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