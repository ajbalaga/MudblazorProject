using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using UWContracts.Server.Models;

namespace UWContracts.Server.Data;

public class JupiterDataAccess(IConfiguration configuration)
    : SqlDataAccess(configuration.GetConnectionString("Jupiter")), IJupiterDataAccess
{
    public async Task<List<HeadersContacts>> LoadHeaderDataAsync()
    {
        using (IDbConnection connection = new SqlConnection(ConnectionString))
        {
            var headers = await connection
                .QueryAsync<HeadersContacts>
                ("spHeadersAndContacts_GetAll",
                    commandType: CommandType.StoredProcedure);

            return headers.ToList();
        }
    }
}