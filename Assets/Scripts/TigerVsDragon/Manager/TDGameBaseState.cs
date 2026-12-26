
using UnityEngine;

public abstract class TDGameBaseState 
{
    public abstract void EnterState(TDGameStateManager GameState);

    public abstract void UpdateState(TDGameStateManager GameState);

    public abstract void OnCollisionEnter(TDGameStateManager GameState);
}
