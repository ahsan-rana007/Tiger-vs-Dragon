using EasyUI.Toast;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinnerDeclareState : TDGameBaseState
{
    public override void EnterState(TDGameStateManager GameState)
    {

        if (GameState.IsServer && GameState.IsOwner)
        {
            Toast.Show("Winner Declared", 2f);
            // Set the timer to initial value
            GameState.StateTimer.Value = GameState.AnnounceWinnerTime;

            //testing off
            GameState.CardShowServer();
        }


        if (GameState.IsClient)
        {
            Toast.Show("Winner Declared", 2f);
            // before resetting the value to zero , we have to save the values here 
            // here the betting decesion will be made, won or lose currency system will be decided here as well

            //TestingOff
            GameState.StartCoroutine(GameState.WinnerAmountDecide());
        }


        GameState.JoiningClientsCards();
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
                    GameState.SwitchState(GameState.FreeTime);
                    GameState.GameState.Value =3;
                }
                GameState.StateTimer.Value -= Time.deltaTime;
                GameState.TimerValueUpdate(GameState.StateTimer.Value);
            }
        }

        if (GameState.IsClient)
        {
            if (GameState.GameState.Value == 3)
            {
                GameState.SwitchState(GameState.FreeTime);
            }
        }

    }

    public override void OnCollisionEnter(TDGameStateManager GameState)
    {

    }
}
