using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public Animator transtion;
    public float transitionTime = 1f;

    public void LoadNextLevel(int LevelIndex)
    {
        StartCoroutine(LoadLevel(LevelIndex));
    }

    public IEnumerator LoadLevel(int LevelIndex)
    {
        transtion.SetTrigger("Start");

        yield return new WaitForSeconds(transitionTime);    

        SceneManager.LoadScene(LevelIndex);
    }



    // for host manager
    public void LoadNextLevelNet(string sceneName, LoadSceneMode _loadSceneMode)
    {
        StartCoroutine(LoadLevelNet(sceneName, _loadSceneMode));
    }

    public IEnumerator LoadLevelNet(string sceneName, LoadSceneMode _loadSceneMode)
    {
        transtion.SetTrigger("Start");

        yield return new WaitForSeconds(transitionTime);

        NetworkManager.Singleton.SceneManager.LoadScene(sceneName, _loadSceneMode);
    }


    // for client manager
    public void LoadNextLevelClient(string sceneName, LoadSceneMode _loadSceneMode)
    {
        StartCoroutine(LoadLevelClient(sceneName, _loadSceneMode));
    }

    public IEnumerator LoadLevelClient(string sceneName, LoadSceneMode _loadSceneMode)
    {
        transtion.SetTrigger("Start");

        yield return new WaitForSeconds(transitionTime);

        NetworkManager.Singleton.StartClient();
    }
}
