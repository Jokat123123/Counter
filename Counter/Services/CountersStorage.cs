using System.Text.Json;
using Counter.Models;

namespace Counter.Services;

public static class CountersStorage
{
    private const string SaveFileName = "counters.json";

    public static void SaveCounters(List<CounterModel> counters)
    {
        string json = JsonSerializer.Serialize(counters);
        File.WriteAllText(Path.Combine(FileSystem.AppDataDirectory, SaveFileName), json);
    }

    public static List<CounterModel> LoadCounters()
    {
        string path = Path.Combine(FileSystem.AppDataDirectory, SaveFileName);

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<CounterModel>>(json) ?? new();
        }

        return new();
    }
}
