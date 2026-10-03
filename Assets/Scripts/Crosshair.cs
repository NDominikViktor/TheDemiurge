using UnityEngine;

public class Crosshair : MonoBehaviour
{
    public float size = 6f;
    public Color color = Color.white;

    // Egyszerû pont a képernyõ közepén, nem kell hozzá Canvas
    void OnGUI()
    {
        float x = (Screen.width - size) / 2f;
        float y = (Screen.height - size) / 2f;

        GUI.color = color;
        GUI.DrawTexture(new Rect(x, y, size, size), Texture2D.whiteTexture);
    }
}