using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class ApplicationController : MonoBehaviour
{
    [SerializeField] private TDClientSingleton clientPrefab;
    [SerializeField] public TDHostSingleton hostPrefab;
    private async void Start()
    {
        DontDestroyOnLoad(gameObject);

        await LaunchInMode(SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null);
    }

    private async Task LaunchInMode(bool isDedicatedServer)
    {
        if(isDedicatedServer)
        {

        }
        else
        {
            // spawn host singleton
            TDHostSingleton hostSingleton = Instantiate(hostPrefab);
            hostSingleton.CreateHost();

            // spawn client singleton
            TDClientSingleton clientSingleton = Instantiate(clientPrefab);
            /*bool isAuthenticated = */await clientSingleton.CreateClient();

            // go to main menu 
        }
    }
}
