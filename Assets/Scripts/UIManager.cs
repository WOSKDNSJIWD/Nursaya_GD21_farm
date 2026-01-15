using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class UIManager : MonoBehaviour
{

    [SerializeField] private GameObject gameOverScreen; // Ссылка на экран поражения
    [SerializeField] private GameObject restartButton; // Ссылка на кнопку перезапуска
    [SerializeField] private TextMeshProUGUI finalScoreText; // Ссылка на текст для отображения финального счета
    public int score = 0;

    // Метод для отображения экрана поражения

    private void Start()
    {
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false); // Деактивируем экран поражения в начале игры
        }
    }
    public void ShowGameOverScreen()
    {
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true); // Активируем экран поражения
        }
        if (restartButton != null)
        {
            restartButton.SetActive(true); // Активируем кнопку Restart
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = " " + score; // Обновляем текст финального счёта
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Перезагружаем текущую сцену
    }
}
   
