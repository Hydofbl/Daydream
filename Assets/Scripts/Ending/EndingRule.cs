using System;
using UnityEngine;

// One line of an ending trigger's rule table: "if the context matches, this ending".
// Empty conditions always match, so a rule with no conditions is the table's default branch.
[Serializable]
public class EndingRule
{
    [Tooltip("Only for the inspector list")]
    public string Label;

    [Tooltip("The player must carry this item (None: no item needed)")]
    public CollectibleItemTypes RequiresItem;

    [Tooltip("The run must be younger than this, in seconds (0: any time)")]
    public float BeforeSeconds;

    [Tooltip("The ship must remember this flag (empty: no flag needed)")]
    public string RequiresFlag;

    public EndingsScriptableObject Ending;
    [Tooltip("Played when the ending starts (door, teleport, explosion...)")]
    public AudioClip Sound;

    public bool Matches()
    {
        if (RequiresItem != CollectibleItemTypes.None &&
            (InventoryManager.Instance == null || !InventoryManager.Instance.Has(RequiresItem)))
            return false;

        if (BeforeSeconds > 0f && (Run.Instance == null || Run.Instance.Elapsed >= BeforeSeconds))
            return false;

        if (!string.IsNullOrEmpty(RequiresFlag) && !WorldFlags.Has(RequiresFlag))
            return false;

        return Ending != null;
    }

    // Rules are read from the top: the first one that matches wins
    public static EndingRule Resolve(EndingRule[] rules)
    {
        if (rules == null) return null;
        foreach (EndingRule rule in rules)
        {
            if (rule != null && rule.Matches()) return rule;
        }
        return null;
    }
}
