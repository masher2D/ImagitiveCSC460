using System.Net.Http.Headers;
using System.Net;

namespace ImagitiveUI.Services;

public static class ApiClient
{
    private const string ActiveRoleHeaderName = "X-Active-Role";

    public static event Action? UnauthorizedResponseReceived;

    public static HttpClient Client { get; } =
        new HttpClient(new UnauthorizedResponseHandler(new HttpClientHandler()))
        {
            BaseAddress =
                new Uri("https://imagitive-api-d9c6dsbzgfcffafr.westus3-01.azurewebsites.net/")
        };

    public static void SetToken(string token)
    {
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                token);
    }

    public static void SetActiveRole(string? activeRole)
    {
        Client.DefaultRequestHeaders.Remove(ActiveRoleHeaderName);
        if (!string.IsNullOrWhiteSpace(activeRole))
        {
            Client.DefaultRequestHeaders.Add(ActiveRoleHeaderName, activeRole);
        }
    }

    public static void ClearAuthContext()
    {
        Client.DefaultRequestHeaders.Authorization = null;
        Client.DefaultRequestHeaders.Remove(ActiveRoleHeaderName);
    }

    private sealed class UnauthorizedResponseHandler(HttpMessageHandler innerHandler) : DelegatingHandler(innerHandler)
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized && request.Headers.Authorization is not null)
            {
                UnauthorizedResponseReceived?.Invoke();
            }

            return response;
        }
    }
}
