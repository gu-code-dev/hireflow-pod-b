namespace HireFlow.DataGen.Configuration;

public class GeneratorSettings
{
    public int ProfileCount { get; set; } = 300;

    public int OpeningCount { get; set; } = 1000;

    public int FeedbackPerStudent { get; set; } = 10;

    public int DefaultSeed { get; set; } = 42;
}