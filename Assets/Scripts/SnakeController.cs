using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SnakeController : MonoBehaviour
{
    [SerializeField] float _moveSpeed = 5;
    [SerializeField] float _rotationSpeed = 10;
    [SerializeField] int _maxHistoryCount = 500;
    [SerializeField] float _recordDistance = .2f;

    public static SnakeController Instance { get; private set; }


    float _distanceMoved;
    Vector2 _targetPos;
    Quaternion _targetRotation;
    readonly List<Vector3> _positionHistory = new();

    public List<Vector3> PositionHistory => _positionHistory;

    private void Awake()
    {
        Instance = this;
        _positionHistory.Add(transform.position);
    }

    private void Update()
    {
        HandleInput();
        Rotate();
        Move();
        SavePosition();
    }

    private void HandleInput()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            var mousePos = Mouse.current.position.ReadValue();
            _targetPos = Camera.main.ScreenToWorldPoint(mousePos);
            if (Vector2.Distance(_targetPos, transform.position) < 2f) return;
            var direction = _targetPos - (Vector2)transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            _targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    private void Rotate()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, _targetRotation, _rotationSpeed * Time.deltaTime);
    }

    private void Move()
    {
        var move = _moveSpeed * Time.deltaTime;
        transform.Translate(Vector3.right * move);
        _distanceMoved += move;
    }

    private void SavePosition()
    {
        _positionHistory[0] = transform.position;
        
        if (_distanceMoved < _recordDistance) return;

        _distanceMoved = 0;
        _positionHistory.Insert(1, transform.position);
        if (_positionHistory.Count > _maxHistoryCount)
        {
            _positionHistory.RemoveAt(_positionHistory.Count - 1);
        }
    }

    public Vector2 GetPointAtDistance(float targetDistance)
    {
        float accumulated = 0;

        for (var i = 0; i < _positionHistory.Count - 1; i++)
        {
            float segmentLength = Vector2.Distance(
                _positionHistory[i],
                _positionHistory[i + 1]
                );
            if (segmentLength < 0.0001f)
                continue;
            if (accumulated + segmentLength >= targetDistance)
            {
                var remain = targetDistance - accumulated;
                var t = remain / segmentLength;
                return Vector2.Lerp(_positionHistory[i],
                    _positionHistory[i + 1], t);
            }
            accumulated += segmentLength;
        }

        return _positionHistory[^1];
    }
}
