using System.Net;
using System.Text;

namespace PruebaTecnica.Tests.Helpers;

/// <summary>Simula las respuestas de un servidor HTTP para probar el cliente sin internet.</summary>
public sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> _respuesta;

    public HttpRequestMessage? UltimaPeticion { get; private set; }

    public FakeHttpMessageHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> respuesta) =>
        _respuesta = respuesta;

    public static FakeHttpMessageHandler Responde(HttpStatusCode estado, string contenido) =>
        new(_ => Task.FromResult(new HttpResponseMessage(estado)
        {
            Content = new StringContent(contenido, Encoding.UTF8, "application/json")
        }));

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        UltimaPeticion = request;
        return _respuesta(request);
    }
}