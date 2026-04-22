namespace cs_http_requests
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var client = new HttpClient();
            try
            {
                using HttpResponseMessage response = await client.GetAsync("https://fakerapi.it/api/v1/books");
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine(responseBody);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }
    }
}
