using System.Text.Json.Serialization;

namespace PruebaTecnica.Infrastructure.ExternalServices;

internal sealed class HexaRateResponse
{
    [JsonPropertyName("status_code")]
    public int StatusCode { get; set; }

    [JsonPropertyName("data")]
    public HexaRateData? Data { get; set; }
}

internal sealed class HexaRateData
{
    [JsonPropertyName("base")]
    public string Base { get; set; } = string.Empty;

    [JsonPropertyName("target")]
    public string Target { get; set; } = string.Empty;

    [JsonPropertyName("mid")]
    public decimal Mid { get; set; }

    [JsonPropertyName("unit")]
    public decimal Unit { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTimeOffset Timestamp { get; set; }
}