using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Esc: szünet menü (folytatás, hangerõ, vissza a címképernyõre, kilépés).
public class PauseMenu : MonoBehaviour
{
    public string titleScene = "Title";

    private bool paused;
    private GUIStyle titleStyle;
    private GUIStyle buttonStyle;
    private GUIStyle labelStyle;

    void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            SetPaused(!paused);
    }

    void SetPaused(bool value)
    {
        paused = value;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    void OnGUI()
    {
        if (!paused)
            return;

        GUI.depth = -200;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 56;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.normal.textColor = Color.white;

            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 26;

            labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.fontSize = 22;
            labelStyle.alignment = TextAnchor.MiddleCenter;
            labelStyle.normal.textColor = Color.white;
        }

        // Sötét háttér
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float w = 420f;
        float x = (Screen.width - w) / 2f;
        float y = Screen.height * 0.18f;

        GUI.Label(new Rect(0, y, Screen.width, 80f), "PAUSED", titleStyle);
        y += 110f;

        if (GUI.Button(new Rect(x, y, w, 56f), "Resume", buttonStyle))
            SetPaused(false);
        y += 78f;

        GUI.Label(new Rect(x, y, w, 30f), "Volume", labelStyle);
        y += 32f;
        AudioListener.volume = GUI.HorizontalSlider(new Rect(x, y, w, 24f), AudioListener.volume, 0f, 1f);
        y += 52f;

        if (GUI.Button(new Rect(x, y, w, 56f), "Back to title", buttonStyle))
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene(titleScene);
        }
        y += 78f;

        if (GUI.Button(new Rect(x, y, w, 56f), "Quit", buttonStyle))
            Application.Quit();
    }
}