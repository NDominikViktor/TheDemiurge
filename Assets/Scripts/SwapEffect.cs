using UnityEngine;

public class SwapEffect : MonoBehaviour
{
    public static SwapEffect Instance;

    [Header("Flash")]
    public Color flashColor = Color.white;
    public float flashDuration = 0.2f;

    private float alpha;

    void Awake()
    {
        Instance = this;
    }

    // strength: 0-1, mennyire erõs a villanás
    public void Flash(float strength = 0.8f)
    {
        alpha = Mathf.Clamp01(strength * (GameSettings.ReduceGlitch ? 0.3f : 1f));
    }

    void Update()
    {
        if (alpha > 0f)
            alpha = Mathf.MoveTowards(alpha, 0f, Time.deltaTime / flashDuration);
    }

    void OnGUI()
    {
        if (alpha <= 0f)
            return;

        Color c = flashColor;
        c.a = alpha;
        GUI.color = c;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
    }
}