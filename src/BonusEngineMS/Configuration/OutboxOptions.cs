namespace BonusEngineMS.Configuration;

public class OutboxOptions
{
    public const string Key = "Outbox";

    public string TopicName { get; set; }

    public List<string> EntitiesToSync { get; set; }
}
