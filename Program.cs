using Azure.Messaging;
using DZ9_Az.Models.DZ9_Az.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using System.Collections.Concurrent;
using System.ComponentModel;
using Container = Microsoft.Azure.Cosmos.Container;

Console.WriteLine("Hello, World!");

string connectionString = "Server=tcp:serhiiserver12.database.windows.net,1433;Initial Catalog=MyDb13;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=\"Active Directory Default\";";

CosmosClient cosmosClient = new CosmosClient(connectionString);
var database = (await cosmosClient.CreateDatabaseIfNotExistsAsync("BooksDB")).Database;
var resp = await database.CreateContainerIfNotExistsAsync("BooksContainer", "/Name");
Container container = resp.Container;

Book book_1 = new()
{
    Id = Guid.NewGuid().ToString(),
    Name = "The Witcher",
    Author = "Andzjey Sapkovskyi",
    Publisher = "Fantasy Book",
    Year = 1995,
    Pages = 990,
};

try
{
    ItemResponse<Book> itemResponse = await container.CreateItemAsync(book_1, new PartitionKey(book_1.Name));
    Console.WriteLine($"Item created! Request charge :{itemResponse.RequestCharge} RU");
    Console.WriteLine(itemResponse.Resource.Id);
}
catch (CosmosException e) when (e.StatusCode == System.Net.HttpStatusCode.Conflict)
{
    Console.WriteLine("Item already exists");
}

Book book_2 = new()
{
    Id = Guid.NewGuid().ToString(),
    Name = "The Dark Tower",
    Author = "Stephen King",
    Publisher = "Azbuka",
    Year = 2002,
    Pages = 1000,
};

try
{
    ItemResponse<Book> itemResponse = await container.CreateItemAsync(book_2, new PartitionKey(book_2.Name));
    Console.WriteLine($"Item created! Request charge :{itemResponse.RequestCharge} RU");
    Console.WriteLine(itemResponse.Resource.Id);
}
catch (CosmosException e) when (e.StatusCode == System.Net.HttpStatusCode.Conflict)
{
    Console.WriteLine("Item already exists");
}

string query = "SELECT * FROM BooksContainer";
QueryDefinition queryDefinition = new(query);
FeedIterator<Book> feedIterator = container.GetItemQueryIterator<Book>(queryDefinition);
List<Book> books = new();
while (feedIterator.HasMoreResults)
{
    FeedResponse<Book> response = await feedIterator.ReadNextAsync();
    foreach (Book book in response)
    {
        Console.WriteLine(book);
    }
}

