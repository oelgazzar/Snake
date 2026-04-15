using System;
using UnityEngine;

public class SnakeHead : MonoBehaviour
{
    public static event Action OnEatFood;

    float _blinkInterval = 3f;
    float _timer = 0;

    AudioSource _audioSource;
    Animator _animator;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _blinkInterval)
        {
            _animator.SetTrigger("Blink");
            _timer = 0;
            _blinkInterval = UnityEngine.Random.Range(2, 7);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Food>(out var food))
        {
            food.Attract(transform);
        }
    }

    private void Food_OnFoodEaten(Food food)
    {
        _audioSource.Play();
        OnEatFood?.Invoke();
    }

    private void OnEnable()
    {
        Food.OnFoodEaten += Food_OnFoodEaten;
    }

    private void OnDisable()
    {
        Food.OnFoodEaten -= Food_OnFoodEaten;
    }

    private void Food_OnFoodEaten1(Food obj)
    {
        throw new NotImplementedException();
    }
}
