using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class HouseSelection : MonoBehaviour
{
    private UIDocument uiDoc;

    private void OnEnable()
    {
        uiDoc = GetComponent<UIDocument>();
        var root = uiDoc.rootVisualElement;

        string[] houses = { "enugu", "lagos", "abuja", "benin" };

        foreach (var house in houses)
        {
            var button = root.Q<Button>($"enter-{house}");
            if (button != null)
            {
                button.clicked += () => OnHouseSelected(house);
            }
            else
            {
                Debug.LogWarning($"Button for {house} does not exist");
            }
        }
    }

    private void OnHouseSelected(string houseName)
    {
        Debug.Log($"House clicked for: {houseName}");
        LoadRoomSelectionScene(houseName);
        // StartCoroutine(FetchHouseData(houseName));
    }

    private void LoadRoomSelectionScene(string houseName)
    {
        HouseDataStore.LastSelectedHouse = houseName;
        // HouseDataStore.LastHouseResponse = json;
                
        // Load the next scene
        SceneManager.LoadScene("RoomSelectionScene");
    }

    // ReSharper disable Unity.PerformanceAnalysis
    // private IEnumerator FetchHouseData(string houseName)
    // {
        // string url = $"http://localhost:8080/api/houses/{houseName}";
        // using (UnityWebRequest request = UnityWebRequest.Get(url))
        // {
            // yield return request.SendWebRequest();

            // if (request.result == UnityWebRequest.Result.Success)
            // if (houseName != null)
            // {
            //     // string json = request.downloadHandler.text;
            //     // Debug.Log($"Received data for {houseName} ::=>  Data {json}");
            //     
            //     // Store data for room selection scene
            //     HouseDataStore.LastSelectedHouse = houseName;
            //     // HouseDataStore.LastHouseResponse = json;
            //     
            //     // Load the next scene
            //     SceneManager.LoadScene("RoomSelectionScene");
            // }
            // else
            // {
            //     Debug.LogError($"Error fetching house data");
            // }
        // }
    // }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
