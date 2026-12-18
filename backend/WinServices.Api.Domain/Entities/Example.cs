namespace WinServices.Api.Domain.Entities;

// TODO: Reemplaza esta entidad de ejemplo con tu entidad de dominio real.
// El ejemplo usa almacenamiento en memoria (sin BD), por lo que no depende de Dapper.
public sealed class Example : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;

    public static Example Create(string nombre, string categoria)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        return new Example { Nombre = nombre, Categoria = categoria };
    }

    public void Update(string nombre, string categoria)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        Nombre = nombre;
        Categoria = categoria;
        UpdatedAt = DateTime.UtcNow;
    }
}
