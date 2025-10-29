using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; set; }
    [SerializeField]
    private float splashDuration = 5f;

    public int currentScore = 0;
    public bool isGameOver = false;
    public Label scoreLabel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene("GameplayScene");
    }

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "SplashScene")
        {
            StartCoroutine(TransitionToLogin());
        }
    }

    IEnumerator TransitionToLogin()
    {
        yield return new WaitForSeconds(splashDuration);
        SceneManager.LoadScene("DemoLoginScene");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "GameplayScene")
        {
            var uiDocument = FindFirstObjectByType<UIDocument>();
            if (uiDocument != null)
            {
                var root = uiDocument.rootVisualElement;
                scoreLabel = root.Q<Label>("scoreLabel");
                UpdateScoreUI();
            }
        }
    }

    public void AddScore()
    {
        currentScore += 1;
        UpdateScoreUI();
    }

    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreUI();
    }

    public void TriggerGameOver()
    {
        isGameOver = true;
        StartCoroutine(LoadGameOverScene());
    }

    private IEnumerator LoadGameOverScene()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("GameOver");
    }

    public void UpdateScoreUI()
    {
        if (scoreLabel != null)
        {
            scoreLabel.text = "Score: " + currentScore;
        }
    }
}
