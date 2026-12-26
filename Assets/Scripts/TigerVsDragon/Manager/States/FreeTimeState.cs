using EasyUI.Toast;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;

public class FreeTimeState : TDGameBaseState
{   
    public override void EnterState(TDGameStateManager GameState)
    {
        if (GameState.IsServer && GameState.IsOwner)
        {
            Toast.Show("Free time", 2f);
            GameState.CardReset();
            // Set the timer to initial value
            GameState.StateTimer.Value = GameState.TimeFree;
        }

        if(GameState.IsClient)
        {
            //testing
            Toast.Show("Free time", 2f);
            GameState.CurrencyManager.localBetVarReset();
            GameState.CurrencyManager.ShowLocalVarValue();
        }
        GameState.ButtonsInteractibility(false);
        GameState.CardsShuffleTemp.ResetCardFront();
        GameState.ResetBetValueNet();

    }


    public override void UpdateState(TDGameStateManager GameState)
    {
        if (GameState.IsServer && GameState.IsOwner)
        {
            if (GameState.StateTimer.Value > 0)
            {
                if (GameState.StateTimer.Value < 1f)
                {
                    GameState.SwitchState(GameState.PlacingBet);
                    GameState.GameState.Value = 0;
                }
                GameState.StateTimer.Value -= Time.deltaTime;
                GameState.TimerValueUpdate(GameState.StateTimer.Value);
            }
        }

        if (GameState.IsClient)
        {
            if (GameState.GameState.Value == 0)
            {
                GameState.SwitchState(GameState.PlacingBet);
            }
        }
    }

    public override void OnCollisionEnter(TDGameStateManager GameState)
    {

    }
}
