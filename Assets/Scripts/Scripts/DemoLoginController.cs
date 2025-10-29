using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Scripts
{
    public class DemoLoginController : MonoBehaviour
    {
        private TextField nameInput;
        private TextField emailInput;
        private Button demoLoginButton;
        private Label statusLabel;

        private string baseUrl = "https://japa-be-rwsm.onrender.com/api/v1/demo/user/create";

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            // Match the element names from your DemoLogin.uxml exactly
            nameInput = root.Q<TextField>("nameInput");
            emailInput = root.Q<TextField>("emailInput");
            demoLoginButton = root.Q<Button>("demoLoginButton");

            // Optional: dynamically add a Label for feedback if none exists in the UXML
            statusLabel = new Label();
            statusLabel.style.color = new StyleColor(Color.white);
            root.Add(statusLabel);
            
            if (demoLoginButton == null)
            {
                Debug.LogError("Demo Login button not found in UXML. Check name attribute");
            }
            else
            {
                Debug.Log($"Demo Login button found!");
                //Debug.Log($"Root:{root.pickingMode} - Button:{loginButton.pickingMode} - Email:{emailInput.pickingMode}");
                demoLoginButton.clicked += OnDemoLoginButtonClicked;
            }
        }

        public void OnDemoLoginButtonClicked()
        {
            string fullName = nameInput.text;
            string email = emailInput.text;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email))
            {
                statusLabel.text = "Please enter both name and email.";
                return;
            }
            
            Debug.Log($"Fullname: {fullName} \nEmail: {email}");

            StartCoroutine(SendLoginRequest(fullName, email));
        }

        private IEnumerator SendLoginRequest(string fullName, string email)
        {
            // Convert to JSON
            string jsonData = JsonUtility.ToJson(new DemoUserData(fullName, email));

            // Build POST request
            UnityWebRequest request = new UnityWebRequest(baseUrl, "POST");
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Login successful: " + request.downloadHandler.text);

                // If backend returns token, parse it
                TokenResponse tokenResponse = JsonUtility.FromJson<TokenResponse>(request.downloadHandler.text);

                if (tokenResponse != null && !string.IsNullOrEmpty(tokenResponse.token))
                {
                    PlayerPrefs.SetString("demoAuthToken", tokenResponse.token);
                    PlayerPrefs.Save();
                    statusLabel.text = "Login successful!";
                }
                else
                {
                    statusLabel.text = "Login response did not include a token.";
                }

                SceneManager.LoadScene("GameplayScene");
            }
            else
            {
                Debug.LogError("Login failed: " + request.error);
                statusLabel.text = "Login failed: " + request.error;
            }
        }
    }

    [System.Serializable]
    public class TokenResponse
    {
        public string token;
    }

    [System.Serializable]
    public class DemoUserData
    {
        public string fullName;
        public string email;

        public DemoUserData(string fullName, string email)
        {
            this.fullName = fullName;
            this.email = email;
        }
    }
}