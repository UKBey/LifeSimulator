using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public static Spawner Instance;
    public GameObject keklikPrefab;
    public int MaxHunger;
    public int MaxThirst;
    public int SpeedMax;
    public int SpeedMin;
    public int VisionRangeMax;
    public int VisionRangeMin;

    public int NumberOfKekliks = 10;
    public Vector2 SpawnAreaSize = new Vector2(10, 10);

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {

    }
    public void spawnKekliks()
    {
        for (int i = 0; i < NumberOfKekliks; i++)
        {
            Vector2 spawnPosition = new Vector2(
                Random.Range(-SpawnAreaSize.x / 2, SpawnAreaSize.x / 2),
                Random.Range(-SpawnAreaSize.y / 2, SpawnAreaSize.y / 2)
            );
            var keklikInstance = Instantiate(keklikPrefab, spawnPosition, Quaternion.identity);
            keklikInstance.GetComponent<Keklik>().InitKeklik(
                MaxHunger,
                MaxThirst,
                Random.Range(SpeedMin, SpeedMax),
                Random.Range(VisionRangeMin, VisionRangeMax),
                new Color(Random.value, Random.value, Random.value),
                Random.value > 0.5f,
                1f,
                1f);
        }
    }
}
