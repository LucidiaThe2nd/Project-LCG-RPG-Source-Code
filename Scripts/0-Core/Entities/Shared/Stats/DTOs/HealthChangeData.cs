public readonly struct HealthChangeData
{
    public int Value { get; }
    public HealthChangeType HealthChangeType { get; }

    public HealthChangeData(int pValue,
                            HealthChangeType pHealthChangeType)
    {
        Value = pValue;
        HealthChangeType = pHealthChangeType;
    }
}
