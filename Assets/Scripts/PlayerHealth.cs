using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int health = 3; // Максимальное здоровье игрока
    [SerializeField] UIManager uiManager; // Ссылка на UIManager для отображения экрана поражениz
    [SerializeField] TextMeshProUGUI healthText; // Ссылка на текстовый элемент для отображения здоровья


    void Start()
    {
        UpdateHealthUI(); // Обновляем UI здоровья при старте
    }
    public void DecreaseHealth()
    {
       health--; // Уменьшаем здоровье на 1
        if (health <= 0)
        {
            health = 0;
            uiManager.ShowGameOverScreen(); // Вызываем метод GameOver из UIManager
        }
        UpdateHealthUI(); // Обновляем UI здоровья после изменения
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + health; // Обновляем текст здоровья
        }
    }
}
