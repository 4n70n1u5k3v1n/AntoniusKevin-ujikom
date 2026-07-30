using System;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour, IInitializable, IDisposable
{
    [SerializeField] private int _score;
    [SerializeField] private TMP_Text _scoreUI;

    public void Initialize()
    {
        GameContext.SceneEvents.Subscribe<AddScoreEvent>(AddScore);
        GameContext.SceneEvents.Subscribe<MinusScoreEvent>(MinusScore);
    }

    public void Dispose()
    {
        GameContext.SceneEvents.Unsubscribe<AddScoreEvent>(AddScore);
        GameContext.SceneEvents.Unsubscribe<MinusScoreEvent>(MinusScore);
    }

    public void AddScore(AddScoreEvent eventData)
    {
        int scoreValue = eventData.ScoreValue;

        _score += scoreValue;

        UpdateScoreUI();
    }

    public void MinusScore(MinusScoreEvent eventData)
    {
        int scoreValue = eventData.ScoreValue;

        _score -= scoreValue;

        if (_score < 0)
        {
            _score = 0;
        }

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        _scoreUI.SetText(_score.ToString());
    }
}
