using System;
using System.Collections;
using UnityEngine;

public class BreakRoomController : MonoBehaviour
{
    [Header("Sockets & Alignment")]
    [Tooltip("Anchor point where Level Prefab doorways will snap to.")]
    [SerializeField] private Transform doorwaySocket;

    [Header("Door Visuals & Movement")]
    [SerializeField] private Transform doorMesh;
    [SerializeField] private Vector3 doorClosedLocalPos;
    [SerializeField] private Vector3 doorOpenOffset = new Vector3(0f, 4f, 0f);
    [SerializeField] private float doorMoveDuration = 1.0f;
    [SerializeField] private Animator optionalDoorAnimator;

    [Header("Interior Detection")]
    [Tooltip("RoomTrigger component on the interior trigger.")]
    [SerializeField] private RoomTrigger interiorTrigger;

    public Transform DoorwaySocket => doorwaySocket != null ? doorwaySocket : transform;
    public event Action<BreakRoomController> OnPlayerEntered;

    private Coroutine _doorCoroutine;
    private bool _isOpen;

    private void Awake()
    {
        if (doorMesh != null)
        {
            doorClosedLocalPos = doorMesh.localPosition;
        }
    }

    private void OnEnable()
    {
        if (interiorTrigger != null)
            interiorTrigger.OnPlayerEntered += HandlePlayerEnteredInterior;
    }

    private void OnDisable()
    {
        if (interiorTrigger != null)
            interiorTrigger.OnPlayerEntered -= HandlePlayerEnteredInterior;
    }

    private void HandlePlayerEnteredInterior()
    {
        OnPlayerEntered?.Invoke(this);
    }

    public void OpenDoor()
    {
        if (_isOpen) return;
        _isOpen = true;

        if (optionalDoorAnimator != null)
        {
            optionalDoorAnimator.SetBool("IsOpen", true);
            return;
        }

        if (doorMesh != null)
        {
            StartDoorMovement(doorClosedLocalPos + doorOpenOffset);
        }
    }

    public void CloseDoor()
    {
        if (!_isOpen) return;
        _isOpen = false;

        if (optionalDoorAnimator != null)
        {
            optionalDoorAnimator.SetBool("IsOpen", false);
            return;
        }

        if (doorMesh != null)
        {
            StartDoorMovement(doorClosedLocalPos);
        }
    }

    private void StartDoorMovement(Vector3 targetLocalPos)
    {
        if (_doorCoroutine != null)
            StopCoroutine(_doorCoroutine);

        _doorCoroutine = StartCoroutine(MoveDoorRoutine(targetLocalPos));
    }

    private IEnumerator MoveDoorRoutine(Vector3 targetLocalPos)
    {
        Vector3 startPos = doorMesh.localPosition;
        float elapsed = 0f;

        while (elapsed < doorMoveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / doorMoveDuration);
            doorMesh.localPosition = Vector3.Lerp(startPos, targetLocalPos, t);
            yield return null;
        }

        doorMesh.localPosition = targetLocalPos;
        _doorCoroutine = null;
    }
}