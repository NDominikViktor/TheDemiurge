using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    public string firstScene = "Main";
    public string title = "THE DEMIURGE";

    private GUIStyle titleStyle;
    private GUIStyle smallStyle;
    private GUIStyle creditsStyle;
    private int lastHeight;
    private float glitchTimer;
    private Vector2 glitchOffset;
    private bool glitching;
    private bool showCredits;

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        AudioListener.volume = GameSettings.Volume;
    }

    void Update()
    {
        // Véletlenszerû, rövid glitch a címen (ha nincs lecsökkentve)
        glitchTimer -= Time.deltaTime;
        if (glitchTimer <= 0f)
        {
            bool allowed = !GameSettings.ReduceGlitch;
            glitching = allowed && !glitching && Random.value < 0.4f;
            glitchOffset = new Vector2(Random.Range(-10f, 10f), Random.Range(-4f, 4f));
            glitchTimer = glitching ? Random.Range(0.05f, 0.15f) : Random.Range(0.3f, 1.2f);
        }

        if (Keyboard.current.cKey.wasPressedThisFrame)
            showCredits = !showCredits;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (showCredits)
                showCredits = false;
            else
                QuitGame();
        }

        if (!showCredits &&
            (Keyboard.current.enterKey.wasPressedThisFrame ||
             Keyboard.current.spaceKey.wasPressedThisFrame ||
             Mouse.current.leftButton.wasPressedThisFrame))
        {
            SceneManager.LoadScene(firstScene);
        }
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void BuildStyles(float s)
    {
        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = Mathf.RoundToInt(72f * s);
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.fontStyle = FontStyle.Bold;

        smallStyle = new GUIStyle(GUI.skin.label);
        smallStyle.fontSize = Mathf.RoundToInt(24f * s);
        smallStyle.alignment = TextAnchor.MiddleCenter;
        smallStyle.wordWrap = true;
        smallStyle.normal.textColor = new Color(0.8f, 0.8f, 0.8f);

        creditsStyle = new GUIStyle(GUI.skin.label);
        creditsStyle.fontSize = Mathf.RoundToInt(22f * s);
        creditsStyle.alignment = TextAnchor.MiddleCenter;
        creditsStyle.wordWrap = true;
        creditsStyle.normal.textColor = Color.white;
    }

    void OnGUI()
    {
        float s = Mathf.Clamp(Screen.height / 1080f, 0.6f, 1.6f);
        if (titleStyle == null || lastHeight != Screen.height)
        {
            BuildStyles(s);
            lastHeight = Screen.height;
        }

        if (showCredits)
        {
            GUI.Label(new Rect(Screen.width * 0.1f, Screen.height * 0.05f, Screen.width * 0.8f, Screen.height * 0.8f),
                      GameSettings.Credits, creditsStyle);
            GUI.Label(new Rect(0, Screen.height * 0.88f, Screen.width, 40f * s), "C or Esc - back", smallStyle);
            return;
        }

        Rect titleRect = new Rect(0, Screen.height * 0.28f, Screen.width, 120f * s);

        if (glitching)
        {
            // Színeltolódásos glitch: piros és cián másolat a cím mögött
            titleStyle.normal.textColor = new Color(1f, 0f, 0.4f);
            GUI.Label(new Rect(titleRect.x + glitchOffset.x, titleRect.y + glitchOffset.y, titleRect.width, titleRect.height), title, titleStyle);
            titleStyle.normal.textColor = new Color(0f, 1f, 1f);
            GUI.Label(new Rect(titleRect.x - glitchOffset.x, titleRect.y - glitchOffset.y, titleRect.width, titleRect.height), title, titleStyle);
        }

        titleStyle.normal.textColor = Color.white;
        GUI.Label(titleRect, title, titleStyle);

        GUI.Label(new Rect(0, Screen.height * 0.5f, Screen.width, 40f * s),
                  "Press ENTER or click to begin", smallStyle);

        GUI.Label(new Rect(Screen.width * 0.1f, Screen.height * 0.78f, Screen.width * 0.8f, 100f * s),
                  "WASD - move      Mouse - look      E - interact      Esc - pause\nC - credits", smallStyle);
    }
}