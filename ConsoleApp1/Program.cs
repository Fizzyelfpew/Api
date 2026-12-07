using System.Text.Json;
using ConsoleApp1;

HttpClient client = new();

client.BaseAddress = new Uri("https://digi-api.com/api/v1/digimon/");

HttpResponseMessage result = client.GetAsync("Devidramon").Result;

string json = result.Content.ReadAsStringAsync().Result;

JsonSerializerOptions options = new()
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};

Digimon Devidramon = JsonSerializer.Deserialize<Digimon>(json, options);
Console.WriteLine(Devidramon.Id);

// File.WriteAllText("rayquaza.json",json);
// Console.WriteLine(result.StatusCode);

Console.ReadLine();

/*
CRUD
 Create
 Read
 Update
 Delete

HTTP
 Get
 Post
 Update
 Delete

REST
 CRUD över HTTP
*/

