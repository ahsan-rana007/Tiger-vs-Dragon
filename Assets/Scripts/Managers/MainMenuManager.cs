using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private InputField joinCodeField;
    public GameObject InGameLoader;
    public LevelLoader LevelLoaderObj;

    [Header("Selection BUtton References")]
    [SerializeField] private int _numberOfButtons;
    [SerializeField] private GameObject[] _selectedButtonReferences;
    [SerializeField] private GameObject[] _notSelectedButtonReferences;
    [SerializeField] private GameObject[] _gamesTypeReferences;
    private void Start()
    {
        _numberOfButtons = _selectedButtonReferences.Length;
    }
    // called on button
    public async void HostButtonDragonVsTiger()
    {
        await TDHostSingleton.Instance.GameManager.StartHostAsync();
    }

    // called on button
    public async void ClientButtonDragonVsTiger()
    {
        await TDClientSingleton.Instance.gameManager.StartClientAsync(joinCodeField.text);
    }

    public void SetButtonsActiveAccordingToReference(int activeButtonIndex)
    {
        for(int i= 0; i<_numberOfButtons; i++)
        {
            _selectedButtonReferences[i].SetActive(false);
            _notSelectedButtonReferences[i].SetActive(true);
            _gamesTypeReferences[i].SetActive(false);
        }

        _selectedButtonReferences[activeButtonIndex].SetActive(true);
        _notSelectedButtonReferences[activeButtonIndex].SetActive(false);
        _gamesTypeReferences[activeButtonIndex].SetActive(true);
    }


}
