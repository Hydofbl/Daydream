using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NPCInteraction : MonoBehaviour, IInteractables, IResettable
{
    // public Dialog Dialog;
    // public Dialog FinalDialog; -> Could be inside the Dialog class
    [SerializeField] private DialogScriptableObject dialog;

    [Header("Optional ending")]
    [Tooltip("Interacting starts this ending. If an item is set, only while the player carries it (it is used up); otherwise the dialog plays.")]
    [SerializeField] private EndingsScriptableObject ending;
    [SerializeField] private CollectibleItemTypes endingItem;
    [SerializeField] private AudioClip endingSound;

    private bool EndingReady =>
        ending != null && (endingItem == CollectibleItemTypes.None || InventoryManager.Instance.Has(endingItem));

    // The line index lives in the shared dialog asset, which can stay loaded between games
    private void Start()
    {
        if (dialog != null) dialog.LineIndex = 0;
    }

    // A new run starts every conversation from its first line again
    public void ResetForRun()
    {
        if (dialog != null) dialog.LineIndex = 0;
    }

    public bool CanInteract()
    {
        return dialog != null || EndingReady;
    }

    public void Interact()
    {
        if (EndingReady)
        {
            InventoryManager.Instance.Consume(endingItem);
            EndingManager.Instance.Trigger(ending, endingSound);
            return;
        }

        DialogManager.Instance.StartDialog(dialog);
    }
}
