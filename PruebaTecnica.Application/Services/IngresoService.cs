using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Domain.Entities;
using PruebaTecnica.Domain.Exceptions;

namespace PruebaTecnica.Application.Services;

public class IngresoService : IIngresoService
{
    private readonly IIngresoRepository _repository;

    public IngresoService(IIngresoRepository repository) => _repository = repository;

    public async Task<IngresoResponse> RegistrarAsync(RegistrarIngresoRequest request)
    {
        var ingreso = new Ingreso(
            request.UsuarioId, request.Monto, request.Descripcion,
            request.Fecha, request.Origen, request.Moneda);

        await _repository.AgregarAsync(ingreso);

        return ToResponse(ingreso);
    }

    public async Task<HistorialIngresosResponse> ObtenerHistorialAsync(string usuarioId)
    {
        var usuario = NormalizarUsuario(usuarioId);
        var ingresos = await _repository.ObtenerPorRangoAsync(usuario, null, null);

        return ToHistorial(usuario, ingresos);
    }

    public async Task<HistorialIngresosResponse> BuscarAsync(BuscarIngresosRequest request)
    {
        var usuario = NormalizarUsuario(request.UsuarioId);

        if (request.Desde.HasValue && request.Hasta.HasValue && request.Desde > request.Hasta)
            throw new DomainException("La fecha 'desde' no puede ser posterior a la fecha 'hasta'.");

        var ingresos = await _repository.ObtenerPorRangoAsync(usuario, request.Desde, request.Hasta);

        return ToHistorial(usuario, ingresos);
    }

    public async Task<IngresoResponse?> ConsultarAsync(ConsultarIngresoRequest request)
    {
        if (request.Id == Guid.Empty)
            throw new DomainException("El identificador del ingreso es obligatorio.");

        var usuario = NormalizarUsuario(request.UsuarioId);
        var ingreso = await _repository.ObtenerPorIdAsync(request.Id, usuario);

        return ingreso is null ? null : ToResponse(ingreso);
    }

    private static string NormalizarUsuario(string usuarioId)
    {
        if (string.IsNullOrWhiteSpace(usuarioId))
            throw new DomainException("El usuario es obligatorio.");

        return usuarioId.Trim().ToLowerInvariant();
    }

    private static HistorialIngresosResponse ToHistorial(string usuario, IReadOnlyList<Ingreso> ingresos)
    {
        var items = ingresos.Select(ToResponse).ToList();
        return new HistorialIngresosResponse(usuario, items.Count, items);
    }

    private static IngresoResponse ToResponse(Ingreso i) =>
        new(i.Id, i.UsuarioId, i.Monto, i.Descripcion, i.Fecha, i.Origen, i.Moneda);
}