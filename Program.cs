using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string api1 = "https://restcountries.com/v3.1/name/deutschland";

        string api2 = "https://jsonplaceholder.typicode.com/todos/1";

        string api3 = "https://restcountries.com/v3.1/name/schweiz";

        List<string> apiUrls = new List<string>() { api1, api2, api3 };

        var apiResults = await CallApis(apiUrls);

        foreach (var result in apiResults)
        {
            Console.WriteLine($"{result}");
        }

    }

    static async Task<List<string>> CallApis(List<string> urls)
    {
        var client = new HttpClient();

        var tasks = new List<Task<string>>();

        foreach (var url in urls)
        {
            tasks.Add(FetchDataAsync(client, url));
        }

        var results = await Task.WhenAll(tasks);

        return new List<string>(results);

    }

    static async Task<string> FetchDataAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}