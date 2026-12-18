using WinServices.Api.Application.DTOs;
using WinServices.Api.Domain.Entities;

namespace WinServices.Api.Application.Mapping;

/// <summary>
/// Métodos de extensión simples para mapear entre Entidades de Dominio y DTOs.
/// </summary>
public static class ClienteMapper
{
    public static ClienteDto ToDto(this Cliente cliente) => new(
        cliente.Id,
        cliente.TipoDocumento,
        cliente.NumeroDocumento,
        cliente.RazonSocial,
        cliente.Segmento,
        cliente.Correo,
        cliente.CreatedAt,
        cliente.UpdatedAt
    );

    public static IEnumerable<ClienteDto> ToDtoList(this IEnumerable<Cliente> clientes) =>
        clientes.Select(e => e.ToDto());
}
