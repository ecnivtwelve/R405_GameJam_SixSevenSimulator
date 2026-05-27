using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HiScoreSceneController : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    private void Start()
    {
        int finalScore = PlayerPrefs.GetInt("LastScore", 0);
        scoreText.text = finalScore.ToString();
    }

    public void ReplayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void GoToWelcomeScene()
    {
        SceneManager.LoadScene("WelcomeScene");
    }
}
