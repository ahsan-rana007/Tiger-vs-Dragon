using EasyUI.Toast;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [SerializeField] private string UserName;
    private void Start()
    {
        if(IsOwner)
        {
            Toast.Show("Player is online", 0.5f);
        }
    }

    public override void OnNetworkSpawn()
    {
        UserName = PlayerPrefsInGame.UserNamePref;
    }

    public override void OnNetworkDespawn()
    {

    }
}
