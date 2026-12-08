using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "VoidGameEvent", menuName = "Game Events/Void Events")]
public class GameEvent : ScriptableObject
{
    private List<GameEventListener> _listeners = new List<GameEventListener>();

    public void Raise()
    {
        for (int j = _listeners.Count - 1; j >= 0; j--)
        {
            _listeners[j].OnEventRaised();
        }
    }
    
    public void RegisterListener(GameEventListener listener)
    {
        if (!_listeners.Contains(listener))
            _listeners.Add(listener);
    }

    public void UnregisterListener(GameEventListener listener)
    {
        if (_listeners.Contains(listener))
            _listeners.Remove(listener);
    }
}

public abstract class GameEvent<T> : ScriptableObject
{
    private List<GameEventListener<T>> _listeners = new List<GameEventListener<T>>();

    public void Raise(T value)
    {
        for (int j = _listeners.Count - 1; j >= 0; j--)
        {
            _listeners[j].OnEventRaised(value);
        }
    }
    
    public void RegisterListener(GameEventListener<T> listener)
    {
        if (!_listeners.Contains(listener))
            _listeners.Add(listener);
    }

    public void UnregisterListener(GameEventListener<T> listener)
    {
        if (_listeners.Contains(listener))
            _listeners.Remove(listener);
    }
}

