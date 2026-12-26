using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class TDGameStateManager : NetworkBehaviour
{
    // reference to abstract class
    TDGameBaseState currentState;

    //instances of all the states
    public PlaceBetState PlacingBet = new PlaceBetState();
    public StopBetState StopBet = new StopBetState();
    public WinnerDeclareState WinnerAnnounce = new WinnerDeclareState();
    public FreeTimeState FreeTime = new FreeTimeState();
    public ulong CurrentClientId;


    // game related references
    [HideInInspector]public NetworkVariable<float> StateTimer = new NetworkVariable<float>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    [HideInInspector]public NetworkVariable<int> GameState = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    [HideInInspector]public NetworkVariable<int> DragonCardNumber = new NetworkVariable<int>(-1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    [HideInInspector]public NetworkVariable<int> TigerCardNumber = new NetworkVariable<int>(-1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    [HideInInspector]public NetworkVariable<int> DragonCardColour = new NetworkVariable<int>(-1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    [HideInInspector]public NetworkVariable<int> TigerCardColour = new NetworkVariable<int>(-1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);


    public Text timerText;public int BetPlacingTime;
    public int BetStoppingTime;
    public int AnnounceWinnerTime;
    public int TimeFree;
    public int TotalTime;
    public float DelayTimeCardShow;

    // classes references
    public CardsShuffle CardsShuffleTemp;
    public CurrencyManagerPlayer CurrencyManager;
    public ChipsLauncher _chipsLauncher;
    public PositionReferences positionreference;


    public override void OnNetworkSpawn()
    {
        //positionreference = _chipsLauncher._positionReferences;
        //CardsShuffleTemp = positionreference.CardShuffleData;
        //CurrentClientId = OwnerClientId;
        //if (_chipsLauncher != null)
        //{
        //    timerText = _chipsLauncher._positionReferences.Timer;
        //}
        //StateTimer.OnValueChanged += OnTimerChanged;
        //GameState.OnValueChanged += OnStateChanged;
        //// Manually update UI once (for late joiners who missed change event)
        //TimerValueUpdate(StateTimer.Value);
    }


    public void init()
    {
        positionreference = _chipsLauncher._positionReferences;
        CardsShuffleTemp = positionreference.CardShuffleData;
        CurrentClientId = OwnerClientId;
        if (_chipsLauncher != null)
        {
            timerText = _chipsLauncher._positionReferences.Timer;
        }
        StateTimer.OnValueChanged += OnTimerChanged;
        GameState.OnValueChanged += OnStateChanged;
        // Manually update UI once (for late joiners who missed change event)
        TimerValueUpdate(StateTimer.Value);
    }

    private void Start()
    {
        currentState = PlacingBet;
        currentState.EnterState(this);
    }

    private void Update()
    {
        currentState.UpdateState(this);
    }

    public void SwitchState(TDGameBaseState abstractState)
    {
        currentState = abstractState;
        abstractState.EnterState(this);
    }

    public void ButtonsInteractibility(bool interactability)
    {
        _chipsLauncher._positionReferences.DragonButtonPos.GetComponent<Button>().interactable = interactability;
        _chipsLauncher._positionReferences.TigerButtonPos.GetComponent<Button>().interactable = interactability;
        _chipsLauncher._positionReferences.EqualButtonPos.GetComponent<Button>().interactable = interactability;
    }


    public void TimerValueUpdate(float value)
    {
        if (timerText != null)
            timerText.text = ((int)value).ToString();
    }   

    private void OnTimerChanged(float previousValue, float newValue)
    {
        TimerValueUpdate(newValue);
    }

    private void OnStateChanged(int previousValue, int newValue)
    {
        if(IsClient)
        {
            Debug.Log(newValue);
        }
    }

    private void CoinDisabling()
    {
        int size = _chipsLauncher._positionReferences.SpawnPosition.childCount;
        for(int i=0; i<size; i++)
        {
            float targetDelay = i * _chipsLauncher._positionReferences.SpawnPosition.GetChild(i).GetComponent<ChipsMovement>().AnimationDelay;
            _chipsLauncher._positionReferences.SpawnPosition.GetChild(i).GetComponent<ChipsMovement>().AnimateChipBack(targetDelay);
        }
    }

    private IEnumerator CoinMoveIEnum()
    {
        yield return new WaitForSeconds(1f);
        CoinDisabling();
    }

    
    public void ResetBetValueNet()
    {
        positionreference.TotalDragonBetLocal = 0;
        positionreference.TotalTigerBetLocal = 0;
        positionreference.TotalEqualBetLocal = 0;

        ShowUpdatedResultTotalBet(positionreference.TotalDragonBets, positionreference.TotalDragonBetLocal);
        ShowUpdatedResultTotalBet(positionreference.TotalTigerBets, positionreference.TotalTigerBetLocal);
        ShowUpdatedResultTotalBet(positionreference.TotalEqualBets, positionreference.TotalEqualBetLocal);
    }

    public void ShowUpdatedResultTotalBet(Text TotalBetLocalType, float TotalBetLocalValue)
    {
        TotalBetLocalType.text = TotalBetLocalValue.ToString();
    }

    #region card shuffle functions

    public void ShowCards(int[] Cards, int[] colourType)
    {
        CardsShuffleTemp.ShowFairCardShuffle(Cards, colourType);
    }

    public void CardReset()
    {
        CardsShuffleTemp.ResetCardFront();
        DragonCardNumber.Value = -1;
        DragonCardColour.Value = -1;
        TigerCardNumber.Value = -1;
        TigerCardColour.Value = -1;

    }

    public void CardShowServer()
    {
        //testing code
        DragonCardNumber.Value = UnityEngine.Random.Range(1, 14);
        TigerCardNumber.Value = UnityEngine.Random.Range(1, 14);
        DragonCardColour.Value = UnityEngine.Random.Range(0, 4);
        TigerCardColour.Value = UnityEngine.Random.Range(0, 4);

        int[] tempNumber = { DragonCardNumber.Value, TigerCardNumber.Value };
        int[] tempColour = { DragonCardColour.Value, TigerCardColour.Value };
        ShowCards(tempNumber, tempColour);
        StartCoroutine(WinShow(tempNumber[0], tempNumber[1], DelayTimeCardShow));
        StartCoroutine(CoinMoveIEnum());
    }

    public void JoiningClientsCards()
    {
        int[] tempNumber = { DragonCardNumber.Value, TigerCardNumber.Value };
        int[] tempColour = { DragonCardColour.Value, TigerCardColour.Value };
        ShowCards(tempNumber, tempColour);
        StartCoroutine(WinShow(tempNumber[0], tempNumber[1], DelayTimeCardShow));
        StartCoroutine(CoinMoveIEnum());
    }

    public IEnumerator WinShow(int dragonSize, int tigerSize, float duration)
    {
        yield return new WaitForSeconds(duration);
        if (dragonSize == tigerSize)
        {
            _chipsLauncher._positionReferences.EqualWinPanel.SetActive(true);
        }
        if (dragonSize > tigerSize)
        {
            _chipsLauncher._positionReferences.DragonWinPanel.SetActive(true);
        }
        if (dragonSize < tigerSize)
        {
            _chipsLauncher._positionReferences.TigerWinPanel.SetActive(true);
        }
    }

    #endregion
   

    public IEnumerator WinnerAmountDecide()
    {
        yield return new WaitForSeconds(DelayTimeCardShow);
        if(DragonCardNumber.Value == TigerCardNumber.Value)
        {
            positionreference.TotalPlayerCoins += (CurrencyManager.LocalBetVarDistribution(positionreference.NetEqualBet.Value, true));
            CurrencyManager.ShowLocalVarValue();
        }
        if (DragonCardNumber.Value > TigerCardNumber.Value)
        {
            positionreference.TotalPlayerCoins += (CurrencyManager.LocalBetVarDistribution(positionreference.NetDragonBet.Value));
            CurrencyManager.ShowLocalVarValue();
        }
        if (DragonCardNumber.Value < TigerCardNumber.Value)
        {
            positionreference.TotalPlayerCoins += (CurrencyManager.LocalBetVarDistribution(positionreference.NetTigerBet.Value));
            CurrencyManager.ShowLocalVarValue();
        }
    }

    public override void OnNetworkDespawn()
    {
        StateTimer.OnValueChanged -= OnTimerChanged;
        GameState.OnValueChanged -= OnStateChanged;
    }

}
