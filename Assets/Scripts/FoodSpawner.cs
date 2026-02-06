using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public GameObject foodPrefab;

    private GameObject currentFood;

    public Vector2 spawnAreaMin = new Vector2(-8, -4);
    public Vector2 spawnAreaMax = new Vector2(8, 4);

    private void Start()
    {
        SpawnFood();
    }

    public void OnFoodEaten()
    {
        currentFood = null;  // This is critical!
        SpawnFood();
    }

    public void SpawnFood()
    {
        if (currentFood != null) return;

        Vector2 spawnPos = new Vector2(
            Mathf.Round(Random.Range(spawnAreaMin.x, spawnAreaMax.x)),
            Mathf.Round(Random.Range(spawnAreaMin.y, spawnAreaMax.y))
        );

        currentFood = Instantiate(foodPrefab, spawnPos, Quaternion.identity);
        currentFood.name = "Food(Clone)";
    }
}
