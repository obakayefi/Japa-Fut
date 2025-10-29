using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LobbyController : MonoBehaviour
{
    private UIDocument uiDoc;

    private void OnEnable()
    {
         uiDoc = GetComponent<UIDocument>();
         var root = uiDoc.rootVisualElement;
         
         var browseHouseButton =  root.Q<Button>("browse-houses");

         browseHouseButton.clicked += LoadHouseSelectionScene;
    }

    private void LoadHouseSelectionScene()
    {
        SceneManager.LoadScene("HouseSelectionScene");
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
