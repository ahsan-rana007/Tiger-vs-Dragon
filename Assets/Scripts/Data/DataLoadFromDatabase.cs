using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataLoadFromDatabase : MonoBehaviour
{
    [SerializeField] private DataSaver _dataSaver;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private LoginPanelManager _loginPanelManager;
    private string _deviceID;
    
    
    private void OnEnable()
    {        
        onStartFn();
        _dataSaver.OnPreviousLoginFound += loginFound;
        _dataSaver.OnPreviousLoginNotFound += loginNotFound;
    }

    private void loginFound()
    {        
        // saving prefs values
        PlayerPrefsInGame.UserNamePref = _dataSaver.dts.userName;
        PlayerPrefsInGame.NormalCoinsPref = _dataSaver.dts.totalCoins;
        _loadingPanel.SetActive(true);
        // directly load the next scene if the login has been found

        //add delay
        StartCoroutine(DelayedSceneTranstion());

    }

    private IEnumerator DelayedSceneTranstion()
    {
        yield return new WaitForSeconds(1f);
        _loginPanelManager._levelLoader.LoadNextLevel(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void loginNotFound()
    {
        _loadingPanel.SetActive(false);
    }

    private void onStartFn()
    {
        _deviceID = SystemInfo.deviceUniqueIdentifier;
        _dataSaver.userId = _deviceID;

        // check if the device is connected to the internet first
        if (Application.internetReachability == NetworkReachability.NotReachable) { return; }
        _dataSaver.LoadDataFn();
    }

    private void OnDisable()
    {
        _dataSaver.OnPreviousLoginFound -= loginFound;
        _dataSaver.OnPreviousLoginNotFound -= loginNotFound;
    }
}
