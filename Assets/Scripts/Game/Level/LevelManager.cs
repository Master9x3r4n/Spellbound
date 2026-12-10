using System.Collections;
using UnityEngine;

public enum LevelState
{
    Intermission,
    AwaitingPlayerEntry,
    CombatActive,
    LevelCleared,
    RunComplete
}

// shout out to my "friend" for making this code while i study csopesy finals
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Configuration")]
    [SerializeField] private LevelSequenceSO levelSequence;
    [SerializeField] private PlayerStatsSO playerStats;
    [SerializeField] private SpellsDataSO spellsData;
    [SerializeField] private InventoryDataSO inventoryData;

    [Header("Components")]
    [SerializeField] private LevelLoader levelLoader;
    [SerializeField] private BreakRoomController breakRoomA;
    [SerializeField] private BreakRoomController breakRoomB;

    private LevelState _currentState = LevelState.Intermission;
    private int _currentLevelIndex = 0;
    private bool _isCurrentRoomA = true;
    private float _intermissionTimer;
    private LevelRoom _activeRoom;

    public LevelState CurrentState => _currentState;
    public float IntermissionTimeRemaining => Mathf.Max(0f, _intermissionTimer);

    private BreakRoomController CurrentSourceBreakRoom => _isCurrentRoomA ? breakRoomA : breakRoomB;
    private BreakRoomController CurrentDestinationBreakRoom => _isCurrentRoomA ? breakRoomB : breakRoomA;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ResetRunData();
        SubscribeBreakRooms();
        StartCoroutine(StartIntermissionRoutine());
    }

    private void OnDestroy()
    {
        UnsubscribeBreakRooms();
    }

    private void ResetRunData()
    {
        if (playerStats != null)
            playerStats.ResetAll();
        
        if (inventoryData != null)
            inventoryData.ClearInventory();
        
        if (spellsData != null && levelSequence != null)
        {
            spellsData.ResetLoadout(
                levelSequence.DefaultPrimarySpell,
                levelSequence.DefaultSecondarySpell,
                levelSequence.DefaultPassive1,
                levelSequence.DefaultPassive2
            );
        }

        _currentLevelIndex = 0;
        _isCurrentRoomA = true;
        
        breakRoomA.CloseDoor();
        breakRoomB.CloseDoor();
    }

    private void SubscribeBreakRooms()
    {
        if (breakRoomA != null) breakRoomA.OnPlayerEntered += HandlePlayerEnteredBreakRoom;
        if (breakRoomB != null) breakRoomB.OnPlayerEntered += HandlePlayerEnteredBreakRoom;
    }

    private void UnsubscribeBreakRooms()
    {
        if (breakRoomA != null) breakRoomA.OnPlayerEntered -= HandlePlayerEnteredBreakRoom;
        if (breakRoomB != null) breakRoomB.OnPlayerEntered -= HandlePlayerEnteredBreakRoom;
    }

    // State 1
    private IEnumerator StartIntermissionRoutine()
    {
        _currentState = LevelState.Intermission;
        
        CurrentSourceBreakRoom.CloseDoor();
        CurrentDestinationBreakRoom.CloseDoor();
        
        levelLoader.CleanupCurrentLevel();
        
        if (_currentLevelIndex >= levelSequence.LevelPrefabs.Count)
        {
            TriggerRunComplete();
            yield break;
        }
        
        LevelRoom prefabToSpawn = levelSequence.LevelPrefabs[_currentLevelIndex];
        _activeRoom = levelLoader.SpawnLevel(prefabToSpawn, CurrentSourceBreakRoom.DoorwaySocket);

        _activeRoom.OnPlayerEnteredRoom += HandlePlayerEnteredCombatArea;
        _activeRoom.OnAllEnemiesDefeated += HandleAllEnemiesDefeated;
        
        _intermissionTimer = levelSequence.IntermissionDuration;
        while (_intermissionTimer > 0f)
        {
            _intermissionTimer -= Time.deltaTime;
            yield return null;
        }

        // state 2
        _currentState = LevelState.AwaitingPlayerEntry;
        CurrentSourceBreakRoom.OpenDoor();
    }

    // state 3
    private void HandlePlayerEnteredCombatArea()
    {
        if (_currentState != LevelState.AwaitingPlayerEntry) return;

        _currentState = LevelState.CombatActive;
        _activeRoom.OnPlayerEnteredRoom -= HandlePlayerEnteredCombatArea;
        
        CurrentSourceBreakRoom.CloseDoor();
        
        playerStats.FullHealAndRestoreDefense();
        
        _activeRoom.ActivateCombat();
    }

    // state 4
    private void HandleAllEnemiesDefeated()
    {
        if (_currentState != LevelState.CombatActive) return;

        _currentState = LevelState.LevelCleared;
        _activeRoom.OnAllEnemiesDefeated -= HandleAllEnemiesDefeated;

        // unlock and open destination break room door
        CurrentDestinationBreakRoom.OpenDoor();
    }

    private void HandlePlayerEnteredBreakRoom(BreakRoomController enteredRoom)
    {
        // only accept entry into the destination break room when the level has been cleared
        if (_currentState != LevelState.LevelCleared) return;
        if (enteredRoom != CurrentDestinationBreakRoom) return;
        
        CurrentDestinationBreakRoom.CloseDoor();
        _currentLevelIndex++;
        _isCurrentRoomA = !_isCurrentRoomA;
        
        StartCoroutine(StartIntermissionRoutine());
    }

    // state 5
    private void TriggerRunComplete()
    {
        _currentState = LevelState.RunComplete;
        Debug.Log("[LevelManager] Run Completed! Transitioning to Victory Scene.");

        if (levelSequence.VictoryScene != null && SceneController.Instance != null)
        {
            SceneController.Instance.LoadCustomScene(levelSequence.VictoryScene);
        }
    }
}