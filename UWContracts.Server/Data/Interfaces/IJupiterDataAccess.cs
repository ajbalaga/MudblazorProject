using UWContracts.Server.Models;

namespace UWContracts.Server.Data;

public interface IJupiterDataAccess
{
    Task<List<T>> LoadDataAsync<T, U>(string storedProc, U parameters);

    void SaveData<T>(string storedProc, T parameters);

    Task<List<HeadersContacts>> LoadHeaderDataAsync();
}