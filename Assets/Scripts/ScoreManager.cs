using UnityEngine;
using TMPro; // Подключаем пространство имен для работы с TextMeshPro

public class ScoreManager : MonoBehaviour
{ 
    [SerializeField] TextMeshProUGUI scoreText; // Ссылка на текстовый элемент для отображения счета
    [SerializeField] private UIManager uiManager;
    public int score = 0;

    public void AddScore()
    {
        score++;
        scoreText.text = "" + score; // Обновляем текстовый элемент с новым значением счета

        if (uiManager != null)
        {
            uiManager.score = score; // Обновляем счет в UIManager
        }
    }
}
  
