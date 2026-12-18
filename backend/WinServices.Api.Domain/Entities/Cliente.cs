namespace WinServices.Api.Domain.Entities;

// TODO: Reemplaza esta entidad de ejemplo con tu entidad de dominio real.
// El ejemplo usa almacenamiento en memoria (sin BD), por lo que no depende de Dapper.
public sealed class Cliente : BaseEntity
{
    public string? TipoDocumento { get; set; }
    public string? NumeroDocumento { get; set; }
    public string? RazonSocial { get; set; }
    public string? Segmento { get; set; }
    public string? Correo { get; set; }

}
