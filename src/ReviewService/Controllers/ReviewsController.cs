using Microsoft.AspNetCore.Mvc;
using ReviewService.Models;
using ReviewService.Services;
using Confluent.Kafka;
using System.Text.Json;

namespace ReviewService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly MongoReviewService _reviewService;
        private readonly IConfiguration _configuration;

        // Впроваджуємо IConfiguration через конструктор, щоб читати налаштування
        public ReviewsController(MongoReviewService reviewService, IConfiguration configuration)
        {
            _reviewService = reviewService;
            _configuration = configuration;
        }

        // POST /api/reviews
        [HttpPost]
        public async Task<IActionResult> PostReview(Review newReview)
        {
            // 1. Збереження в MongoDB
            newReview.CreatedAt = DateTime.UtcNow;
            await _reviewService.CreateAsync(newReview);

            // 2. ВІДПРАВКА В KAFKA

            // Отримуємо адресу Kafka.
            // У Docker це прийде через змінну середовища "Kafka__BootstrapServers".
            // Локально це можна прописати в appsettings.json.
            var bootstrapServers = _configuration.GetValue<string>("Kafka:BootstrapServers") ?? "localhost:9092";
            var topic = _configuration.GetValue<string>("Kafka:Topic") ?? "new-reviews-topic";

            var config = new ProducerConfig { BootstrapServers = bootstrapServers };

            // Використовуємо 'using' для гарантованого закриття з'єднання
            using (var producer = new ProducerBuilder<Null, string>(config).Build())
            {
                var messageValue = JsonSerializer.Serialize(newReview);
                var message = new Message<Null, string> { Value = messageValue };

                try
                {
                    await producer.ProduceAsync(topic, message);
                    Console.WriteLine($"[Kafka] Message sent to {bootstrapServers}: {messageValue}");
                }
                catch (ProduceException<Null, string> e)
                {
                    Console.WriteLine($"[Kafka] Delivery failed: {e.Error.Reason}");
                }
            }

            return CreatedAtAction(nameof(GetByProductId), new { productId = newReview.ProductId }, newReview);
        }

        // GET /api/reviews/product/{productId}
        [HttpGet("product/{productId:int}")]
        public async Task<ActionResult<List<Review>>> GetByProductId(int productId)
        {
            var reviews = await _reviewService.GetByProductIdAsync(productId);

            if (reviews == null || !reviews.Any())
            {
                return NotFound();
            }

            return Ok(reviews);
        }
    }
}
