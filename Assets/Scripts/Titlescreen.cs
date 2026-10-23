using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    public string firstScene = "Main";
    public string title = "THE DEMIURGE";

    private GUIStyle titleStyle;
    private GUIStyle smallStyle;
    private float glitchTimer;
    private Vector2 glitchOffset;
    private bool glitching;

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        // Véletlenszerû, rövid glitch a címen
        glitchTimer -= Time.deltaTime;
        if (glitchTimer <= 0f)
        {
            glitching = !glitching && Random.value < 0.4f;
            glitchOffset = new Vector2(Random.Range(-10f, 10f), Random.Range(-4f, 4f));
            glitchTimer = glitching ? Random.Range(0.05f, 0.15f) : Random.Range(0.3f, 1.2f);
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.spaceKey.wasPressedThisFrame ||
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            SceneManager.LoadScene(firstScene);
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Application.Quit();
    }

    void OnGUI()
    {
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 72;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.fontStyle = FontStyle.Bold;

            smallStyle = new GUIStyle(GUI.skin.label);
            smallStyle.fontSize = 24;
            smallStyle.alignment = TextAnchor.MiddleCenter;
            smallStyle.normal.textColor = new Color(0.8f, 0.8f, 0.8f);
        }

        Rect titleRect = new Rect(0, Screen.height * 0.28f, Screen.width, 120f);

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

        GUI.Label(new Rect(0, Screen.height * 0.5f, Screen.width, 40f),
                  "Press ENTER or click to begin", smallStyle);

        GUI.Label(new Rect(0, Screen.height * 0.82f, Screen.width, 120f),
                  "WASD - move      Mouse - look      E - interact      Esc - release mouse / quit",
                  smallStyle);
    }
}