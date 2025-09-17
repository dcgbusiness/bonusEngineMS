using System.Text.Json.Serialization;

namespace BonusEngineMS.Infrastructure.Streaming.Model;

public class GenericKafkaMessageModel
{
    [JsonPropertyName("Id")]
    public string Id { get; set; }

    [JsonPropertyName("Type")]
    public string Type { get; set; }

    [JsonPropertyName("Payload")]
    public string Payload { get; set; }

    [JsonPropertyName("CreatedDate")]
    public string CreatedDate { get; set; }

    [JsonPropertyName("TableName")]
    public string TableName { get; set; }

    public override string ToString()
    {
        return $"GenericKafkaMessageModel: Id:{Id};Type:{Type};Payload:{Payload};CreatedDate:{CreatedDate};TableName:{TableName};";
    }
}
