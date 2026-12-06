using UnityEngine;

public class Stockpile : MonoBehaviour
{
    public int wood;
    public int food;
    public int totalWood;   // összesen begyûjtött fa (statisztika)
    public int totalFood;   // összesen begyûjtött étel (statisztika)
    public int goal = 10;

    private GUIStyle style;

    public void Add(int amount)
    {
        wood += amount;
        totalWood += amount;
    }

    // Étel elfogyasztása: igaz, ha volt elég
    public bool TakeFood(int amount)
    {
        if (food >= amount)
        {
            food -= amount;
            return true;
        }
        return false;
    }

    public void Add(ResourceType type, int amount)
    {
        if (type == ResourceType.Food)
        {
            food += amount;
            totalFood += amount;
        }
        else
        {
            wood += amount;
            totalWood += amount;
        }
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 28;
            style.normal.textColor = Color.white;
        }

        string text = "Wood: " + wood;

        GUI.Label(new Rect(20, 20, 500, 40), text, style);
        GUI.Label(new Rect(20, 60, 500, 40), "Food: " + food, style);
    }
}