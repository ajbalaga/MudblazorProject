using System.Data;
using System.Data.SqlClient;
using Dapper;
namespace UWContracts.Server.Data;

public abstract class SqlDataAccess
{
    protected readonly string ConnectionString;

    protected SqlDataAccess(string connectionString)
    {
        ConnectionString = connectionString;
    }
    
    public virtual async Task<List<T>> LoadDataAsync<T, TU>(string storedProc, TU parameters)
    {
        using IDbConnection connection = new SqlConnection(ConnectionString);
        var data = await connection.QueryAsync<T>(storedProc, parameters,
            commandType: CommandType.StoredProcedure);

        return data.ToList();
    }
    
    public virtual async Task<T> LoadDataAsync2<T, TU>(string storedProc, TU parameters)
    {
        using IDbConnection connection = new SqlConnection(ConnectionString);
        var data = await connection.QueryFirstOrDefaultAsync<T>(storedProc, parameters, commandType: CommandType.StoredProcedure);

        return data;
    }

    public virtual async Task<int> ExecuteStoredProcedureAsync<TU>(string storedProc, TU parameters)
    {
        using IDbConnection connection = new SqlConnection(ConnectionString);
        var dynamicParameters = new DynamicParameters(parameters);
        dynamicParameters.Add("ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

        await connection.ExecuteAsync(storedProc, dynamicParameters, commandType: CommandType.StoredProcedure);

        return dynamicParameters.Get<int>("ReturnValue");
    }

    public virtual async void SaveData<T>(string storedProc, T parameters)
    {
        using IDbConnection connection = new SqlConnection(ConnectionString);
        var res = await connection.ExecuteAsync(storedProc, parameters, null,
            null, CommandType.StoredProcedure);
        var x = 0;
    }
    
}