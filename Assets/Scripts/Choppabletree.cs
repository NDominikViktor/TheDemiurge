using UnityEngine;

public class ChoppableTree : MonoBehaviour
{
    public int woodAmount = 3;

    public bool HasWood
    {
        get { return woodAmount > 0; }
    }

    // Levesz egy fát a készletbõl
    public bool TakeWood()
    {
        if (woodAmount <= 0)
            return false;

        woodAmount--;

        // Ha elfogyott, a fa eltûnik
        if (woodAmount <= 0)
            gameObject.SetActive(false);

        return true;
    }
}