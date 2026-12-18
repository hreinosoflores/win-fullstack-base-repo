namespace WinServices.Api.Application.DTOs;

public sealed record ExampleDto(
    int Id,
    string Nombre,
    string? Categoria,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
