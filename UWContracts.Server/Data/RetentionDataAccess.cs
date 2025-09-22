using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using UWContracts.Server.Models;

namespace UWContracts.Server.Data;

public class RetentionDataAccess(IConfiguration configuration)
    : SqlDataAccess(configuration.GetConnectionString("RetentionData")), IRetentionDataAccess
{
    
    // public async Task<List<UWContractRecord>> GetLoadCodes(string trustName, DateTime effectiveDate)
    // {
    //     using (IDbConnection connection = new SqlConnection(ConnectionString))
    //     {
    //         var p = new DynamicParameters();
    //         p.Add("@TrustName", trustName);
    //         p.Add("@EffectiveDate", effectiveDate);
    //         
    //         var LoadCodes = await connection
    //             .QueryAsync<UWContractRecord>
    //             ("sp_GetLoadCodes", p,
    //                 commandType: CommandType.StoredProcedure);
    //         
    //         return LoadCodes.ToList();
    //     }
    // }

}