using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TDHostSingleton : MonoBehaviour
{
    private static TDHostSingleton instance;
    public TDHostGameManager GameManager { get; private set; }

    private MainMenuManager _mainMenuManager;

    public static TDHostSingleton Instance
    {
        get
        {
            if (instance != null) { return instance; }
            instance = FindObjectOfType<TDHostSingleton>();
            if (instance == null)
            {
                Debug.LogError("No TDHostSingleton found");
                return null;
            }

            return instance;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.activeSceneChanged += OnCurrentSceneChanged;
        GameManager.OnSceneChangeInvoked += SceneChangeLogic;
        GameManager.OnEnableInGameLoader += InGameLoaderManipulate;
    }


    public void CreateHost()
    {
        GameManager = new TDHostGameManager();
    }


    private void SceneChangeLogic()
    {
        _mainMenuManager.LevelLoaderObj.LoadNextLevelNet("Dragon vs Tiger", LoadSceneMode.Single);
    }

    private void OnCurrentSceneChanged(Scene oldScene, Scene newScene)
    {
        if (newScene.name == "MainMenu")
        {
            _mainMenuManager = FindObjectOfType<MainMenuManager>();
        }
    }

    private void InGameLoaderManipulate(bool obj)
    {
        _mainMenuManager.InGameLoader.SetActive(obj);
    }

    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= OnCurrentSceneChanged;
        GameManager.OnSceneChangeInvoked -= SceneChangeLogic;
        GameManager.OnEnableInGameLoader -= InGameLoaderManipulate;
    }
}
