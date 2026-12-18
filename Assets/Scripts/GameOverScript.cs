using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class GameOverScript : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;
    void Start()
    {
        int lastScore = PlayerPrefs.GetInt("Score", 0);
        finalScoreText.text = "Score: " + lastScore;
    }
    
    public void GoToaMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("MainGame");
    }
}
