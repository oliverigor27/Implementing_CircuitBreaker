using ClientApi.Model;

namespace ClientApi.Http;

public sealed class EmailClient(HttpClient http)
{
    public async Task<bool> SendAsync(EmailRequest request)
    {
        var response = await http.PostAsJsonAsync("/send", request);
        return response.IsSuccessStatusCode;
    }
}
