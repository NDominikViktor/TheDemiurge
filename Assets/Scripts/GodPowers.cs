using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// A játékos isteni képességei: Q - fa ültetése, N - nap/éjszaka, R - esõ.
public class GodPowers : MonoBehaviour
{
    public static bool IsRaining;

    [Header("References")]
    public Transform cameraTransform;
    public Light sun;

    [Header("Plant tree (Q)")]
    public GameObject treePrefab;
    public float plantRange = 15f;
    public float plantCooldown = 3f;
    public int maxTrees = 25;
    public float growTime = 3f;

    [Header("Day / night (N)")]
    public float transitionTime = 3f;
    public float nightSunIntensity = 0.08f;
    public Color nightSunColor = new Color(0.45f, 0.55f, 1f);
    public float nightAmbient = 0.15f;
    public Color nightFogColor = new Color(0.02f, 0.03f, 0.08f);

    [Header("Rain (R)")]
    public float rainDuration = 60f;
    public AudioClip rainLoop;

    private float nextPlantTime;
    private int plantedCount;
    private bool isNight;
    private Coroutine dayNightRoutine;

    private float daySunIntensity = 1f;
    private Color daySunColor = Color.white;
    private float dayAmbient = 1f;
    private Color dayFogColor = Color.gray;

    private AudioSource rainSource;
    private float rainTimer;

    private GUIStyle legendStyle;
    private GUIStyle statusStyle;
    private string statusText = "";
    private float statusTimer;

    void Awake()
    {
        IsRaining = false;
    }

    void Start()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (sun != null)
        {
            daySunIntensity = sun.intensity;
            daySunColor = sun.color;
        }
        dayAmbient = RenderSettings.ambientIntensity;
        dayFogColor = RenderSettings.fogColor;

