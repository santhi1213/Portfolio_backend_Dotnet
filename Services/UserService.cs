// using AuthApi.Models;
// using Microsoft.Extensions.Options;
// using MongoDB.Driver;

// namespace AuthApi.Services
// {
//     public class UserService
//     {
//         private readonly IMongoCollection<User> _users;

//         public UserService(IConfiguration config)
//         {
//             var client = new MongoClient(config["MongoDB:ConnectionString"]);
//             var database = client.GetDatabase(config["MongoDB:DatabaseName"]);
//             _users = database.GetCollection<User>(config["MongoDB:UsersCollection"]);
//         }

//         public async Task<User> GetUserAsync(string username)
//         {
//             return await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
//         }

//         public async Task CreateUserAsync(User user)
//         {
//             await _users.InsertOneAsync(user);
//         }
//     }
// }
using AuthApi.Models;
using MongoDB.Driver;

namespace AuthApi.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            var database = client.GetDatabase(config["MongoDB:DatabaseName"]);
            _users = database.GetCollection<User>(config["MongoDB:UsersCollection"]);
        }

        public async Task<User> GetUserAsync(string username)
        {
            return await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            var existingUser = await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
            return existingUser != null;
        }

        public async Task CreateUserAsync(User user)
        {
            await _users.InsertOneAsync(user);
        }
    }
}
