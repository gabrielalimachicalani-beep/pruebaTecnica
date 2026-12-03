namespace PruebaTecnica.Application.Exceptions;

public class TipoCambioNoDisponibleException : Exception
{
    public TipoCambioNoDisponibleException(string message) : base(message) { }

    public TipoCambioNoDisponibleException(string message, Exception inner)
        : base(message, inner) { }
}