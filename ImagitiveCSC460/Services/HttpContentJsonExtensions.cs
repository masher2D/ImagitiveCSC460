using System.Net.Http.Json;
using System.Text.Json;

namespace ImagitiveUI.Services;

public static class HttpContentJsonExtensions
{
    public static async Task<T?> ReadFromJsonSafeAsync<T>(this HttpContent content)
    {
        try
        {
            return await content.ReadFromJsonAsync<T>();
        }
        catch (JsonException)
        {
            return default;
        }
        catch (NotSupportedException)
        {
            return default;
        }
    }
}
