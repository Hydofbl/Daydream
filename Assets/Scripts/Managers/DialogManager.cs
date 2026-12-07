using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogManager : MonoBehaviour, IResettable
{
    // public GameObject DialogCanvas;
    [SerializeField] private GameObject DialogUI;
    [SerializeField] private TMP_Text npcNameTextField;
    [SerializeField] private TMP_Text DialogTextField;

    [Header("Sounds")]
    [Tooltip("One of these plays at random for every new line")]
    [SerializeField] private AudioClip[] lineSounds;

    private DialogScriptableObject _dialog;

    private bool _dialogActive;

    private static DialogManager _instance;
    public static DialogManager Instance { get => _instance; }

    private void Start()
    {
        if(_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
        }

        _dialogActive = false;

        InputManager.Instance.OnPassButtonPressed += Instance_OnPassButtonPressed;
    }

    private void Instance_OnPassButtonPressed()
    {
        if (_dialogActive)
        {
            ShowNextLine();
        }
    }

    private void ShowNextLine()
    {
        // {INTERACT} in a line names the interact button of the device the player uses
        bool gamepad = InputManager.Instance != null && InputManager.Instance.UsingGamepad;
        DialogTextField.text = _dialog.GetNextLine().Replace("{INTERACT}", gamepad ? "X" : "E");

        // GetNextLine closes the dialog after the last line: no sound then
        if (_dialogActive && lineSounds.Length > 0)
        {
            AudioManager.PlaySfx(lineSounds[Random.Range(0, lineSounds.Length)]);
        }
    }

    public void StartDialog(DialogScriptableObject dialog)
    {
        InputManager.Instance.IsMovable = false;

        _dialog = dialog;

        npcNameTextField.text = _dialog.NPCName;
        ActivateDialogUI();

        ShowNextLine();
    }

    public void ActivateDialogUI()
    {
        DialogUI.SetActive(true);
        _dialogActive = true;

        AudioManager.SetMusicDucked(true);
    }

    // An ending or a new run closes a dialog that is still open
    public void CloseDialog()
    {
        if (_dialogActive) DeactivateDialogUI();
    }

    public void ResetForRun() => CloseDialog();

    public void DeactivateDialogUI()
    {
        DialogUI.SetActive(false);
        _dialogActive = false;

        AudioManager.SetMusicDucked(false);

        InputManager.Instance.IsMovable = true;
    }
}
