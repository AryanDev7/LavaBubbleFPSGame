using System.Collections;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    // existing fields you likely have...
    public Transform PlayerTransform;
    public bool aiInitialized = false;

    [Tooltip("Tag of the player object")]
    public string playerTag = "Player";

    // How often to attempt auto-find (seconds)
    public float findPlayerInterval = 0.5f;

    private Coroutine findPlayerCoroutine;

    protected virtual void Awake()
    {
        // Attempt immediate find in case player is already active
        TryFindPlayer();

        // Subscribe so that if the game starts later we attempt init
        GameManager.OnGameStart += OnGameStartHandler;
    }

    protected virtual void OnEnable()
    {
        // If player not found yet, start coroutine
        if (PlayerTransform == null)
        {
            findPlayerCoroutine = StartCoroutine(FindPlayerRoutine());
        }
    }

    protected virtual void OnDisable()
    {
        if (findPlayerCoroutine != null)
        {
            StopCoroutine(findPlayerCoroutine);
            findPlayerCoroutine = null;
        }
    }

    protected virtual void OnDestroy()
    {
        GameManager.OnGameStart -= OnGameStartHandler;
    }

    private void OnGameStartHandler()
    {
        // Game just started — attempt to find the player and initialize AI
        TryFindPlayer();
        TryInitializeAI();
    }

    private IEnumerator FindPlayerRoutine()
    {
        while (PlayerTransform == null)
        {
            TryFindPlayer();
            yield return new WaitForSeconds(findPlayerInterval);
        }
        // found — initialize
        TryInitializeAI();
    }

    protected void TryFindPlayer()
    {
        if (PlayerTransform != null) return;
        var go = GameObject.FindWithTag(playerTag);
        if (go != null) PlayerTransform = go.transform;
    }

    protected virtual void TryInitializeAI()
    {
        if (aiInitialized) return;
        if (PlayerTransform == null) return;

        // put any initialization that depends on player here
        aiInitialized = true;

        // example: your state machine startup code might go here
        // e.g. stateMachine?.StartMachine();
    }

    // Example guard for state machines / states: use this at the beginning of any per-frame AI tick
    protected bool IsGamePlaying()
    {
        return GameManager.Instance == null || GameManager.Instance.State == GameState.Playing;
    }
}
