using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour

{
    [SerializeField] private GameObject[] animalPrefabs;
    [SerializeField]private float spawnRangeX = 15; // диапазон спавна по X
    private float spawnPosZ = 20; // позиция спавна по Z
    private float startDelay = 2f; // задержка перед началом спавна
  //private float spawnInterval = 1.5f; // интервал между спавнами

    [SerializeField] private float minSpawnInterval = 1f; // минимальный интервал спавна
    [SerializeField] private float maxSpawnInterval = 3f; // максимальный интервал спавна



    // Update is called once per frame
    void Start()
    {
        // вызов метода SpawnRandomAnimal через определенный интервал времени
  //nvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval); 

        StartCoroutine(SpawnAnimalsWithRandomInterval()); // запуск корутины для спавна животных с случайным интервалом
    }

    private void SpawnRandomAnimal()
    { 
        int animalIndex = Random.Range(0, animalPrefabs.Length); // случайный индекс для выбора животного из массива
        float randomX = Random.Range(-spawnRangeX, spawnRangeX); // случайная позиция по X в диапазоне от -20 до 20
        Vector3 spawnPos = new Vector3(randomX, 0, spawnPosZ); // позиция спавна животного

        // спавн животного из масива
        Instantiate(animalPrefabs[animalIndex],
            spawnPos, //позиция спавна
            animalPrefabs[animalIndex].transform.rotation); // ориентация животного при спавне
    }

    IEnumerator SpawnAnimalsWithRandomInterval()
    {
       yield return new WaitForSeconds(startDelay); // начальная задержка перед спавном
            while (true)
            {
                SpawnRandomAnimal(); // вызов метода спавна животного

            float randomInterval = Random.Range(minSpawnInterval, maxSpawnInterval); // генерация случайного интервала спавна
            yield return new WaitForSeconds(randomInterval); // ожидание перед следующим спавном
        }
    }
}
