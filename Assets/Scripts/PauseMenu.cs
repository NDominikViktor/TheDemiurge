using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Esc: szünet menü (folytatás, hangerõ, egér érzékenység, glitch csökkentés, vissza a címre, kilépés).
public class PauseMenu : MonoBehaviour
{
    public string titleScene = "Title";

    private bool paused;
    private GUIStyle titleStyle;
    private GUIStyle buttonStyle;
    private GUIStyle labelStyle;
    private GUIStyle toggleStyle;
    private int lastHeight;

    void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        AudioListener.volume = GameSettings.Volume;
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
        // Folytatáskor elmentjük a beállításokat
        if (paused && !value)
            PlayerPrefs.Save();

        paused = value;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    void BuildStyles(float scale)
    {
        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = Mathf.RoundToInt(56f * scale);
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = Mathf.RoundToInt(26f * scale);

        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = Mathf.RoundToInt(22f * scale);
        labelStyle.alignment = TextAnchor.MiddleCenter;
        labelStyle.normal.textColor = Color.white;

        toggleStyle = new GUIStyle(GUI.skin.toggle);
        toggleStyle.fontSize = Mathf.RoundToInt(22f * scale);
        toggleStyle.normal.textColor = Color.white;
        toggleStyle.onNormal.textColor = Color.white;
        toggleStyle.hover.textColor = Color.white;
        toggleStyle.onHover.textColor = Color.white;
    }

    void OnGUI()
    {
        if (!paused)
            return;

        GUI.depth = -200;

        float s = Mathf.Clamp(Screen.height / 1080f, 0.6f, 1.6f);
        if (titleStyle == null || lastHeight != Screen.height)
        {
            BuildStyles(s);
            lastHeight = Screen.height;
        }

        // Sötét háttér
        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float w = 460f * s;
        float x = (Screen.width - w) / 2f;
        float y = Screen.height * 0.06f;
        float gap = 14f * s;

        GUI.Label(new Rect(0, y, Screen.width, 80f * s), "PAUSED", titleStyle);
        y += 90f * s;

        if (GUI.Button(new Rect(x, y, w, 52f * s), "Resume", buttonStyle))
            SetPaused(false);
        y += 52f * s + gap;

        // Hangerõ
        GUI.Label(new Rect(x, y, w, 30f * s), "Volume", labelStyle);
        y += 30f * s;
        float volume = GUI.HorizontalSlider(new Rect(x, y, w, 24f * s), GameSettings.Volume, 0f, 1f);
        if (!Mathf.Approximately(volume, GameSettings.Volume))
        {
            GameSettings.Volume = volume;
            AudioListener.volume = volume;
        }
        y += 24f * s + gap;

        // Egér érzékenység
        GUI.Label(new Rect(x, y, w, 30f * s), "Mouse sensitivity", labelStyle);
        y += 30f * s;
        float sens = GUI.HorizontalSlider(new Rect(x, y, w, 24f * s), GameSettings.SensitivityScale, 0.3f, 2f);
        if (!Mathf.Approximately(sens, GameSettings.SensitivityScale))
            GameSettings.SensitivityScale = sens;
        y += 24f * s + gap;

        // Glitch csökkentése
        bool reduce = GUI.Toggle(new Rect(x, y, w, 34f * s), GameSettings.ReduceGlitch, "  Reduce glitch effects", toggleStyle);
        if (reduce != GameSettings.ReduceGlitch)
            GameSettings.ReduceGlitch = reduce;
        y += 34f * s + gap * 1.5f;

        if (GUI.Button(new Rect(x, y, w, 52f * s), "Back to title", buttonStyle))
        {
            PlayerPrefs.Save();
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene(titleScene);
        }
        y += 52f * s + gap;

        if (GUI.Button(new Rect(x, y, w, 52f * s), "Quit", buttonStyle))
            QuitGame();
    }

    void QuitGame()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}