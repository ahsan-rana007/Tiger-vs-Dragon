using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TDClientSingleton : MonoBehaviour
{
    private static TDClientSingleton instance;
    public TDClientGameManager gameManager;
    private MainMenuManager _mainMenuManager;


    public static TDClientSingleton Instance
    {
        get 
        {
            if (instance != null) { return instance; }
            instance = FindObjectOfType<TDClientSingleton>();
            if(instance == null) 
            {
                Debug.LogError("No TDClientSingleton found");
                return null; 
            }
            
            return instance;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        gameManager.OnErrorRecieved += ErrorReceived;
        gameManager.OnSceneChanged += SceneChangingLogic;
        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    public async Task<bool> CreateClient()
    {
        gameManager = new TDClientGameManager();
        return await gameManager.InitAsync();
    }








    private void OnSceneChanged(Scene arg0, Scene arg1)
    {
        if(arg1.name == "MainMenu")
        {
            _mainMenuManager = FindObjectOfType<MainMenuManager>();
        }
    }

    private void ErrorReceived()
    {
        _mainMenuManager.InGameLoader.SetActive(false);
    }

    private void SceneChangingLogic()
    {
        _mainMenuManager.LevelLoaderObj.LoadNextLevelClient("Dragon vs Tiger", LoadSceneMode.Single);
    }


    private void OnDestroy()
    {
        gameManager.OnErrorRecieved -= ErrorReceived;
        gameManager.OnSceneChanged -= SceneChangingLogic;
        SceneManager.activeSceneChanged -= OnSceneChanged;
    }
}
