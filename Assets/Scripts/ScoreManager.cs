using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMP_Text _scoreText;
    [SerializeField] float _punchScaleFactor = .1f;
    [SerializeField] float _punchScaleDuration = .4f;

    int _currentScore = 0;

    private void UpdateScore()
    {
        _currentScore += 50;
        _scoreText.text = _currentScore.ToString();
        var rectTransform = _scoreText.GetComponent<RectTransform>();
        rectTransform.DOComplete();
        rectTransform.DOPunchScale(rectTransform.localScale * _punchScaleFactor, _punchScaleDuration);
    }

    private void OnEnable()
    {
        SnakeHead.OnEatFood += UpdateScore;
    }

    private void OnDisable()
    {
        SnakeHead.OnEatFood -= UpdateScore;
    }

    private void OnGUI()
    {
        if (GUI.Button(new Rect(10, 10, 100, 20), "AnimateScore")) {
            _currentScore += 50;
            _scoreText.text = _currentScore.ToString();
            var rectTransform = _scoreText.GetComponent<RectTransform>();
            rectTransform.DOPunchScale(rectTransform.localScale * _punchScaleFactor, _punchScaleDuration);
        }
    }
}
