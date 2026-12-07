using UnityEngine;

public struct AttackContext
{
    public Transform caster;
    public Transform muzzle;
    public Camera aimCamera;
    public MonoBehaviour coroutineRunner; 
}