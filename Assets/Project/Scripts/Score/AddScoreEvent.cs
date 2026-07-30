public struct AddScoreEvent
{
    public int ScoreValue { get; private set; }

    public AddScoreEvent(int scoreValue)
    {
        ScoreValue = scoreValue;
    }
}
