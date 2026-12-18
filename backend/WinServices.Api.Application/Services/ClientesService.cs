using FluentValidation;
using Microsoft.Extensions.Logging;
using WinServices.Api.Application.Common;
using WinServices.Api.Application.DTOs;
using WinServices.Api.Application.Interfaces;
using WinServices.Api.Application.Mapping;
using WinServices.Api.Domain.Entities;

namespace WinServices.Api.Application.Services;

/// <summary>
/// Servicio de aplicación de referencia: valida con FluentValidation, coordina con el
/// repositorio inyectado (IClientesRepository) y retorna Result&lt;T&gt;.
/// </summary>
public sealed class ClientesService : IClientesService
{
    private readonly IClienteRepository _repository;

    public ClientesService(
        IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<IEnumerable<ClienteDto>>> BuscarAsync(
        string termino, int limite, CancellationToken ct)
    {
        if (termino.Length < 3)
        {
            return Result<IEnumerable<ClienteDto>>.Failure("Término debe se mayor a 3 caracteres");
        }

        var all = await _repository.ClienteBuscar(termino, limite, ct);
        return Result<IEnumerable<ClienteDto>>.Success(all.ToDtoList());
    }
}
