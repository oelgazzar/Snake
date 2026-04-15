using System;
using UnityEngine;

public class BodySegment : MonoBehaviour
{
    SnakeController _snakeController;
    SpriteRenderer _spriteRenderer;
    int _index;
    float _spacing = 10;

    private void Awake()
    {
        _snakeController = SnakeController.Instance;
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public void Init(int index, float spacing)
    {
        _index = index;
        _spacing = spacing;
        _spriteRenderer.sortingOrder = -(_index+1);

        Move();
    }

    void LateUpdate()
    {
        Move();
    }

    public void Move()
    {
        transform.position = _snakeController.GetPointAtDistance((_index + 1) * _spacing);
    }

}
