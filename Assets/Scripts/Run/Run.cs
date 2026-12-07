using System;
using Cinemachine;
using UnityEngine;

// One attempt from waking up to an ending. A new run starts without reloading the scene:
// the player goes back to bed, everything that implements IResettable goes back to its start state,
// then RunStarted lets flag-driven objects (an open hatch...) apply the ship's memory.
public class Run : MonoBehaviour
{
    public static Run Instance { get; private set; }

    // Raised at the start of every run, after the reset. Subscribe in OnEnable.
    public static event Action RunStarted;

    public float Elapsed { get; private set; }
    public bool IsRunning { get; private set; }
    public int RunNumber { get; private set; }
    public Vector3 BedPosition { get; private set; }

    private Transform _player;
    private Rigidbody2D _playerBody;

    private void Awake()
    {
        Instance = this;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        _player = player.transform;
        _playerBody = player.GetComponent<Rigidbody2D>();
        BedPosition = _player.position;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        Begin();
    }

    private void Update()
    {
        if (IsRunning) Elapsed += Time.deltaTime;
    }

    // An ending was reached: the clock stops and no other ending can start
    public void End()
    {
        IsRunning = false;
    }

    public void ResetRun()
    {
        Vector3 delta = BedPosition - _player.position;
        _player.position = BedPosition;
        _playerBody.position = BedPosition;
        _playerBody.linearVelocity = Vector2.zero;
        Physics2D.SyncTransforms();

        foreach (MonoBehaviour behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (behaviour is IResettable resettable) resettable.ResetForRun();
        }

        // Jump the camera to the bed instead of panning across the ship
        foreach (CinemachineVirtualCameraBase vcam in FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsSortMode.None))
        {
            vcam.OnTargetObjectWarped(_player, delta);
            vcam.PreviousStateIsValid = false;
        }

        Begin();
    }

    private void Begin()
    {
        Elapsed = 0f;
        IsRunning = true;
        RunNumber++;
        InputManager.Instance.IsMovable = true;
        RunStarted?.Invoke();
    }
}
