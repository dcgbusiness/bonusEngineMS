namespace BonusEngineMS.Configuration;

public class KafkaOptions
{
    public const string Key = "Kafka";

    public string TopicPrefix { get; set; } = null!;

    public string ConsumerGroupId { get; set; } = null!;

    public string BrokerUrl { get; set; } = null!;

    public string ConnectorPrefix { get; set; } = null!;

    public int DefaultTopicNumberOfPartitions { get; set; }

    public int DefaultTopicReplicationFactor { get; set; }

    public string DeadLetterQueueName { get; set; } = null!;

    public int MaxRetryForDeadLetter { get; set; }

    public string XCasinoEventId { get; set; }

    public List<string> ProcessableTopics { get; set; }
}
