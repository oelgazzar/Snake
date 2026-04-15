using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    [SerializeField] Food _foodPrefab;
    [SerializeField] float _spawnRange = 100;
    
    private void Awake()
    {
        for (var i = 0; i < 1000; i++)
        {
            var food = Instantiate(_foodPrefab);
            
            var scaleFactor = Random.Range(1f, 5f);
            food.transform.localScale *= scaleFactor;

            food.transform.position = Random.insideUnitCircle * _spawnRange;

            var spriteRenderer = food.GetComponent<SpriteRenderer>();
            spriteRenderer.color = Random.ColorHSV(0, 1, .5f, 1, .5f, 1) * 2;
        }
    }
}
