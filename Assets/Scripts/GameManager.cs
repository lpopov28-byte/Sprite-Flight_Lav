/**************************************************************
* This script is attached to to the Game Manager
* Its purpose is to track how long the player has survived
*
* [Lav Popov]
* [12/9/2026] v1.0
**************************************************************/
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{ 
    private float elapsedTime = 0f;
    public static bool gameOver;
    private int score = 0;
    public float scoreMultiplier = 10f;
    private Label scoreText;
    [SerializeField] private UIDocument uiDocument;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = uiDocument.rootVisualElement.Q<Label>("scoreLabel");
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
   }
}
