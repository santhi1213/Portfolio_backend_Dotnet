using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AuthApi.Models
{
    public class Project
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty; // base64
        public string? ImageContentType { get; set; }
        public string[] Technologies { get; set; } = Array.Empty<string>();
        public string Category { get; set; } = "fullstack";
        public string? Github { get; set; }
        public string? Live { get; set; }
        public bool Featured { get; set; } = false;
    }
}
