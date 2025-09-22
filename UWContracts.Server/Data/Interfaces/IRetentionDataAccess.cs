namespace UWContracts.Server.Data;

public interface IRetentionDataAccess
{
    Task<List<T>> LoadDataAsync<T, U>(string storedProc, U parameters);
    Task<T> LoadDataAsync2<T, TU>(string storedProc, TU parameters);
    Task<int> ExecuteStoredProcedureAsync<TU>(string storedProc, TU parameters);
    void SaveData<T>(string storedProc, T parameters);
}