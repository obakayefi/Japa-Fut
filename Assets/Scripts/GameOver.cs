using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameOver : MonoBehaviour
{
    private Label _lastRunLabel;
    private Button _restartButton;

    void OnEnable()
    {
        var uiDocument =  GameObject.Find("UIDocument").GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        
        _lastRunLabel = root.Q<Label>("lastRun");
        
        if (GameManager.Instance != null)
        {
            _lastRunLabel.text = $"{GameManager.Instance.currentScore}m";
        }
        
        _restartButton = root.Q<Button>("restartButton");
        if (_restartButton != null)
        {
            _restartButton.clicked += RestartGame;
        }
        else
        {
            Debug.LogError("Could not load Restart Button");
        }
    }

    private void RestartGame()
    {
        Debug.Log("Clicked on Restart");
        GameManager.Instance.ResetScore();
        GameManager.Instance.isGameOver = false;
        SceneManager.LoadScene("GameplayScene");
    }
}
