using WinServices.Api.Domain.Entities;

namespace WinServices.Api.Application.Interfaces;

/// <summary>
/// Contrato de repositorio de ejemplo para mostrar la conexión entre Application e Infrastructure.
/// </summary>
public interface IClienteRepository
{
    Task<IEnumerable<Cliente>> ClienteBuscar(string termino, int limite, CancellationToken cancellationToken = default);
}
