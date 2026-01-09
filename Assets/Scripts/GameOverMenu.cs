using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject scoreTextLive;
    public void ActivateGameOverMenu(int score)
    {
        gameObject.SetActive(true);
        scoreText.text = score.ToString() + " Points";
        scoreTextLive.SetActive(false);

    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
