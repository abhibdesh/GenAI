using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class DocumentChunk
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    public string DocumentId { get; set; } = null!;

    public string Content { get; set; } = null!;

    public int ChunkIndex { get; set; }

    public List<float> Embedding { get; set; } = new();

}