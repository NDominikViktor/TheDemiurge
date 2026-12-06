using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// A játék vége: glitch, elsötétülés, két felirat, majd vissza a címképernyõre.
public class EndSequence : MonoBehaviour
{
    [TextArea]
    public string[] lines = { "The world cannot hold you.", "Thank you for playing." };

    public float glitchTime = 1.2f;
    public float fadeDuration = 3f;
    public float lineFadeTime = 0.8f;
    public float lineHoldTime = 3f;
    public string nextScene = "Title";

    private float fadeAlpha;
    private float textAlpha;
    private string currentLine = "";
    private GUIStyle style;

    // delay: mennyi idõ után induljon (a kunyhó üzenetének hossza)
    public void Begin(float delay)
    {
        StartCoroutine(Run(delay));
    }

    IEnumerator Run(float delay)
    {
        yield return new WaitForSeconds(delay);

        // A játékos mozgása és a feliratok kikapcsolása
        DisableIfFound<PlayerController>();
        DisableIfFound<PlayerInteraction>();
        DisableIfFound<Crosshair>();
        DisableIfFound<Stockpile>();

        if (GlitchEffect.Instance != null)
            GlitchEffect.Instance.Trigger(glitchTime);
        yield return new WaitForSeconds(glitchTime);

        // Elsötétülés
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeAlpha = Mathf.Clamp01(t / fadeDuration);
            yield return null;
        }
        fadeAlpha = 1f;

        // Feliratok egymás után
        foreach (string line in lines)
        {
            currentLine = line;
            yield return Fade(0f, 1f);
            yield return new WaitForSeconds(lineHoldTime);
            yield return Fade(1f, 0f);
        }

        // Statisztika a végén
        currentLine = BuildStats();
        yield return Fade(0f, 1f);
        yield return new WaitForSeconds(lineHoldTime + 1.5f);
        yield return Fade(1f, 0f);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(nextScene);
    }

    string BuildStats()
    {
        Stockpile stock = FindFirstObjectByType<Stockpile>();
        int wood = stock != null ? stock.totalWood : 0;
        int food = stock != null ? stock.totalFood : 0;
        int seconds = Mathf.RoundToInt(Time.timeSinceLevelLoad);

        return "Wood gathered: " + wood + "\nFood gathered: " + food +
               "\nTime in the village: " + (seconds / 60) + ":" + (seconds % 60).ToString("00");
    }

    IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < lineFadeTime)
        {
            t += Time.deltaTime;
            textAlpha = Mathf.Lerp(from, to, t / lineFadeTime);
            yield return null;
        }
        textAlpha = to;
    }

    void DisableIfFound<T>() where T : Behaviour
    {
        T found = FindFirstObjectByType<T>();
        if (found != null)
            found.enabled = false;
    }

    void OnGUI()
    {
        if (fadeAlpha <= 0f)
            return;

        // Alacsonyabb depth = a többi felirat fölé rajzol
        GUI.depth = -100;

        GUI.color = new Color(0f, 0f, 0f, fadeAlpha);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 44;
            style.alignment = TextAnchor.MiddleCenter;
        }

        style.normal.textColor = new Color(1f, 1f, 1f, textAlpha);
        GUI.color = Color.white;
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), currentLine, style);
    }
}