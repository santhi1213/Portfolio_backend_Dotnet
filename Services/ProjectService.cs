// using AuthApi.Models;
// using Microsoft.Extensions.Options;
// using MongoDB.Driver;

// namespace AuthApi.Services
// {
//     public class ProjectService
//     {
//         private readonly IMongoCollection<Project> _projectCollection;

//         public ProjectService(IConfiguration config)
//         {
//             // Using MongoDB settings directly from appsettings.json
//             var mongoSection = config.GetSection("MongoDB");
//             var connectionString = mongoSection["ConnectionString"];
//             var databaseName = mongoSection["DatabaseName"];
//             var projectsCollection = mongoSection["ProjectsCollection"] ?? "Projects";

//             var client = new MongoClient(connectionString);
//             var database = client.GetDatabase(databaseName);
//             _projectCollection = database.GetCollection<Project>(projectsCollection);
//         }

//         public async Task<List<Project>> GetAsync() =>
//             await _projectCollection.Find(_ => true).ToListAsync();

//         public async Task<Project> AddAsync(Project project)
//         {
//             await _projectCollection.InsertOneAsync(project);
//             return project;
//         }

//         public async Task<Project?> UpdateAsync(string id, Project project)
//         {
//             var existing = await _projectCollection.Find(p => p.Id == id).FirstOrDefaultAsync();
//             if (existing == null) return null;

//             project.Id = existing.Id;
//             await _projectCollection.ReplaceOneAsync(p => p.Id == id, project);
//             return project;
//         }

//         public async Task<bool> DeleteAsync(string id)
//         {
//             var result = await _projectCollection.DeleteOneAsync(p => p.Id == id);
//             return result.DeletedCount > 0;
//         }
//     }
// }

using AuthApi.Models;
using MongoDB.Driver;

namespace AuthApi.Services
{
    public class ProjectService
    {
        private readonly IMongoCollection<Project> _projectCollection;

        public ProjectService(IConfiguration config)
        {
            try
            {
                var connectionString = config["MongoDB:ConnectionString"];
                var databaseName = config["MongoDB:DatabaseName"];
                var projectsCollection = config["MongoDB:ProjectsCollection"] ?? "Projects";

                if (string.IsNullOrEmpty(connectionString) || string.IsNullOrEmpty(databaseName))
                {
                    throw new InvalidOperationException("MongoDB connection string or database name is missing in configuration.");
                }

                var client = new MongoClient(connectionString);
                var database = client.GetDatabase(databaseName);
                _projectCollection = database.GetCollection<Project>(projectsCollection);

                // ✅ Test connection
                var ping = database.RunCommandAsync((Command<MongoDB.Bson.BsonDocument>)"{ping:1}").Result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ProjectService Constructor Error: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Project>> GetAsync()
        {
            try
            {
                return await _projectCollection.Find(_ => true).ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ProjectService.GetAsync Error: {ex.Message}");
                throw;
            }
        }

        public async Task<Project> AddAsync(Project project)
        {
            try
            {
                await _projectCollection.InsertOneAsync(project);
                return project;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ProjectService.AddAsync Error: {ex.Message}");
                throw;
            }
        }

        public async Task<Project?> UpdateAsync(string id, Project project)
        {
            try
            {
                var existing = await _projectCollection.Find(p => p.Id == id).FirstOrDefaultAsync();
                if (existing == null) return null;

                project.Id = existing.Id;
                await _projectCollection.ReplaceOneAsync(p => p.Id == id, project);
                return project;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ProjectService.UpdateAsync Error: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            try
            {
                var result = await _projectCollection.DeleteOneAsync(p => p.Id == id);
                return result.DeletedCount > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ProjectService.DeleteAsync Error: {ex.Message}");
                throw;
            }
        }
    }
}
