using System.Net;
using UnityEngine;

public class DestrotOutOfBounds : MonoBehaviour
{
    private float topBound = 30.0f;
    private float lowerBound = -10f;
    private PlayerHealth playerHealth;

    void Start()
    {
        // Автоматически находим объект PlayerHealth в сцене
        
        playerHealth = FindObjectOfType<PlayerHealth>();
    }
    // Update is called once per frame
    void Update()
    {
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.z < lowerBound)
        {
            if (gameObject.CompareTag("Human")) // Проверяем, является ли объект "Human"
            {
                playerHealth.DecreaseHealth(); // Уменьшаем здоровье игрока
            }
            Destroy(gameObject);
        }
    }
}
