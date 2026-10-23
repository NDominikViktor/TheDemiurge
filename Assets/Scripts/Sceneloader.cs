using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Trigger zóna: ha a játékos belép, villanás és glitch után betölti a megadott jelenetet.
[RequireComponent(typeof(Collider))]
public class SceneLoader : MonoBehaviour
{
    public string sceneName = "Village";
    public float delay = 1.2f;

    private bool triggered;

    void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        // Csak a játékos indítja el
        if (other.GetComponent<PlayerController>() == null)
            return;

        triggered = true;
        StartCoroutine(LoadRoutine());
    }

    IEnumerator LoadRoutine()
    {
        if (SwapEffect.Instance != null)
            SwapEffect.Instance.Flash(1f);
        if (GlitchEffect.Instance != null)
            GlitchEffect.Instance.Trigger(0.8f);

        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }
}