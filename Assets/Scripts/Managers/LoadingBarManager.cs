using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingBarManager : MonoBehaviour
{
    [SerializeField] private float timerLoading;
    [SerializeField] private Slider loadingBarObject;
    [SerializeField] private Animator loadingAnimator;
    [SerializeField] private TMP_Text percentageLoaded;
    [SerializeField] private LevelLoader _levelLoader;

    private void Start()
    {
        StartCoroutine(loadingBar(timerLoading));
    }
    private void Update()
    {
        if(loadingBarObject.value <0.99)
        {
            int tempVal = (int)(loadingBarObject.value * 100f);
            percentageLoaded.text = tempVal.ToString() + " %";
        }
    }
    private IEnumerator loadingBar(float time)
    {
        loadingAnimator.SetFloat("Speed", (1f/time));        
        yield return new WaitForSeconds(time-1f);
        loadNextScene();
    }

    private void loadNextScene()
    {
        _levelLoader.LoadNextLevel(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
