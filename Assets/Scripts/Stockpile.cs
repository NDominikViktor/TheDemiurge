using UnityEngine;

public class Stockpile : MonoBehaviour
{
    public int wood;
    public int goal = 10;

    private GUIStyle style;

    public void Add(int amount)
    {
        wood += amount;
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 28;
            style.normal.textColor = Color.white;
        }

        string text = "Wood: " + wood + " / " + goal;
        if (wood >= goal)
            text += "  - enough!";

        GUI.Label(new Rect(20, 20, 500, 40), text, style);
    }
}