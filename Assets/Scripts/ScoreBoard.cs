using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreBoard : MonoBehaviour
{
    public GameObject board;
    
    public TextMeshProUGUI scoreText;
    
    public Image coinImage;

    
    private bool canRestart = false;

    private void Start()
    {
        board.SetActive(false);
    }

    public void ShowScore(int score)
    {
        scoreText.text = "" + score;
        board.SetActive(true);
        canRestart = true;
        
    }
    private void Update()
    {
        if (canRestart && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}