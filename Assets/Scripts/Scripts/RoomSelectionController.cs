using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UIElements;


public class RoomSelectionController : MonoBehaviour
{
    private Label _roomHeader;
    private VisualElement _roomsContainer;

    void OnEnable()
    {
        var uiDoc = GetComponent<UIDocument>();
        if (uiDoc == null)
        {
            Debug.LogError("No UIDocument found");
            return;
        }
        
        var root = uiDoc.rootVisualElement;
        _roomHeader = root.Q<Label>("room-header");
        _roomsContainer = root.Q<ScrollView>("rooms-container");

        if (_roomHeader == null)
        {
            Debug.LogError("No room header found");
            return;
        }

        string houseName = HouseDataStore.LastSelectedHouse;

        if (!string.IsNullOrEmpty(houseName))
        {
            string formatted = char.ToUpper(houseName[0]) + houseName.Substring(1);
            _roomHeader.text = $"{formatted} Rooms";
        }
        else
        {
            _roomHeader.text = "No room selected";
        }
        
        Debug.Log($"Room title set to {_roomHeader}");

        StartCoroutine(FetchRooms(houseName.ToLower()));
    }

    IEnumerator FetchRooms(string houseName)
    {
        Debug.Log($"house being fetched: {houseName}");
        string url = $"http://localhost:5000/api/v1/states/68f4a37ab8b8a181e3ba221d";
        Debug.Log($"Fetching rooms from {url}");
        
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Failed to load rooms: {request.error}");
            yield break;
        }

        var json = request.downloadHandler.text;
        StateResponse data = null;
        try
        {
            data = JsonUtility.FromJson<StateResponse>(json);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Deserialization threw an exception: {ex.Message}");
        }

        if (data == null)
        {
            Debug.LogError("data is NULL — JsonUtility couldn’t parse the JSON.");
            yield break;
        }

        if (data.areas == null)
        {
            Debug.LogError("data.areas is NULL — JSON field mismatch or casing issue.");
            yield break;
        }

        Debug.Log($"Loaded {data.areas.Count} areas for {data.name}");
        RenderRooms(data.areas);
    }

    void RenderRooms(List<Area> rooms)
    {
        _roomsContainer.Clear();

        foreach (var room in  rooms)
        {
            var box = new VisualElement();
            box.style.width = 300;
            box.style.height = 200;
            box.style.marginRight = 20;
            box.style.marginBottom = 20;
            box.style.backgroundImage = new StyleBackground(Resources.Load<Texture2D>("Backgrounds/Blur"));
            box.style.justifyContent = Justify.Center;
            box.style.alignItems = Align.Center;
            box.style.flexDirection = FlexDirection.Column;

            var priceLabel = new Label($"{room.entryCost:N0}");
            priceLabel.style.fontSize = 24;
            priceLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            priceLabel.style.color = Color.white;
            priceLabel.style.unityTextAlign = TextAnchor.MiddleCenter;

            var button = new Button();
            button.text = $"Join {room.name}";
            button.style.backgroundColor = new Color(0, 0, 0, 0);
            button.style.color = Color.white;
            button.style.unityFontStyleAndWeight = FontStyle.Bold;
            button.style.backgroundImage = new StyleBackground(Resources.Load<Texture2D>("Backgrounds/button-bg"));
            button.clicked += () => OnRoomSelected(room);
        }
    }

    void OnRoomSelected(Area area)
    {
        Debug.Log($"Selected {area.name}");
        HouseDataStore.LastSelectedHouse = area.name;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log($"Last House: {HouseDataStore.LastSelectedHouse}");
    }
    
    [System.Serializable]
    public class Area
    {
        public string _id;
        public string stateId;
        public string description;
        public string name;
        public int entryCost;
        public int currentPlayers;
        public bool isLocked;
        public string createdAt;
        public string updatedAt;
        public int __v;
    }

    [System.Serializable]
    public class StateResponse
    {
        public string _id;
        public string name;
        public List<Area> areas;
        public string createdAt;
        public int __v;
    }


    // [Serializable]
    // public class StateResponse
    // {
    //     public string _id;
    //     public string name;
    //     public Area[] areas;
    // }
    
    // Update is called once per frame
    // [System.Serializable]
    // public class Room
    // {
    //     public string _id;
    //     public string name { get; set; }
    //     public int price { get; set; }
    //     public string description { get; set; }
    // }
    //
    // public class HouseResponse
    // {
    //     public string name { get; set; }
    //     public List<Room> areas { get; set; }
    // }
}
