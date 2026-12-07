using UnityEngine;

// "Five More Minutes": the player never leaves the bed for the first seconds of a run.
public class StayInBed : MonoBehaviour
{
    [SerializeField] private float seconds = 20f;
    [Tooltip("Moving farther than this from the bed counts as getting up")]
    [SerializeField] private float radius = 0.75f;
    [SerializeField] private EndingsScriptableObject ending;
    [SerializeField] private AudioClip sound;

    private Transform _player;
    private bool _gotUp;

    private void OnEnable() => Run.RunStarted += OnRunStarted;
    private void OnDisable() => Run.RunStarted -= OnRunStarted;

    private void OnRunStarted() => _gotUp = false;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        Run run = Run.Instance;
        if (run == null || !run.IsRunning || _gotUp) return;

        if (Vector2.Distance(_player.position, run.BedPosition) > radius)
        {
            _gotUp = true;
        }
        else if (run.Elapsed >= seconds)
        {
            EndingManager.Instance.Trigger(ending, sound);
        }
    }
}
