using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace GenAI.Models
{
    public class Document
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string FileName { get; set; } = null!;

        public string FilePath { get; set; } = null!;

        public DateTime UploadedAt { get; set; }
        public string ExtractedText { get; set; } = null!;
    }
}
