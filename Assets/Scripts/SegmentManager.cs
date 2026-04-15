using UnityEngine;
using System.Collections.Generic;

public class SegmentManager : MonoBehaviour
{
    [SerializeField] int _initialLength = 5;
    [SerializeField] float _segmentSpacing = .5f;
    [SerializeField] BodySegment _bodySegmentPrefab;
    

    List<BodySegment> _segments = new();

    private void Start()
    {
        for (var i = 0; i < _initialLength; i++)
        {
            AddSegment();
        }
    }

    private void AddSegment()
    {
        var bodySegment = Instantiate(_bodySegmentPrefab);        
        bodySegment.Init(_segments.Count, _segmentSpacing);
        _segments.Add(bodySegment);
    }

    private void OnEnable()
    {
        SnakeHead.OnEatFood += AddSegment;
    }

    private void OnDisable()
    {
        SnakeHead.OnEatFood -= AddSegment;
    }
}
