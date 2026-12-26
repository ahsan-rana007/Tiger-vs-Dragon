using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PositionReferences : MonoBehaviour
{
    [Header("Positions")]
    public Transform SpawnPosition;
    public  Transform reusableTransform;

    [Header("Buttons")]
    public Transform DragonButtonPos;
    public Transform TigerButtonPos;
    public Transform EqualButtonPos;

    [Header("References")]
    public int DragonBtnRef;
    public int TigerBtnRef;
    public int EqualBtnRef;
    public Text Timer;
    public CardsShuffle CardShuffleData;
    public GameObject LessCoinsLock;
    public Text TotalCoins;
    public Text TotalDragonBets;
    public Text TotalTigerBets;
    public Text TotalEqualBets;
    public Text LocalDragonBets;
    public Text LocalTigerBets;
    public Text LocalEqualBets;
    public GameObject DragonWinPanel;
    public GameObject TigerWinPanel;
    public GameObject EqualWinPanel;
    public float TotalTigerBetLocal;
    public float TotalDragonBetLocal;
    public float TotalEqualBetLocal;
    public float TotalPlayerCoins;
    public GameObject ChipsSelectionRestriction;
    public GameObject SettingsPanel;
    public LevelLoader LevelLoaderObj;

    [SerializeField] public float localDragonBet;
    [SerializeField] public float localTigerBet;
    [SerializeField] public float localEqualBet;

    [HideInInspector] public NetworkVariable<float> NetDragonBet = new NetworkVariable<float>(0,NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner); 
    [HideInInspector] public NetworkVariable<float> NetTigerBet = new NetworkVariable<float>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner); 
    [HideInInspector] public NetworkVariable<float> NetEqualBet = new NetworkVariable<float>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner); 


    [Header("Variables")]
    public int ChipType;

    [Header("Networked Variable")]
    public NetworkVariable<int> BetType = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);


    [Range(0f, 0.5f)]
    public float paddingPercent = 0.2f; // 20% padding from all sides

    public event Action<int, int> OnDragonButtonPressed;
    public event Action<int, int> OnTigerButtonPressed;
    public event Action<int, int> OnEqualButtonPressed;

    //dummy 
    public event Action<int> OnDummyCoinAdd;
    public event Action OnLeaveButtonPressed;

    public void DragonButtonPressed()
    {
        OnDragonButtonPressed?.Invoke(DragonBtnRef, ChipType);
    }

    public void TigerButtonPressed()
    {
        OnTigerButtonPressed?.Invoke(TigerBtnRef, ChipType);
    }

    public void EqualButtonPressed()
    {
        OnEqualButtonPressed?.Invoke(EqualBtnRef, ChipType);
    }

    public void ChipTypeSelection(int type)
    {
        ChipType = type;
    }

    public void dummyCoinsAddition()
    {
        OnDummyCoinAdd?.Invoke(100);
    }

    public void OpenSettingsPanel()
    {
        SettingsPanel.GetComponent<SettingsPanelManipulatino>().EnableSettingsPanel();
    }

    public void DisableSettingPanel()
    {
        SettingsPanel.GetComponent<SettingsPanelManipulatino>().DisableSettingsPanel();
    }

    public void LeaveGame()
    {
        OnLeaveButtonPressed?.Invoke();
        LevelLoaderObj.LoadNextLevel(2);
    }

    
    
}
