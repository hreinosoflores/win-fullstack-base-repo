using System.Data;
using Dapper;
using WinServices.Api.Application.Interfaces;
using WinServices.Api.Domain.Entities;
using WinServices.Api.Infrastructure.Data;

namespace WinServices.Api.Infrastructure.Repositories;

/// <summary>
/// Repositorio de referencia utilizando Dapper + Stored Procedures sobre SQL Server.
/// Puedes guiarte de esta estructura para implementar los repositorios de tu evaluación.
/// </summary>
public sealed class ClienteRepository : BaseRepository, IClienteRepository
{
    public ClienteRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }


    public async Task<IEnumerable<Cliente>> ClienteBuscar(string termino, int limite, CancellationToken cancellationToken = default)
    {
        using var connection = ConnectionFactory.CreateConnection();
        var parameters = new
        {
            Termino = termino,
            Limite = limite
        };
        return await connection.QueryAsync<Cliente>(
            new CommandDefinition(
                "dbo.usp_Cliente_Buscar",
                parameters,
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken
            )
        );
    }


}
