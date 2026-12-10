using UnityEngine;

// shout out to my "friend" for making this code while i study csopesy finals
public class LevelLoader : MonoBehaviour
{
    [Header("Alignment Settings")]
    [SerializeField] private bool faceSocketsTowardsEachOther = true;

    private LevelRoom _currentRoom;

    public LevelRoom CurrentRoom => _currentRoom;

    public LevelRoom SpawnLevel(LevelRoom prefab, Transform sourceDoorwaySocket)
    {
        if (prefab == null)
        {
            Debug.LogError("[LevelLoader] Cannot spawn null level prefab!");
            return null;
        }

        // 1. Instantiate level prefab
        _currentRoom = Instantiate(prefab);

        // 2. Align EntranceSocket with the Source DoorwaySocket
        AlignRoomToSocket(_currentRoom, sourceDoorwaySocket);

        // 3. Bake NavMesh at runtime
        if (_currentRoom.NavMeshSurface != null)
        {
            _currentRoom.NavMeshSurface.BuildNavMesh();
        }
        else
        {
            Debug.LogWarning("[LevelLoader] NavMeshSurface missing on spawned LevelRoom!", _currentRoom);
        }

        return _currentRoom;
    }

    private void AlignRoomToSocket(LevelRoom room, Transform targetDoorway)
    {
        Transform entrance = room.EntranceSocket;
        Transform root = room.transform;
        
        Quaternion socketOffset = faceSocketsTowardsEachOther 
            ? Quaternion.Euler(0f, 180f, 0f) 
            : Quaternion.identity;

        // Calculate root rotation
        Quaternion targetRotation = (targetDoorway.rotation * socketOffset) * Quaternion.Inverse(entrance.localRotation);
        root.rotation = targetRotation;

        // Calculate root position
        Vector3 targetPosition = targetDoorway.position - (root.rotation * entrance.localPosition);
        root.position = targetPosition;
    }

    public void CleanupCurrentLevel()
    {
        Collectible[] looseCollectibles = Object.FindObjectsByType<Collectible>();
        foreach (Collectible collectible in looseCollectibles)
        {
            if (collectible != null)
            {
                Destroy(collectible.gameObject);
            }
        }
        
        if (_currentRoom != null)
        {
            Destroy(_currentRoom.gameObject);
            _currentRoom = null;
        }
    }
}