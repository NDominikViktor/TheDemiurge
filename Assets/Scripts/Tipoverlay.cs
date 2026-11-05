using UnityEngine;

// Pár rövid tipp a jelenet elején, és egy állandó, halk súgó a sarokban.
public class TipOverlay : MonoBehaviour
{
    [TextArea]
    public string[] tips =
    {
        "Look at a worker and press E to select it.",
        "Look at a tree or a bush and press E to send the worker to work.",
        "Press F to pick a worker up, and F again to put it down.",
        "Wood builds a hut. Food keeps your workers fed."
    };

    public float startDelay = 3f;
    public float tipDuration = 5f;
    public float fadeTime = 0.6f;

    [TextArea]
    public string legend = "E - select / interact      F - grab / place      Esc - release mouse";

    private GUIStyle tipStyle;
    private GUIStyle legendStyle;
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
    }

    void OnGUI()
    {
        if (tipStyle == null)
        {
            tipStyle = new GUIStyle(GUI.skin.label);
            tipStyle.fontSize = 28;
            tipStyle.alignment = TextAnchor.MiddleCenter;
            tipStyle.wordWrap = true;

            legendStyle = new GUIStyle(GUI.skin.label);
            legendStyle.fontSize = 18;
            legendStyle.normal.textColor = new Color(1f, 1f, 1f, 0.55f);
        }

        // Állandó súgó bal alul
        GUI.Label(new Rect(20, Screen.height - 40, 900, 30), legend, legendStyle);

        // A tippek egymás után, halványodva
        float t = timer - startDelay;
        if (t < 0f || tips.Length == 0)
            return;

        int index = (int)(t / tipDuration);
        if (index >= tips.Length)
            return;

        float local = t - index * tipDuration;
        float alpha = Mathf.Clamp01(Mathf.Min(local / fadeTime, (tipDuration - local) / fadeTime));

        tipStyle.normal.textColor = new Color(1f, 1f, 1f, alpha);
        GUI.Label(new Rect(Screen.width * 0.15f, Screen.height * 0.72f, Screen.width * 0.7f, 90f), tips[index], tipStyle);
    }
}