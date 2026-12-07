using UnityEngine;

// Things the ship remembers between runs ("hatch_open"...). Endings set them through their Unlocks list.
// Prototype storage: one PlayerPrefs key per flag. The design doc plans a JSON save file later.
public static class WorldFlags
{
    private const string Prefix = "flag_";

    public static bool Has(string flag)
    {
        return !string.IsNullOrEmpty(flag) && PlayerPrefs.GetInt(Prefix + flag, 0) == 1;
    }

    public static void Set(string flag)
    {
        if (string.IsNullOrEmpty(flag) || Has(flag)) return;
        PlayerPrefs.SetInt(Prefix + flag, 1);
        PlayerPrefs.Save();
    }

    public static void Clear(string flag)
    {
        PlayerPrefs.DeleteKey(Prefix + flag);
        PlayerPrefs.Save();
    }
}
