using System.Text.Json.Serialization;

namespace UserManagementAPI.Models;

/// <summary>Standard JSON error envelope for middleware and simple API errors.</summary>
public sealed class ApiErrorResponse
{
    [JsonPropertyName("error")]
    public string Error { get; init; } = string.Empty;

    public ApiErrorResponse(string error) => Error = error;
}
