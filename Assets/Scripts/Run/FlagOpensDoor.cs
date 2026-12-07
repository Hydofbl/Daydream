using UnityEngine;

// Opens this door at the start of every run once the ship remembers the flag
// (e.g. the hatch stays open after "Slimy Situation").
[RequireComponent(typeof(UseItemInteraction))]
public class FlagOpensDoor : MonoBehaviour
{
    [SerializeField] private string flag = "hatch_open";

    private void OnEnable() => Run.RunStarted += Apply;
    private void OnDisable() => Run.RunStarted -= Apply;

    private void Apply()
    {
        if (WorldFlags.Has(flag)) GetComponent<UseItemInteraction>().OpenInstantly();
    }
}
