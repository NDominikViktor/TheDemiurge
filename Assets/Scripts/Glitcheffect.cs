using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Amikor a játékos hozzáér valamihez, a világ egy pillanatra "elromlik":
// a megadott anyagok hiányzó textúrára váltanak, és remeg a kamera.
public class GlitchEffect : MonoBehaviour
{
    public static GlitchEffect Instance;

    [Header("Materials")]
    public Material glitchMaterial;      // "missing texture" look
    public Material[] worldMaterials;    // these get glitched (e.g. PS2_Floor, PS2_Wall)

    [Header("Camera shake")]
    public Transform cameraTransform;
    public float shakeAmount = 0.03f;

    [Header("Timing")]
    public float flickerInterval = 0.05f;

    private class Target
    {
        public Renderer renderer;
        public Material[] originals;
    }

    private List<Target> targets = new List<Target>();
    private Vector3 cameraStart;
    private Coroutine running;

    void Awake()
    {
        Instance = this;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (cameraTransform != null)
            cameraStart = cameraTransform.localPosition;
    }

    void Start()
    {
        CollectTargets();
    }

    // Megkeresi azokat a felületeket, amik a megadott anyagokat használják
    void CollectTargets()
    {
        targets.Clear();

        foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            Material[] mats = r.sharedMaterials;
            bool match = false;

            foreach (Material m in mats)
            {
                foreach (Material w in worldMaterials)
                {
                    if (m != null && m == w)
                        match = true;
                }
            }

            if (match)
                targets.Add(new Target { renderer = r, originals = (Material[])mats.Clone() });
        }
    }

    // duration: mennyi ideig tart a glitch (másodperc)
    public void Trigger(float duration)
    {
        if (glitchMaterial == null)
            return;

        // Csökkentett módban csak egy nagyon rövid, remegés nélküli jelzés
        if (GameSettings.ReduceGlitch)
            duration = Mathf.Min(duration, 0.15f);

        if (running != null)
        {
            StopCoroutine(running);
            Restore();
        }

        running = StartCoroutine(Run(duration));
    }

    IEnumerator Run(float duration)
    {
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayGlitch();

        float t = 0f;
        while (t < duration)
        {
            SetGlitch(Random.value > 0.35f);

            if (cameraTransform != null)
                cameraTransform.localPosition = cameraStart + Random.insideUnitSphere * (GameSettings.ReduceGlitch ? 0f : shakeAmount);

            yield return new WaitForSeconds(flickerInterval);
            t += flickerInterval;
        }

        Restore();
        running = null;
    }

    void SetGlitch(bool on)
    {
        foreach (Target target in targets)
        {
            if (target.renderer == null)
                continue;

            if (on)
            {
                Material[] glitched = new Material[target.originals.Length];
                for (int i = 0; i < glitched.Length; i++)
                    glitched[i] = glitchMaterial;
                target.renderer.sharedMaterials = glitched;
            }
            else
            {
                target.renderer.sharedMaterials = target.originals;
            }
        }
    }

    void Restore()
    {
        SetGlitch(false);

        if (cameraTransform != null)
            cameraTransform.localPosition = cameraStart;
    }

    void OnDisable()
    {
        Restore();
    }
}