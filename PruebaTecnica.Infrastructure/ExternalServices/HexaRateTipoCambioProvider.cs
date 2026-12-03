using System.Net.Http.Json;
using System.Text.Json;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Exceptions;
using PruebaTecnica.Application.Interfaces;

namespace PruebaTecnica.Infrastructure.ExternalServices;

public class HexaRateTipoCambioProvider : ITipoCambioProvider
{
    private readonly HttpClient _http;

    public HexaRateTipoCambioProvider(HttpClient http) => _http = http;

    public async Task<TipoCambioResponse> ObtenerTipoCambioAsync(
        string monedaBase, string monedaDestino, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _http.GetAsync(
                $"api/rates/{monedaBase}/{monedaDestino}/latest", cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new TipoCambioNoDisponibleException(
                    $"El proveedor de tipo de cambio respondió con el estado {(int)response.StatusCode}.");

            var body = await response.Content
                .ReadFromJsonAsync<HexaRateResponse>(cancellationToken: cancellationToken);

            if (body?.Data is null || body.Data.Mid <= 0)
                throw new TipoCambioNoDisponibleException(
                    "El proveedor de tipo de cambio devolvió una respuesta inválida.");

            var data = body.Data;
            var tasa = data.Unit > 0 ? data.Mid / data.Unit : data.Mid;

            return new TipoCambioResponse(
                data.Base, data.Target, tasa, data.Timestamp, "HexaRate");
        }
        catch (HttpRequestException ex)
        {
            throw new TipoCambioNoDisponibleException(
                "No se pudo contactar al proveedor de tipo de cambio.", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TipoCambioNoDisponibleException(
                "El proveedor de tipo de cambio tardó demasiado en responder.", ex);
        }
        catch (JsonException ex)
        {
            throw new TipoCambioNoDisponibleException(
                "El proveedor de tipo de cambio devolvió datos con un formato inesperado.", ex);
        }
    }
}