using System.Collections;
using System.Collections.Generic;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.UI;

public class TDLobbyItem : MonoBehaviour
{
    [SerializeField] private Text _totalLobbyPlayers;

    private LobbyList _lobbyList;
    private Lobby _lobby;

    public void Init(LobbyList lobbyList,Lobby lobby)
    {
        _lobbyList = lobbyList;
        _lobby = lobby;
        _totalLobbyPlayers.text = lobby.Players.Count.ToString();
    }

    public void Join(GameObject inGameLoading)
    {
        _lobbyList.JoinAsync(_lobby);
        // activate the loading panel here
        _lobbyList.MainMenuManagerObj.InGameLoader.SetActive(true);
    }
}
