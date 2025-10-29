using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class HouseFetcher : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(GetHouses());
    }

    IEnumerator GetHouses() 
    {
        UnityWebRequest request = UnityWebRequest.Get("http://localhost:9000");
        yield return request.SendWebRequest();
        
        if (request.result == UnityWebRequest.Result.Success) 
        {
            Debug.Log("Response: " + request.downloadHandler.text);
            // parse json and update UI
        }
        else
        {
            Debug.LogError("Error: " + request.error);
        }
        
    }
}
