using UnityEngine;

public enum ResourceType
{
    Wood,
    Food
}

// Egy begyûjthetõ erõforrás: fa vagy bokor (étel)
public class ChoppableTree : MonoBehaviour
{
    [Header("Resource")]
    public ResourceType resourceType = ResourceType.Wood;
    public int woodAmount = 3;   // mennyit lehet belõle begyûjteni (a régi név marad, hogy a meglévõ fák értéke ne vesszen el)
    public float workTime = 3f;  // mennyi ideig tart egy darabot begyûjteni

    public bool HasWood
    {
        get { return woodAmount > 0; }
    }

    // Levesz egy darabot a készletbõl
    public bool TakeWood()
    {
        if (woodAmount <= 0)
            return false;

        woodAmount--;

        // Ha elfogyott, eltûnik
        if (woodAmount <= 0)
            gameObject.SetActive(false);

        return true;
    }
}