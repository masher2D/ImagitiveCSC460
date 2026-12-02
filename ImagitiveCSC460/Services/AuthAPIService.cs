using ImagitiveLibrary.Core.Models;
using ImagitiveLibrary.Core.Requests;
using ImagitiveLibrary.Core.Responses;
using System.Net.Http.Json;
using System.Text.Json;


namespace ImagitiveUI.Services;

public class AuthAPIService
{
    public async Task<LogInResponse?> LoginAsync(LogInRequest request)
    {
        var response = await ApiClient.Client.PostAsJsonAsync("api/auth/login", request);

        if (!response.IsSuccessStatusCode)
        {
            ErrorResponse? error = null;
            try
            {
                error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            }
            catch (JsonException)
            {
            }

            return new LogInResponse
            {
                Success = false,
                Message = string.IsNullOrWhiteSpace(error?.Message) ? "An unknown error occurred." : error.Message
            };
        }

        try
        {
            return await response.Content.ReadFromJsonAsync<LogInResponse>();
        }
        catch (JsonException)
        {
            return new LogInResponse { Success = false, Message = "Received an invalid login response." };
        }
    }

    public async Task<(UserModel? User, string? Error)> SignupAsync(SignupRequest request)
    {
        var response = await ApiClient.Client.PostAsJsonAsync("api/auth/signup", request);

        if (!response.IsSuccessStatusCode)
        {
            ErrorResponse? error = null;
            try
            {
                error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            }
            catch (JsonException)
            {
            }

            return (null, string.IsNullOrWhiteSpace(error?.Message) ? "An unknown error occurred." : error.Message);
        }

        try
        {
            return (await response.Content.ReadFromJsonAsync<UserModel>(), null);
        }
        catch (JsonException)
        {
            return (null, "Received an invalid signup response.");
        }
    }

    public async Task<bool> UpdatePasswordAsync(UpdatePasswordRequest request)
    {
        var response = await ApiClient.Client.PatchAsJsonAsync("api/auth/update-password", request);

        return response.IsSuccessStatusCode;
    }
}