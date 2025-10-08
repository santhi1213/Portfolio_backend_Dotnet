using AuthApi.Models;
using MongoDB.Driver;

namespace AuthApi.Services
{
    public class SkillService
    {
        private readonly IMongoCollection<Skill> _skillsCollection;

        public SkillService(IConfiguration configuration)
        {
            var connectionString = configuration["MongoDB:ConnectionString"];
            var databaseName = configuration["MongoDB:DatabaseName"];

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _skillsCollection = database.GetCollection<Skill>("Skills");
        }

        // ✅ Get all skills
        public async Task<List<Skill>> GetAllAsync()
        {
            return await _skillsCollection.Find(_ => true).ToListAsync();
        }

        // ✅ Get a single skill by ID
        public async Task<Skill?> GetByIdAsync(string id)
        {
            return await _skillsCollection.Find(s => s.Id == id).FirstOrDefaultAsync();
        }

        // ✅ Add a new skill
        public async Task<Skill> AddAsync(Skill skill)
        {
            await _skillsCollection.InsertOneAsync(skill);
            return skill;
        }

        // ✅ Update an existing skill
        public async Task<Skill?> UpdateAsync(string id, Skill updatedSkill)
        {
            var existing = await GetByIdAsync(id);
            if (existing == null)
                return null;

            updatedSkill.Id = id; // Keep same ID
            await _skillsCollection.ReplaceOneAsync(s => s.Id == id, updatedSkill);
            return updatedSkill;
        }

        // ✅ Delete a skill by ID
        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _skillsCollection.DeleteOneAsync(s => s.Id == id);
            return result.DeletedCount > 0;
        }
    }
}
