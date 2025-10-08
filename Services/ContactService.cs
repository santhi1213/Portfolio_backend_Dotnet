using AuthApi.Models;
using MongoDB.Driver;

namespace AuthApi.Services
{
    public class ContactService
    {
        private readonly IMongoCollection<Contact> _contactCollection;

        public ContactService(IConfiguration configuration)
        {
            var connectionString = configuration["MongoDB:ConnectionString"];
            var databaseName = configuration["MongoDB:DatabaseName"];

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _contactCollection = database.GetCollection<Contact>("Contact");
        }

        // ✅ Get
        public async Task<Contact?> GetAsync()
        {
            return await _contactCollection.Find(_ => true).FirstOrDefaultAsync();
        }

        // ✅ Add
        public async Task<Contact> AddAsync(Contact contact)
        {
            await _contactCollection.InsertOneAsync(contact);
            return contact;
        }

        // ✅ Update (replace existing)
        public async Task<Contact> UpdateAsync(Contact contact)
        {
            var existing = await GetAsync();

            if (existing == null)
            {
                await _contactCollection.InsertOneAsync(contact);
                return contact;
            }

            contact.Id = existing.Id;
            await _contactCollection.ReplaceOneAsync(c => c.Id == existing.Id, contact);
            return contact;
        }
    }
}
