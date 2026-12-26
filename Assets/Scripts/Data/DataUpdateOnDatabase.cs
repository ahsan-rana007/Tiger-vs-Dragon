using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataUpdateOnDatabase : MonoBehaviour
{
    //references
    [SerializeField] private AnonymousLogin _anonymousLogin;
    [SerializeField] private DataSaver _dataSaver;

    private string _deviceID;

    private void OnEnable()
    {
        _anonymousLogin.OnGuestLoginSuccessful += guestUserDataPopulation;
        _deviceID = SystemInfo.deviceUniqueIdentifier;
    }

    void guestUserDataPopulation()
    {
        _dataSaver.dts.userName = _anonymousLogin.TempUserName;
        _dataSaver.dts.totalCoins = 100;
        _dataSaver.userId = _deviceID;
        dataSaving();
    }

    void dataSaving()
    {
        _dataSaver.SaveDataFn();
        Debug.Log("data has been saved");

        // saving prefs values
        PlayerPrefsInGame.UserNamePref = _dataSaver.dts.userName;
        PlayerPrefsInGame.NormalCoinsPref = _dataSaver.dts.totalCoins;
    }

    private void OnDisable()
    {
        _anonymousLogin.OnGuestLoginSuccessful -= guestUserDataPopulation;
    }
}
