/**************************************************************
* This script is attached to to the Game Manager
* Its purpose is to track how long the player has survived
*
* [Lav Popov]
* [12/9/2026] v1.0
**************************************************************/
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{ 
    [SerializeField] private UIDocument uiDocument;
    private Button restartButton;
    private bool restartReady;
    private float elapsedTime = 0f;
    public static bool gameOver;
    private float score = 0;
    public float scoreMultiplier = 10f;
    private Label scoreText;
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = uiDocument.rootVisualElement.Q<Label>("scoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;
        gameOver = false;
    }

    // Update is called once per frame
    void Update()
    {
        Scorekeeper();
    }
   
   private void Scorekeeper()
   {
        Debug.Log(gameOver);
        if(!gameOver)
        {
            elapsedTime += Time.deltaTime;
            score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
            scoreText.text = "Score: " + score;
        }
        else
        {
            RestartGame();
        }

   }
   private void RestartGame()
    {
        if(!restartReady)
        {    
            AudioSource audioSource;
            audioSource = GetComponent<AudioSource>();
            audioSource.Play();
            restartButton.style.display = DisplayStyle.Flex;
            restartReady = true;
        }



    }
    private void ReloadScene()
    {
        gameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
