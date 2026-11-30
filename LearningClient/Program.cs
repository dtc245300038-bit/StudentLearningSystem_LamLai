
using System.Net.Http.Json;

using HttpClient client = new HttpClient();

Console.WriteLine("=== GRAPHQL CLIENT ===");

var query = new
{
    query = @"
        query {
            students {
                studentCode
                fullName
            }
        }"
};

Console.WriteLine("Dang gui truy van GraphQL...");

var response = await client.PostAsJsonAsync(
    "http://localhost:5103/graphql",
    query
);

Console.WriteLine("Ma trang thai: " + response.StatusCode);

var result = await response.Content.ReadAsStringAsync();

Console.WriteLine("Ket qua GraphQL:");
Console.WriteLine(result);

Console.WriteLine("Nhan phim bat ky de ket thuc.");
Console.ReadKey();
