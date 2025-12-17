using MongoDB.Driver;
using MongoDB.Bson;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

var mongoUri = builder.Configuration["MONGODB_URI"];

var logger = app.Logger;
logger.LogInformation("App start");
logger.LogInformation(mongoUri);

var connectionString = Environment.GetEnvironmentVariable("MONGODB_URI");
if (connectionString == null)
{
    logger.LogInformation("You must set your connection string first");
}

var client = new MongoClient(connectionString);

var collection = client.GetDatabase("Portfolio_Data").GetCollection<BsonDocument>("todoList");

var alldocument = collection.Find(new BsonDocument()).ToList();

foreach (var doc in alldocument)
{
    Console.WriteLine(doc);
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
