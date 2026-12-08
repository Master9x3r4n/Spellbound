using UnityEngine;
using UnityEngine.Events;

public class GameEventListener : MonoBehaviour
{
    [SerializeField] private GameEvent Event;
    [SerializeField] private UnityEvent Response;

    private void OnEnable()
    {
        if (Event != null) Event.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (Event != null) Event.UnregisterListener(this);
    }
    
    public void OnEventRaised()
    {
        Response?.Invoke();
    }
}

public class GameEventListener<T> : MonoBehaviour
{
    [SerializeField] private GameEvent<T> Event;
    [SerializeField] private UnityEvent<T> Response;

    private void OnEnable()
    {
        if (Event != null) Event.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (Event != null) Event.UnregisterListener(this);
    }
    
    public void OnEventRaised(T value)
    {
        Response?.Invoke(value);
    }
    
    
}

