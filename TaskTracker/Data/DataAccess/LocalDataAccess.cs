using System.Text.Json;

namespace TaskTracker.Data.DataAccess;

public class LocalDataAccess: IDataAccess
{
    private static readonly string Path = System.IO.Path.Combine(AppContext.BaseDirectory, "SavedData/tasksData.json");
    
    public async Task<string> GetSavedDataAsync()
    {
        if (!File.Exists(Path))
        {
            Console.WriteLine("[LocalDataAccess]: tasksData.json not found, creating empty..]");
            return "";
        }
        
        return await File.ReadAllTextAsync(Path);
    }

    public async Task SaveDataAsync(string data)
    {
        await File.WriteAllTextAsync(Path, data);
    }
}