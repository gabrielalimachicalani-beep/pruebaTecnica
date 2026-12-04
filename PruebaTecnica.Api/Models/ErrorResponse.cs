namespace PruebaTecnica.Api.Models;

/// <summary>Cuerpo de todas las respuestas de error de la API.</summary>
/// <param name="Error">Mensaje que explica qué salió mal.</param>
public record ErrorResponse(string Error);