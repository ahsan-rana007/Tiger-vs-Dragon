using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PlayerPrefsInGame
{
    private enum prefsNames
    {
        userName,
        normalCoins
    }

    public static void defaultPrefsValues(string userName, int normalCoinsValue)
    {
        PlayerPrefs.SetString(prefsNames.userName.ToString(), userName);
        PlayerPrefs.SetInt(prefsNames.normalCoins.ToString(), normalCoinsValue);
    }

    public static string UserNamePref
    {
        get {return PlayerPrefs.GetString(prefsNames.userName.ToString()); }
        set { PlayerPrefs.SetString(prefsNames.userName.ToString(), value); }
    }

    public static int NormalCoinsPref
    {
        get { return PlayerPrefs.GetInt(prefsNames.normalCoins.ToString()); }
        set { PlayerPrefs.SetInt(prefsNames.normalCoins.ToString(), value); }
    }

}
