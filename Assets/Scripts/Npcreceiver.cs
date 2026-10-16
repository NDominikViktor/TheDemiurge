using UnityEngine;

public class NpcReceiver : MonoBehaviour
{
    [Header("Request")]
    public string requiredItemId = "Mirror";

    [TextArea] public string requestText = "I cannot see myself. Bring me what shows me my face.";
    [TextArea] public string thanksText = "Now I see. Thank you.";
    [TextArea] public string wrongItemText = "That is not what I need.";

    [Header("Reward")]
    public Door doorToOpen;

    private bool satisfied;

    // Amit az NPC mond, ha rányomsz üres kézzel
    public string Talk()
    {
        return satisfied ? thanksText : requestText;
    }

    // Igaz, ha az NPC elfogadta a tárgyat
    public bool TryGive(PickupItem item, out string response)
    {
        if (satisfied)
        {
            response = thanksText;
            return false;
        }

        if (item.itemId == requiredItemId)
        {
            satisfied = true;
            if (doorToOpen != null)
                doorToOpen.Open();

            response = thanksText;
            return true;
        }

        response = wrongItemText;
        return false;
    }
}