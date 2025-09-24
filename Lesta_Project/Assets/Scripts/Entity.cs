using UnityEngine;

public class Entity : MonoBehaviour
{
    public int health { get; protected set; }

    public StateMachine stateMachine{  get; protected set; }
    protected virtual void Awake()
    {
        stateMachine = new StateMachine();
    }
}
