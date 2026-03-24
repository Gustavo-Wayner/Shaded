using UnityEngine;

public class InputHandler : MonoBehaviour
{
    protected GameInputHandler IP;   // no field initializer!

    protected virtual void Awake()
    {
        // OK here: MonoBehaviour is constructed already.
        IP = new GameInputHandler();
    }

    protected virtual void OnEnable()
    {
        IP?.Enable();            // enable whole asset or specific maps
        // IP?.sphere.Enable();
    }

    protected virtual void OnDisable()
    {
        IP?.Disable();
    }

    public virtual bool pickup() { return false; }
    public virtual bool next()   { return false; }
    public virtual bool drag() { return false; }
    public virtual bool pause() { return true; }
    public virtual void playerMovement(GameObject player) { }
}
