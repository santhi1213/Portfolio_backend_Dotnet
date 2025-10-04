// using MongoDB.Bson;
// using MongoDB.Bson.Serialization.Attributes;

// namespace AuthApi.Models
// {
//     public class User
//     {
//         [BsonId]
//         [BsonRepresentation(BsonType.ObjectId)]
//         public string Id { get; set; }

//         [BsonElement("username")]
//         public string Username { get; set; }

//         [BsonElement("password")]
//         public string Password { get; set; }
//     }
// }
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AuthApi.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }  // ✅ Nullable Id

        [BsonElement("username")]
        public string Username { get; set; }

        [BsonElement("password")]
        public string Password { get; set; }
    }
}
