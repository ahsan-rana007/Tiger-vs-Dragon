using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public class TDClientGameManager
{
    private JoinAllocation _joinAllocaiton;

    public event Action OnErrorRecieved;

    public event Action OnSceneChanged;

    public async Task<bool> InitAsync()
    {
        await UnityServices.InitializeAsync();

        // authenticate player
        AuthState authState = await AuthenticationWrapper.DoAuth();

        if(authState == AuthState.Authenticated)
        {
            return true;
        }
        return false;
    }


    public async Task StartClientAsync(string joinCode)
    {
        try
        {
            _joinAllocaiton = await Relay.Instance.JoinAllocationAsync(joinCode);
        }
        catch(Exception e)
        {
            OnErrorRecieved?.Invoke();
            UnityEngine.Debug.Log(e);
            return;
        }

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        RelayServerData relayServerData = new RelayServerData(_joinAllocaiton, "dtls");
        transport.SetRelayServerData(relayServerData);

        OnSceneChanged?.Invoke();
        //NetworkManager.Singleton.StartClient();
    }

}
