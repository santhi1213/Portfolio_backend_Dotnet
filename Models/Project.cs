using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace AuthApi.Models
{
    public class Project
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("title")]
        public string Title { get; set; }

        [BsonElement("description")]
        public string Description { get; set; }

        [BsonElement("image")]
        public string Image { get; set; } // Will store base64 encoded image

        [BsonElement("imageContentType")]
        public string? ImageContentType { get; set; } // e.g., "image/jpeg", "image/png"

        [BsonElement("technologies")]
        public List<string> Technologies { get; set; } = new List<string>();

        [BsonElement("category")]
        public string Category { get; set; } // fullstack, frontend, backend

        [BsonElement("github")]
        public string? Github { get; set; }

        [BsonElement("live")]
        public string? Live { get; set; }

        [BsonElement("featured")]
        public bool Featured { get; set; } = false;

        // Legacy fields - to handle old data
        [BsonElement("name")]
        [BsonIgnoreIfNull]
        public string? Name { get; set; }

        [BsonElement("skills")]
        [BsonIgnoreIfNull]
        public List<string>? Skills { get; set; }

        [BsonElement("link")]
        [BsonIgnoreIfNull]
        public string? Link { get; set; }
    }

    public class ProjectDto
    {
        public string? Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile? ImageFile { get; set; } // For file upload
        public string? Image { get; set; } // For response (base64)
        public string? ImageContentType { get; set; }
        public List<string> Technologies { get; set; } = new List<string>();
        public string Category { get; set; }
        public string? Github { get; set; }
        public string? Live { get; set; }
        public bool Featured { get; set; } = false;
    }
}