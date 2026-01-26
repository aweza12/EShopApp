using Confluent.Kafka;
using System.Text.Json;

Console.WriteLine("--- Analytics Service Started ---");

// 1. Отримуємо адресу Kafka.
// Якщо ми в Docker, Environment.GetEnvironmentVariable поверне "kafka:29092".
// Якщо ми запускаємо локально, поверне null, і ми використаємо "localhost:9092".
var bootstrapServers = Environment.GetEnvironmentVariable("Kafka__BootstrapServers") ?? "localhost:9092";

Console.WriteLine($"Connecting to Kafka at: {bootstrapServers}");

var config = new ConsumerConfig
{
    BootstrapServers = bootstrapServers,
    GroupId = "analytics-group",
    AutoOffsetReset = AutoOffsetReset.Earliest
};

using (var consumer = new ConsumerBuilder<Null, string>(config).Build())
{
    consumer.Subscribe("new-reviews-topic");

    Console.WriteLine("Listening for messages...");

    try
    {
        while (true)
        {
            var consumeResult = consumer.Consume(CancellationToken.None);
            var jsonString = consumeResult.Message.Value;
            Console.WriteLine($"[Received]: {jsonString}");
        }
    }
    catch (OperationCanceledException)
    {
        // Нормальне завершення
    }
    finally
    {
        consumer.Close();
    }
}
