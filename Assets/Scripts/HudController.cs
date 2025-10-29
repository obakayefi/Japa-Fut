using UnityEngine;
using UnityEngine.UIElements;

public class HudController : MonoBehaviour
{
    public static HudController Instance { get; set; }
    
    public PlayerController playerController;
    private Button _jumpButton;
    private Button _dashButton;
    private Button _slideButton;
    private Label _scoreLabel;
    private int _score;  

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        _jumpButton = root.Q<Button>("jumpButton");
        _slideButton = root.Q<Button>("slideButton");
        _dashButton = root.Q<Button>("dashButton");
        _scoreLabel = root.Q<Label>("scoreLabel");
        UpdateScoreText();

        // JUMP button setup
        if (_jumpButton != null)
        {
            _jumpButton.clicked += OnJumpPressed;
        }
        else
        {
            Debug.LogError("jumpButton is null");
        }

        // DASH button setup
        if (_dashButton != null)
        {
            _dashButton.clicked += OnDashPressed;
        }
        else
        {
            Debug.LogError("dashButton is null");
        }

        // SLIDE button setup
        if (_slideButton != null)
        {
            Debug.Log("slide button pressed");
            _slideButton.clicked += OnSlidePressed;
        }
        else
        {
            
            Debug.LogError("slideButton is null");
        }
    }

    private void AddScore() 
    {
        GameManager.Instance.AddScore();
    }

    private void UpdateScoreText()
    {
        // AddScore();
        _scoreLabel.text = $"{GameManager.Instance.currentScore}ms";
    }

    private void OnDashPressed()
    {
        Debug.Log("Dash button pressed");
        playerController.Dash();
    }

    private void OnSlidePressed()
    {
        if (playerController != null)
        {
            playerController.Slide();
        }
        else
        {
            Debug.LogError("playerController is null");
        }
    }

    private void OnJumpPressed()
    {
        Debug.Log("jump button pressed");
        if (playerController != null)
            playerController.Jump();
        else 
            Debug.LogWarning("PlayerController is null");
    }
    
    
}
