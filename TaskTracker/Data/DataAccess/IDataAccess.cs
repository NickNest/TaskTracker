namespace TaskTracker.Data.DataAccess;

public interface IDataAccess
{
    public Task<string> GetSavedDataAsync();
    public Task SaveDataAsync(string data);
}