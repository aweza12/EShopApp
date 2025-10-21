using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ReviewService.Models;
using ReviewService.Settings;

namespace ReviewService.Services
{
    public class MongoReviewService
    {
        private readonly IMongoCollection<Review> _reviewsCollection;

        public MongoReviewService(IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reviewsCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.CollectionName);
        }

        public async Task<List<Review>> GetByProductIdAsync(int productId) =>
            await _reviewsCollection.Find(r => r.ProductId == productId).ToListAsync();

        public async Task CreateAsync(Review newReview) =>
            await _reviewsCollection.InsertOneAsync(newReview);
    }
}
