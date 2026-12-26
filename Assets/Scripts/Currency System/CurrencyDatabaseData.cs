using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrencyDatabaseData : MonoBehaviour
{
    [SerializeField] private Text coinHolder;
    private void Start()
    {
        // coins storage in screen
        coinHolder.text = PlayerPrefsInGame.NormalCoinsPref.ToString();
    }
}
