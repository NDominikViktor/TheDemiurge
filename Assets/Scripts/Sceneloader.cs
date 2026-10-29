using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Trigger zóna: ha a játékos belép, a világ elromlik, és betöltõdik a megadott jelenet.
[RequireComponent(typeof(Collider))]
public class SceneLoader : MonoBehaviour
{
    public string sceneName = "Village";

    [Header("Fall-through effect")]
    public bool fallThrough = true;   // a világ elveszíti az ütközéseit, a játékos zuhan
    public float glitchDuration = 1.8f;
    public float fallTime = 2.2f;     // mennyi ideig zuhan a betöltés elõtt

    [Header("Without fall-through")]
    public float delay = 1.2f;

    private bool triggered;

    void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
            return;

        triggered = true;
        StartCoroutine(LoadRoutine(player));
    }

    IEnumerator LoadRoutine(PlayerController player)
    {
        if (GlitchEffect.Instance != null)
            GlitchEffect.Instance.Trigger(fallThrough ? glitchDuration : 0.8f);

        if (fallThrough)
        {
            // Zuhanás közben ne rakja vissza a játékost a kezdõpontra
            player.respawnEnabled = false;
            DisableAllColliders();
            yield return new WaitForSeconds(fallTime);
        }
        else
        {
            if (SwapEffect.Instance != null)
                SwapEffect.Instance.Flash(1f);
            yield return new WaitForSeconds(delay);
        }

        SceneManager.LoadScene(sceneName);
    }

    // Minden ütközés kikapcsol, kivéve a játékosét és ezt a zónát
    void DisableAllColliders()
    {
        foreach (Collider c in FindObjectsByType<Collider>(FindObjectsSortMode.None))
        {
            if (c.GetComponentInParent<PlayerController>() != null)
                continue;
            if (c.gameObject == gameObject)
                continue;

            c.enabled = false;
        }
    }
}