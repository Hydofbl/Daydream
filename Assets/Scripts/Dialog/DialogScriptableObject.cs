using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Dialog Object", menuName = "Dialog")]
public class DialogScriptableObject : ScriptableObject
{
    public string NPCName;

    [SerializeField]
    [TextArea]
    private List<string> DialogLines;

    public int LineIndex = 0;

    private void OnEnable()
    {
        LineIndex = 0;
    }

    public string GetNextLine()
    {
        if (LineIndex < DialogLines.Count)
        {
            return DialogLines[LineIndex++];
        }

        // Dialog finished: close it. Next talk repeats the last line (empty dialog: closes at once).
        LineIndex = Mathf.Max(0, DialogLines.Count - 1);
        DialogManager.Instance.DeactivateDialogUI();
        return string.Empty;
    }

    public string GetNPCName()
    {
        return NPCName;
    }
}
