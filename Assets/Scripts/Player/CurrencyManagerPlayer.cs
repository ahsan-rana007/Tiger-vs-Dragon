using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CurrencyManagerPlayer : NetworkBehaviour
{
    [SerializeField] public float MinCoinsToPlay;
    [SerializeField] public float[] MinCoinsToPlayChipType;
    [SerializeField] private PositionReferences gameReferences;
    [SerializeField] private TDGameStateManager GameState;
    [SerializeField] private ChipsLauncher _chipsLauncher;
    public int EqualWinRate;


    [Header("Deciding Variables")]
    public float CasinoTableFee;

    public override void OnNetworkSpawn()
    {
        //init();
        //showCoins();
        //checkMinimumCoinsToPlay();
        //gameReferences.OnDummyCoinAdd += DummyCoinAdd;
    }    

    private void DummyCoinAdd(int obj)
    {
        gameReferences.TotalPlayerCoins += obj;
        showCoins();
    }

    public void init()
    {
        gameReferences = _chipsLauncher._positionReferences;
        gameReferences.TotalPlayerCoins = PlayerPrefsInGame.NormalCoinsPref;

        showCoins();
        checkMinimumCoinsToPlay();
        gameReferences.OnDummyCoinAdd += DummyCoinAdd;
    }

    public void showCoins()
    {
        gameReferences.TotalCoins.text = gameReferences.TotalPlayerCoins.ToString();
    }

    public void checkMinimumCoinsToPlay()
    {
        gameReferences.LessCoinsLock.SetActive(!CheckMinReq());
    }

    public void AmountDeduction(int chipType)
    {
        gameReferences.TotalPlayerCoins -= MinCoinsToPlayChipType[chipType];
        showCoins();
    }

    public void localBetVarValueSet(int chipType, int betType)
    {
        if (betType == 0)
        {
            //gameReferences.localDragonBet += MinCoinsToPlayChipType[chipType];
            gameReferences.NetDragonBet.Value += MinCoinsToPlayChipType[chipType];
        }
        if (betType == 1)
        {
            //gameReferences.localTigerBet += MinCoinsToPlayChipType[chipType];
            gameReferences.NetTigerBet.Value += MinCoinsToPlayChipType[chipType];
        }
        if (betType == 2)
        {
            //gameReferences.localEqualBet += MinCoinsToPlayChipType[chipType];
            gameReferences.NetEqualBet.Value += MinCoinsToPlayChipType[chipType];
        }
    }

    public void localBetVarReset()
    {
        //gameReferences.localDragonBet = 0;
        //gameReferences.localTigerBet = 0;
        //gameReferences.localEqualBet = 0;

        gameReferences.NetDragonBet.Value = 0;
        gameReferences.NetTigerBet.Value = 0;
        gameReferences.NetEqualBet.Value = 0;
        showCoins();
    }

    public float LocalBetVarDistribution(float winAmount, bool isEqualBetWon = false)
    {
        if (winAmount == 0) return 0;

        //win percentage decesion
        return winAmount + winAmountAfterTableFeeDeduction(winAmount, isEqualBetWon);
    }

    private float winAmountAfterTableFeeDeduction(float winAmount, bool isEqualBetWon = false)
    {
        float percentDeducted;
        if (isEqualBetWon)
        {
            percentDeducted = (CasinoTableFee * (winAmount * EqualWinRate)) / 100;
            return ((winAmount * EqualWinRate) - percentDeducted);
        }

        percentDeducted = (CasinoTableFee * winAmount) / 100;
        return (winAmount - percentDeducted);
    }

    public void ShowLocalVarValue()
    {
        //gameReferences.LocalDragonBets.text = gameReferences.localDragonBet.ToString();
        //gameReferences.LocalTigerBets.text = gameReferences.localTigerBet.ToString();
        //gameReferences.LocalEqualBets.text = gameReferences.localEqualBet.ToString();
        
        gameReferences.LocalDragonBets.text = gameReferences.NetDragonBet.Value.ToString();
        gameReferences.LocalTigerBets.text = gameReferences.NetTigerBet.Value.ToString();
        gameReferences.LocalEqualBets.text = gameReferences.NetEqualBet.Value.ToString();
    }

    public bool CheckMinReq()
    {
        if (gameReferences.TotalPlayerCoins >= MinCoinsToPlay)
        {
            return true;
        }
        return false;
    }

    public bool CheckMinReqChipType(int chipType)
    {
        if (gameReferences.TotalPlayerCoins >= MinCoinsToPlayChipType[chipType]) { return true; }
        return false;
    }
    

    public override void OnNetworkDespawn()
    {
        gameReferences.OnDummyCoinAdd -= DummyCoinAdd;
    }
}



