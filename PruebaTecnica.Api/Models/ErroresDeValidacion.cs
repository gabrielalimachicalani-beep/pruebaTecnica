using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PruebaTecnica.Api.Models;

/// <summary>Convierte los errores de validación del modelo en un mensaje claro en español.</summary>
public static class ErroresDeValidacion
{
    public static string Resumir(ModelStateDictionary modelState)
    {
        var mensajes = modelState
            .Where(e => e.Value is { Errors.Count: > 0 })
            .SelectMany(e => e.Value!.Errors.Select(error => Traducir(e.Key, TextoDe(error))))
            .Distinct()
            .ToList();

        return mensajes.Count > 0 ? string.Join(" ", mensajes) : "La solicitud no es válida.";
    }

    private static string TextoDe(ModelError error) =>
        !string.IsNullOrWhiteSpace(error.ErrorMessage)
            ? error.ErrorMessage
            : error.Exception?.Message ?? string.Empty;

    private static string Traducir(string clave, string mensaje)
    {
        var campo = clave.Replace("$.", string.Empty).Trim('$', '.');

        if (campo.Equals("moneda", StringComparison.OrdinalIgnoreCase) ||
            mensaje.Contains("moneda", StringComparison.OrdinalIgnoreCase))
            return "Moneda no soportada. Valores permitidos: Bolivianos (BOB) o Dolares (USD).";

        if (mensaje.Contains("non-empty request body", StringComparison.OrdinalIgnoreCase))
            return "El cuerpo de la petición es obligatorio.";

        if (clave is "" or "$")
            return "El cuerpo de la petición no es un JSON válido.";

        if (mensaje.Contains("could not be converted", StringComparison.OrdinalIgnoreCase))
            return $"El valor del campo '{campo}' no tiene un formato válido.";

        if (mensaje.EndsWith("field is required.", StringComparison.OrdinalIgnoreCase))
            return $"El campo '{campo}' es obligatorio.";

        var longitud = Regex.Match(mensaje, @"maximum length of (\d+)");
        if (longitud.Success)
            return $"El campo '{campo}' admite como máximo {longitud.Groups[1].Value} caracteres.";

        return mensaje;
    }
}