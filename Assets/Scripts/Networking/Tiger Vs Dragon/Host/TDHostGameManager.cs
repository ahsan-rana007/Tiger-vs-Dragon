using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine.SceneManagement;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using UnityEngine.Rendering;

public class TDHostGameManager
{
    private Allocation _allocation;

    private string _joinCode;

    private string _lobbyId;

    private const int _maxConnections = 20;

    public const string _sceneName = "Dragon vs Tiger";

    public event Action OnSceneChangeInvoked;

    public event Action<bool> OnEnableInGameLoader;


    public async Task StartHostAsync()
    {
        OnEnableInGameLoader?.Invoke(true);
        try
        {
            _allocation =await Relay.Instance.CreateAllocationAsync(_maxConnections);
        }
        catch(Exception e)
        {
            OnEnableInGameLoader?.Invoke(false);
            Debug.Log(e);
            return;
        }


        try
        {
            _joinCode = await Relay.Instance.GetJoinCodeAsync(_allocation.AllocationId);
            Debug.Log(_joinCode);
        }
        catch (Exception e)
        {
            OnEnableInGameLoader?.Invoke(false);
            Debug.Log(e);
            return;
        }


        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        RelayServerData relayServerData = new RelayServerData(_allocation, "dtls");
        transport.SetRelayServerData(relayServerData);

        //creating lobby
        try
        {
            CreateLobbyOptions lobbyOptions = new CreateLobbyOptions();
            lobbyOptions.IsPrivate = false;
            lobbyOptions.Data = new Dictionary<string, DataObject>
            {
                {
                    "JoinCode", new DataObject(
                        visibility: DataObject.VisibilityOptions.Member, 
                        value: _joinCode
                        )
                }
            };
            Lobby lobby =await Lobbies.Instance.CreateLobbyAsync(
                " dummy ", _maxConnections, lobbyOptions);
            _lobbyId = lobby.Id;

            TDHostSingleton.Instance.StartCoroutine(HeartBeatLobby(15));

        }
        catch(LobbyServiceException e)
        {
            OnEnableInGameLoader?.Invoke(false);
            Debug.Log(e);
            return;
        }

        NetworkManager.Singleton.StartHost();

        //here scene change is invoked
        OnSceneChangeInvoked?.Invoke();
    }

    private IEnumerator HeartBeatLobby(float waitTimeSeconds)
    {
        WaitForSecondsRealtime wait = new WaitForSecondsRealtime(waitTimeSeconds);
        while (true)
        {
            Lobbies.Instance.SendHeartbeatPingAsync(_lobbyId);
            yield return wait;
        }
    }


}
