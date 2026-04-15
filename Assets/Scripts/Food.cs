using System;
using System.Collections;
using UnityEngine;

public class Food : MonoBehaviour
{
    [SerializeField] float _speed = 50;


    public static event Action<Food> OnFoodEaten;
    
    bool _isEaten = false;

    public void Attract(Transform _snakHeadTransform)
    {
        if (_isEaten) return;
        
        StartCoroutine(MoveTo(_snakHeadTransform));
    }

    private IEnumerator MoveTo(Transform snakHeadTransform)
    {
        _isEaten = true;
        while (Vector3.Distance(transform.position, snakHeadTransform.position) > 0.2)
        {
            transform.position = Vector3.MoveTowards(transform.position, snakHeadTransform.position, _speed * Time.deltaTime);
            yield return null;
        }
        OnFoodEaten?.Invoke(this);
        Destroy(gameObject);
    }
}
