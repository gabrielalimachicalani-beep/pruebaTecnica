using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Domain.Entities;

namespace PruebaTecnica.Application.Services;

public class IngresoService : IIngresoService
{
    private readonly IIngresoRepository _repository;

    public IngresoService(IIngresoRepository repository) => _repository = repository;

    public async Task<IngresoResponse> RegistrarAsync(RegistrarIngresoRequest request)
    {
        var ingreso = new Ingreso(
            request.Monto, request.Descripcion, request.Fecha, request.Origen, request.Moneda);

        await _repository.AgregarAsync(ingreso);

        return new IngresoResponse(
            ingreso.Id, ingreso.Monto, ingreso.Descripcion,
            ingreso.Fecha, ingreso.Origen, ingreso.Moneda);
    }
}