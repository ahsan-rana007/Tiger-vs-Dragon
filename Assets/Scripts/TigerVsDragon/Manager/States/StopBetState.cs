using EasyUI.Toast;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopBetState : TDGameBaseState
{
    public override void EnterState(TDGameStateManager GameState)
    {
        if (GameState.IsServer && GameState.IsOwner)
        {
            Toast.Show("Stop betting", 2f);
            // Set the timer to initial value
            GameState.StateTimer.Value = GameState.BetStoppingTime;
        }

        if (GameState.IsClient)
        {
            Toast.Show("Stop betting", 2f);
        }
        GameState.ButtonsInteractibility(false);
    }

    public override void UpdateState(TDGameStateManager GameState)
    {
        if (GameState.IsServer && GameState.IsOwner)
        {
            if (GameState.StateTimer.Value > 0)
            {
                if (GameState.StateTimer.Value < 1f)
                {
                    GameState.SwitchState(GameState.WinnerAnnounce);
                    GameState.GameState.Value = 2;
                }
                GameState.StateTimer.Value -= Time.deltaTime;
                GameState.TimerValueUpdate(GameState.StateTimer.Value);
            }
        }

        if (GameState.IsClient)
        {
            if (GameState.GameState.Value == 2)
            {
                GameState.SwitchState(GameState.WinnerAnnounce);
            }
        }
        // after 3 seconds on web just change the state 
    }

    public override void OnCollisionEnter(TDGameStateManager GameState)
    {

    }
}
