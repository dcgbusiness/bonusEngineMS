namespace BonusEngineMS.Infrastructure.Streaming.Model;

public class DeadLetterMessageModel
{
    /// <summary>
    /// Original topic name which was failed
    /// </summary>
    public string TopicName { get; set; }

    /// <summary>
    /// Failed message's Partition ID
    /// </summary>
    public int Partition { get; set; } = -1;

    /// <summary>
    /// Failed message's Offset ID
    /// </summary>
    public long Offset { get; set; } = -1;

    /// <summary>
    /// Message key
    /// </summary>
    public string? MessageKey { get; set; }

    /// <summary>
    /// Message Body
    /// </summary>
    public object MessageBody { get; set; }

    /// <summary>
    /// If true, unable to decode as json string and stored the raw data received from kafka
    /// </summary>
    public bool IsRawMessage { get; set; }

    /// <summary>
    /// Dead letter message created time in UTC
    /// </summary>
    public DateTime Created { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Number of times retried before adding it to deadletter queue
    /// </summary>
    public int RetriedCount { get; set; }
}
