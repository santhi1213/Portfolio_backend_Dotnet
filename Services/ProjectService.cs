using AuthApi.Models;
using MongoDB.Driver;

namespace AuthApi.Services
{
    public class ProjectService
    {
        private readonly IMongoCollection<Project> _projects;

        public ProjectService(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            var database = client.GetDatabase(config["MongoDB:DatabaseName"]);
            _projects = database.GetCollection<Project>("Projects");
        }

        public async Task<List<Project>> GetAllAsync()
        {
            return await _projects.Find(_ => true).ToListAsync();
        }

        public async Task<Project> GetByIdAsync(string id)
        {
            return await _projects.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(Project project)
        {
            await _projects.InsertOneAsync(project);
        }
    }
}
