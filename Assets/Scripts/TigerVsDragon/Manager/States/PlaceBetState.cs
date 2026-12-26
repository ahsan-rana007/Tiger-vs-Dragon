using EasyUI.Toast;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;

public class PlaceBetState : TDGameBaseState
{
    public override void EnterState(TDGameStateManager GameState)
    {

        if (GameState.IsServer && GameState.IsOwner)
        {
            // Set the timer to initial value
            GameState.StateTimer.Value = GameState.BetPlacingTime;
            Toast.Show("start betting", 2f);
        }

        
        if (GameState.IsClient && GameState.IsOwner)
        {
            Toast.Show("start betting", 2f);
        }

        //checking if enough coins

        GameState.ButtonsInteractibility(GameState.CurrencyManager.CheckMinReq());
        GameState.CurrencyManager.checkMinimumCoinsToPlay();
    }

    public override void UpdateState(TDGameStateManager GameState)
    {        
        if (GameState.IsServer && GameState.IsOwner)
        {
            if (GameState.StateTimer.Value > 0)
            {
                if (GameState.StateTimer.Value < 1f)
                {
                    GameState.SwitchState(GameState.StopBet);
                    GameState.GameState.Value=1;
                }
                GameState.StateTimer.Value -= Time.deltaTime;
                GameState.TimerValueUpdate(GameState.StateTimer.Value);
            }
        }

        //GameState.JoiningClientsCards();

        if (GameState.IsClient)
        {           

            if (GameState.GameState.Value == 1)
            {
                GameState.SwitchState(GameState.StopBet);
            }
        }
        
        
    }

    public override void OnCollisionEnter(TDGameStateManager GameState)
    {

    }
}
