using UnityEngine;
using TMPro;
using System.Threading.Tasks;
using Firebase.Extensions;
using Firebase.Auth;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System;
public class AnonymousLogin : MonoBehaviour
{
    public GameObject loginBtn, SucessPopup;

    [SerializeField] private DataSaver dataSave; 
    [SerializeField] private DataUpdateOnDatabase _dataUpdateOnDatabase;
    [SerializeField] private LoginPanelManager _loginPanelManager;

    //events
    public event Action OnGuestLoginSuccessful;

    // vars
    private string _tempUserName;

    // properties
    public string TempUserName
    {
        get { return _tempUserName; }
    }


    public async void Login()
    {
        await AnonymousLoginBtn();
    }
    async Task AnonymousLoginBtn()
    {
        FirebaseAuth auth = FirebaseAuth.DefaultInstance;
        await auth.SignInAnonymouslyAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("SignInAnonymouslyAsync was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("SignInAnonymouslyAsync encountered an error: " + task.Exception);
                return;
            }
            
            print("Login Success");

            AuthResult result = task.Result;
            _tempUserName = "Guest" + UIDToSimpleInt(result.User.UserId);
            print("Guest name: " + result.User.DisplayName);
            print("Guest Id: " + result.User.UserId);
            print(_tempUserName);
            //can save user id in playerprefs
            GuestLoginSuccess(result.User.UserId);


            OnGuestLoginSuccessful?.Invoke();

        });

        //string userId = SystemInfo.deviceUniqueIdentifier;
        //Invoke(nameof(GuestLoginSuccess), 1f);
    }

    //check to see if the user has been registered before
    void checkPreviousLogin()
    {
        // check if user id still exists

    }


    // showing the data on screen
    void GuestLoginSuccess(string id)
    {
        //loginBtn.SetActive(false);
        //SucessPopup.SetActive(true);
        // login as guest
        _loginPanelManager.LoginAsGuestButton();
    }

    int UIDToSimpleInt(string uid, int maxValue = 10000000)
    {
        int hash = uid.GetHashCode(); // Not cryptographically secure
        return Math.Abs(hash % maxValue); // Keep in range
    }

    
}