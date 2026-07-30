public struct MinusScoreEvent
{
    public int ScoreValue { get; private set; }

    public MinusScoreEvent(int scoreValue)
    {
        ScoreValue = scoreValue;
    }
}
