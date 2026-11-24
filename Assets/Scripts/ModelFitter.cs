using UnityEngine;

// Az importált modellt a megadott magasságúra méretezi, és a talpát a gyökér síkjára teszi.
// Így nem számít, hol van a modell forgáspontja (pivot), és mekkora az eredeti mérete.
public class ModelFitter : MonoBehaviour
{
    public Transform model;           // az importált modell (gyerekobjektum)
    public float targetHeight = 3f;   // ekkora magas legyen (méter)
    public float groundOffset = 0f;   // a talp magassága a gyökérhez képest (dolgozónál -1)
    public bool fitOnAwake = true;

    void Awake()
    {
        if (fitOnAwake)
            Fit();
    }

    // A komponens jobb felső ⋮ menüjében is elindítható: "Fit model now"
    [ContextMenu("Fit model now")]
    public void Fit()
    {
        if (model == null)
            return;

        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return;

        Bounds bounds = GetBounds(renderers);
        if (bounds.size.y <= 0.0001f)
            return;

        // 1. Méretezés a kívánt magasságra
        model.localScale *= targetHeight / bounds.size.y;

        // 2. A talp és a közép a gyökér alá
        bounds = GetBounds(renderers);
        Vector3 target = new Vector3(transform.position.x, transform.position.y + groundOffset, transform.position.z);
        Vector3 current = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        model.position += target - current;
    }

    Bounds GetBounds(Renderer[] renderers)
    {
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }
}