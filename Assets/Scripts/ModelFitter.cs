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

    // A talp magassága (világ koordinátában), diagnosztikához
    public float BottomY()
    {
        if (model == null)
            return 0f;

        Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
        return renderers.Length == 0 ? 0f : GetBounds(renderers).min.y;
    }

    // A háló saját méretéből számol (mindig friss, a Renderer.bounds-szal ellentétben)
    Bounds GetBounds(Renderer[] renderers)
    {
        bool first = true;
        Bounds result = new Bounds();

        foreach (Renderer r in renderers)
        {
            Bounds b;
            MeshFilter mf = r.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
                b = TransformBounds(mf.sharedMesh.bounds, r.transform.localToWorldMatrix);
            else
                b = r.bounds;

            if (first)
            {
                result = b;
                first = false;
            }
            else
            {
                result.Encapsulate(b);
            }
        }
        return result;
    }

    Bounds TransformBounds(Bounds local, Matrix4x4 matrix)
    {
        Vector3 c = local.center;
        Vector3 e = local.extents;

        Bounds result = new Bounds(matrix.MultiplyPoint3x4(c + new Vector3(-e.x, -e.y, -e.z)), Vector3.zero);
        for (int i = 1; i < 8; i++)
        {
            Vector3 corner = c + new Vector3(
                (i & 1) == 0 ? -e.x : e.x,
                (i & 2) == 0 ? -e.y : e.y,
                (i & 4) == 0 ? -e.z : e.z);
            result.Encapsulate(matrix.MultiplyPoint3x4(corner));
        }
        return result;
    }
}