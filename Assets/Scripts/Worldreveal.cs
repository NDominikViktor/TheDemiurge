using System.Collections;
using UnityEngine;

[System.Serializable]
public class MaterialPair
{
    public Material cheap; // PS2 look
    public Material nice;  // detailed look
}

public class WorldReveal : MonoBehaviour
{
    [Header("World materials")]
    public MaterialPair[] pairs;

    [Header("Lighting")]
    public Light sun;
    public float finalSunIntensity = 1.4f;
    public Color finalSunColor = new Color(1f, 0.93f, 0.78f);
    public float fadeDuration = 4f;

    [Header("Message")]
    public string finalMessage = "The world is complete.";
    public float messageDuration = 8f;

    private bool triggered;
    private float messageTimer;
    private GUIStyle messageStyle;

    void Awake()
    {
        PickupItem.worldRevealed = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        // Csak a játékos indítja el
        if (other.GetComponent<PlayerController>() == null)
            return;

        triggered = true;
        StartCoroutine(Reveal());
    }

    IEnumerator Reveal()
    {
        if (SwapEffect.Instance != null)
            SwapEffect.Instance.Flash(1f);

        SwapWorldMaterials();

        // Minden tárgy végleg szép lesz
        PickupItem.worldRevealed = true;
        foreach (PickupItem item in FindObjectsByType<PickupItem>(FindObjectsSortMode.None))
            item.ForceNice();

        // Köd eltûnik, fény felmelegszik és erõsödik
        float startDensity = RenderSettings.fogDensity;
        float startIntensity = sun != null ? sun.intensity : 0f;
        Color startColor = sun != null ? sun.color : Color.white;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / fadeDuration);

            RenderSettings.fogDensity = Mathf.Lerp(startDensity, 0f, k);
            if (sun != null)
            {
                sun.intensity = Mathf.Lerp(startIntensity, finalSunIntensity, k);
                sun.color = Color.Lerp(startColor, finalSunColor, k);
            }
            yield return null;
        }

        RenderSettings.fog = false;
        messageTimer = messageDuration;
    }

    void SwapWorldMaterials()
    {
        foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            Material[] mats = r.sharedMaterials;
            bool changed = false;

            for (int i = 0; i < mats.Length; i++)
            {
                foreach (MaterialPair pair in pairs)
                {
                    if (pair.cheap != null && pair.nice != null && mats[i] == pair.cheap)
                    {
                        mats[i] = pair.nice;
                        changed = true;
                    }
                }
            }

            if (changed)
                r.sharedMaterials = mats;
        }
    }

    void Update()
    {
        if (messageTimer > 0f)
            messageTimer -= Time.deltaTime;
    }

    void OnGUI()
    {
        if (messageTimer <= 0f)
            return;

        if (messageStyle == null)
        {
            messageStyle = new GUIStyle(GUI.skin.label);
            messageStyle.fontSize = 48;
            messageStyle.alignment = TextAnchor.MiddleCenter;
            messageStyle.normal.textColor = Color.white;
        }

        GUI.Label(new Rect(0, Screen.height * 0.25f, Screen.width, 80f), finalMessage, messageStyle);
    }
}