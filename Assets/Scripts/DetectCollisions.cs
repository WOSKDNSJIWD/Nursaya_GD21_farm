using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager; // Ссылка на менеджер счета

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, столкнулся ли снаряд с объектом, имеющим тег "Food"
        if (other.CompareTag("Food"))
        {
            // Уничтожаем объект, с которым произошло столкновение
            Destroy(other.gameObject);
            // Уничтожаем сам снаряд
            Destroy(gameObject);

            scoreManager.AddScore(); // Увеличиваем счет
        }
    }

    void Start()
    {
      scoreManager = FindObjectOfType<ScoreManager>();
    }
}
    
