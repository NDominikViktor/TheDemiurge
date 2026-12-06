using UnityEngine;

// Mentett beállítások (PlayerPrefs) és a játék köszönetnyilvánító szövege.
public static class GameSettings
{
    private const string SensitivityKey = "mouse_sensitivity";
    private const string GlitchKey = "reduce_glitch";
    private const string VolumeKey = "volume";

    private static bool loaded;
    private static float sensitivity = 1f;
    private static bool reduceGlitch;
    private static float volume = 1f;

    private static void EnsureLoaded()
    {
        if (loaded)
            return;

        loaded = true;
        sensitivity = PlayerPrefs.GetFloat(SensitivityKey, 1f);
        reduceGlitch = PlayerPrefs.GetInt(GlitchKey, 0) == 1;
        volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
    }

    // Az egér érzékenységének szorzója (1 = alap)
    public static float SensitivityScale
    {
        get { EnsureLoaded(); return sensitivity; }
        set { EnsureLoaded(); sensitivity = value; PlayerPrefs.SetFloat(SensitivityKey, value); }
    }

    // Ha igaz, a glitch és a villanás effektek jóval gyengébbek (fényérzékenyeknek)
    public static bool ReduceGlitch
    {
        get { EnsureLoaded(); return reduceGlitch; }
        set { EnsureLoaded(); reduceGlitch = value; PlayerPrefs.SetInt(GlitchKey, value ? 1 : 0); }
    }

    public static float Volume
    {
        get { EnsureLoaded(); return volume; }
        set { EnsureLoaded(); volume = value; PlayerPrefs.SetFloat(VolumeKey, value); }
    }

    public const string Credits =
        "CREDITS\n\n" +
        "3D models (poly.pizza)\n" +
        "Tree - Marc Solà\n" +
        "Bush - Jarlan Perez (CC BY 3.0)\n" +
        "Cabin, Key, Bell, Mirror - Poly by Google (CC BY 3.0)\n" +
        "Grave - Zsky\n" +
        "Farmer, Cube Crate - Quaternius (CC0)\n" +
        "Lantern - Kay Lousberg\n" +
        "Scroll - Faith Barnett\n\n" +
        "Sounds, textures and the PS2 shader were generated for this project.\n\n" +
        "A game by Novák Dominik Viktor";
}