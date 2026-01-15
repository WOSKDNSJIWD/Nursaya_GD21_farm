using UnityEngine;

public class PlayerController : MonoBehaviour
{
    float horizontalInput; // переменная для хранения ввода по горизонтали
    [SerializeField] float speed = 10f; // скорость движения игрока
    [SerializeField] float xRange = 10f; // ограничение по оси X
    [SerializeField] GameObject projectilePrefab; // префаб снаряда еды


    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal"); // получение ввода по горизонтали (стрелки влево/вправо или A/D)
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);  // движение игрока по горизонтали


        // Ограничение позиции игрока по оси X с помощью Mathf.Clamp
        float clampedX = Mathf.Clamp(transform.position.x, -xRange, xRange);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);

        // стрельба снарядом еды по пробелу
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // создание снаряда еды в позиции игрока
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }
    }
}