        rainSource = gameObject.AddComponent<AudioSource>();
        rainSource.loop = true;
        rainSource.playOnAwake = false;
        rainSource.spatialBlend = 0f;
        rainSource.volume = 0f;
        rainSource.clip = rainLoop;
    }

    void Update()
    {
        // Szünetben nincs képesség
        if (Time.timeScale == 0f)
            return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
            TryPlantTree();
        if (Keyboard.current.nKey.wasPressedThisFrame)
            ToggleNight();
        if (Keyboard.current.rKey.wasPressedThisFrame)
            ToggleRain();

        if (statusTimer > 0f)
            statusTimer -= Time.deltaTime;

        UpdateRain();
    }

    // ---------- Fa ültetése ----------

    void TryPlantTree()
    {
        if (treePrefab == null || cameraTransform == null)
            return;

        if (Time.time < nextPlantTime)
        {
            Say("The world is still settling...");
            return;
        }

        if (plantedCount >= maxTrees)
        {
            Say("The world has enough trees.");
            return;
        }

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, plantRange) || hit.normal.y < 0.7f)
            return;

        // Ne ültessünk akadályra
        if (Physics.CheckSphere(hit.point + Vector3.up * 1.2f, 0.8f))
        {
            Say("Something is in the way.");
            return;
        }

        GameObject tree = Instantiate(treePrefab, hit.point, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
        StartCoroutine(Grow(tree.transform));

        plantedCount++;
        nextPlantTime = Time.time + plantCooldown;

        // A játékos tette, ezért glitch és hang jelzi
        if (SwapEffect.Instance != null)
            SwapEffect.Instance.Flash(0.4f);
        if (GlitchEffect.Instance != null)
            GlitchEffect.Instance.Trigger(0.35f);
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayPickup();
    }

    IEnumerator Grow(Transform tree)
    {
        Vector3 target = tree.localScale;
        tree.localScale = target * 0.05f;

        float t = 0f;
        while (t < growTime && tree != null)
        {
            t += Time.deltaTime;
            tree.localScale = target * Mathf.Lerp(0.05f, 1f, Mathf.SmoothStep(0f, 1f, t / growTime));
            yield return null;
        }

        if (tree != null)
            tree.localScale = target;
    }

    // ---------- Nap és éjszaka ----------

    void ToggleNight()
    {
        isNight = !isNight;

        if (dayNightRoutine != null)
            StopCoroutine(dayNightRoutine);
        dayNightRoutine = StartCoroutine(Transition(isNight));

        if (GlitchEffect.Instance != null)
            GlitchEffect.Instance.Trigger(0.3f);
    }

    IEnumerator Transition(bool toNight)
    {
        float startIntensity = sun != null ? sun.intensity : 0f;
        Color startColor = sun != null ? sun.color : Color.white;
        float startAmbient = RenderSettings.ambientIntensity;
        Color startFog = RenderSettings.fogColor;

        float targetIntensity = toNight ? nightSunIntensity : daySunIntensity;
        Color targetColor = toNight ? nightSunColor : daySunColor;
        float targetAmbient = toNight ? nightAmbient : dayAmbient;
        Color targetFog = toNight ? nightFogColor : dayFogColor;

        float t = 0f;
        while (t < transitionTime)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / transitionTime);

            if (sun != null)
            {
                sun.intensity = Mathf.Lerp(startIntensity, targetIntensity, k);
                sun.color = Color.Lerp(startColor, targetColor, k);
            }
            RenderSettings.ambientIntensity = Mathf.Lerp(startAmbient, targetAmbient, k);
            RenderSettings.fogColor = Color.Lerp(startFog, targetFog, k);
            yield return null;
        }
    }

    // ---------- Esõ ----------

    void ToggleRain()
    {
        if (IsRaining)
        {
            IsRaining = false;
        }
        else
        {
            IsRaining = true;
            rainTimer = rainDuration;
            if (rainLoop != null && !rainSource.isPlaying)
                rainSource.Play();

            if (GlitchEffect.Instance != null)
                GlitchEffect.Instance.Trigger(0.3f);
        }
    }

    void UpdateRain()
    {
        if (IsRaining)
        {
            rainTimer -= Time.deltaTime;
            if (rainTimer <= 0f)
                IsRaining = false;
        }

        // Az esõ hangja fokozatosan erõsödik és halkul
        float targetVolume = IsRaining ? 0.5f : 0f;
        rainSource.volume = Mathf.MoveTowards(rainSource.volume, targetVolume, Time.deltaTime * 0.5f);
        if (!IsRaining && rainSource.isPlaying && rainSource.volume <= 0f)
            rainSource.Stop();
    }

    // ---------- Feliratok és az esõ rajzolása ----------

    void Say(string text)
    {
        statusText = text;
        statusTimer = 2f;
    }

    void OnGUI()
    {
        if (legendStyle == null)
        {
            legendStyle = new GUIStyle(GUI.skin.label);
            legendStyle.fontSize = 18;
            legendStyle.alignment = TextAnchor.MiddleRight;
            legendStyle.normal.textColor = new Color(1f, 1f, 1f, 0.55f);

            statusStyle = new GUIStyle(GUI.skin.label);
            statusStyle.fontSize = 22;
            statusStyle.alignment = TextAnchor.MiddleCenter;
            statusStyle.normal.textColor = Color.white;
        }

        // Esõcseppek: vékony, gyorsan hulló csíkok a képernyõn
        if (IsRaining)
        {
            GUI.depth = 10;
            GUI.color = new Color(0.8f, 0.85f, 1f, 0.35f);
            for (int i = 0; i < 140; i++)
            {
                float seed = i * 37.17f;
                float x = Mathf.Repeat(seed * 13.7f, Screen.width);
                float speed = 900f + (i % 7) * 120f;
                float y = Mathf.Repeat(Time.time * speed + seed * 91f, Screen.height + 40f) - 20f;
                GUI.DrawTexture(new Rect(x, y, 2f, 22f), Texture2D.whiteTexture);
            }
            GUI.color = Color.white;
        }

        GUI.Label(new Rect(Screen.width - 620, Screen.height - 40, 600, 30),
                  "Q - plant tree      N - day / night      R - rain", legendStyle);

        if (statusTimer > 0f)
            GUI.Label(new Rect(0, Screen.height * 0.35f, Screen.width, 40), statusText, statusStyle);
    }
}