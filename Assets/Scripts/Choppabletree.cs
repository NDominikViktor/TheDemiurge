using System.Collections;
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

    [Header("Regrow")]
    public float regrowTime = 0f; // 0 = soha nem nõ vissza (pl. fa), egyébként ennyi mp után újra megtelik (pl. bokor)

    private int maxAmount;
    private Renderer[] renderers;
    private Collider[] colliders;

    void Awake()
    {
        maxAmount = woodAmount;
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
    }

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

        if (woodAmount <= 0)
        {
            if (regrowTime > 0f)
                StartCoroutine(Regrow());
            else
                gameObject.SetActive(false);
        }

        return true;
    }

    // Eltûnik, majd egy idõ után visszanõ
    IEnumerator Regrow()
    {
        SetVisible(false);
        // Esõben háromszor gyorsabban nõ vissza
        float waited = 0f;
        while (waited < regrowTime)
        {
            waited += Time.deltaTime * (GodPowers.IsRaining ? 3f : 1f);
            yield return null;
        }
        woodAmount = maxAmount;
        SetVisible(true);
    }

    void SetVisible(bool visible)
    {
        foreach (Renderer r in renderers)
            r.enabled = visible;
        foreach (Collider c in colliders)
            c.enabled = visible;
    }
}