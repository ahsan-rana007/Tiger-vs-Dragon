using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoginPanelManager : MonoBehaviour
{

    [SerializeField] public LevelLoader _levelLoader;


    public void LoginButton()
    {
        loadNextScene();
    }

    public void LoginAsGuestButton()
    {
        loadNextScene();
    }

    public void loadNextScene()
    {
        _levelLoader.LoadNextLevel(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
