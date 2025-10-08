using AuthApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace AuthApi.Services
{
    public class AboutService
    {
        private readonly IMongoCollection<About> _aboutCollection;

        public AboutService(IOptions<MongoDBSettings> mongoSettings)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.DatabaseName);
            _aboutCollection = database.GetCollection<About>(mongoSettings.Value.AboutCollection);
        }

        public async Task<About?> GetAsync()
        {
            return await _aboutCollection.Find(_ => true).FirstOrDefaultAsync();
        }

        public async Task<About> AddAsync(About about)
        {
            await _aboutCollection.InsertOneAsync(about);
            return about;
        }

        public async Task<About?> UpdateAsync(About about)
        {
            var existing = await _aboutCollection.Find(_ => true).FirstOrDefaultAsync();
            if (existing == null)
                return null;

            about.Id = existing.Id;
            await _aboutCollection.ReplaceOneAsync(a => a.Id == existing.Id, about);
            return about;
        }
    }

    // your Mongo settings model
    public class MongoDBSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
        public string AboutCollection { get; set; } = "About";
    }
}
