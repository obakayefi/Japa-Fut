using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class LoginController : MonoBehaviour
{
    private Button loginButton;

    private TextField emailInput;
    
    void OnEnable () 
    {
        var uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null) 
        {
            Debug.LogError("UIDocument is null");
            return;
        }
        
        var root = uiDocument.rootVisualElement;
        root.pickingMode = PickingMode.Position;
        
        loginButton = root.Q<Button>("loginButton");
        emailInput = root.Q<TextField>("emailInput");
        emailInput.pickingMode = PickingMode.Position;  
        // emailInput.Focus();
        
        if (loginButton == null)
        {
            //Debug.LogError("Login button not found in UXML. Check name attribute");
        }
        else
        {
            Debug.Log($"Login button found!{loginButton.pickingMode}");
            Debug.Log($"Root:{root.pickingMode} - Button:{loginButton.pickingMode} - Email:{emailInput.pickingMode}");
            loginButton.clicked += OnLoginClicked;
        }
    }

    public void OnLoginClicked()
    {
        Debug.Log("OnLoginClicked");
        // string email = emailInput.value;
        //
        // if (string.IsNullOrEmpty(email))
        // {
        //     Debug.Log("Email can't be empty");
        //     return;
        // }
        //     
        // // Debug.Log($"Logging in...");
        // Debug.Log($"Logging in with {email}");
        // // TODO: Replace with AuthManager Call
        SceneManager.LoadScene("LobbyScene");
    }
}
