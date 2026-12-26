#region last data
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using Firebase.Database;
//using System;

//[Serializable]
//public class dataToSave
//{
//    public string userName;
//    public int currentCoins;
//}
//public class DataSaver : MonoBehaviour
//{
//    public dataToSave dataToSave;
//    public string userId;
//    DatabaseReference dbRef;

//    private void Awake()
//    {
//        dbRef = FirebaseDatabase.DefaultInstance.RootReference;
//    }

//    public void SaveDataFn()
//    {
//        // convert class into json first
//        string json = JsonUtility.ToJson(dataToSave);

//        //convert this file to firebase server input
//        dbRef.Child("users").Child(userId).SetRawJsonValueAsync(json);
//    }

//    public void LoadDataFn()
//    {
//        StartCoroutine(loadingData());
//    }

//    IEnumerator loadingData()
//    {
//        var serverData = dbRef.Child("users").Child(userId).GetValueAsync();
//        yield return new WaitUntil(predicate: ()=> serverData.IsCompleted);

//        print("process is completed of loading data ");

//        DataSnapshot snapshot = serverData.Result;
//        string jsonData = snapshot.GetRawJsonValue();

//        if(jsonData != null)
//        {
//            print("server data found");
//            dataToSave = JsonUtility.FromJson<dataToSave>(jsonData);
//        }
//        else
//        {
//            print("server data is not found");
//        }
//    }
//}

#endregion
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Firebase.Database;

[Serializable]
public class dataToSave
{
    public string userName;
    public int totalCoins;

}
public class DataSaver : MonoBehaviour
{
    public dataToSave dts;
    public string userId;
    DatabaseReference dbRef;

    //events
    public event Action OnPreviousLoginFound;
    public event Action OnPreviousLoginNotFound;

    private void Awake()
    {
        dbRef = FirebaseDatabase.DefaultInstance.RootReference;
    }

    public void SaveDataFn()
    {
        string json = JsonUtility.ToJson(dts);
        dbRef.Child("users").Child(userId).SetRawJsonValueAsync(json);
    }

    public void LoadDataFn()
    {
        StartCoroutine(LoadDataEnum());
    }

    IEnumerator LoadDataEnum()
    {
        var serverData = dbRef.Child("users").Child(userId).GetValueAsync();
        yield return new WaitUntil(predicate: () => serverData.IsCompleted);
        
        print("process is complete ");

        DataSnapshot snapshot = serverData.Result;
        string jsonData = snapshot.GetRawJsonValue();

        if (jsonData != null)
        {
            print("server data found");
            dts = JsonUtility.FromJson<dataToSave>(jsonData);
            OnPreviousLoginFound?.Invoke();
        }
        else
        {
            print("no data found");

            OnPreviousLoginNotFound?.Invoke();
        }

    }
}