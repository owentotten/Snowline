using System.Text.Json;
using Snowline.Models;

namespace Snowline.Services;

public sealed class ResortStore
{
    private readonly object gate = new();
    private readonly string path;

    public ResortStore(IWebHostEnvironment environment)
    {
        path = Path.Combine(environment.ContentRootPath, "App_Data", "resorts.json");
    }

    public List<Resort> List()
    {
        lock (gate)
            return Read().OrderBy(resort => resort.Name).ToList();
    }

    public Resort? Find(Guid id) => List().Find(resort => resort.Id == id);

    public void Add(Resort resort)
    {
        lock (gate)
        {
            var resorts = Read();
            resort.Id = Guid.NewGuid();
            resorts.Add(resort);
            Write(resorts);
        }
    }

    public bool Update(Guid id, Resort resort)
    {
        lock (gate)
        {
            var resorts = Read();
            var index = resorts.FindIndex(item => item.Id == id);
            if (index < 0)
                return false;

            resort.Id = id;
            resorts[index] = resort;
            Write(resorts);
            return true;
        }
    }

    public bool Delete(Guid id)
    {
        lock (gate)
        {
            var resorts = Read();
            if (resorts.RemoveAll(resort => resort.Id == id) == 0)
                return false;

            Write(resorts);
            return true;
        }
    }

    private List<Resort> Read()
    {
        if (!File.Exists(path))
        {
            return
            [
                new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Name = "Killington", Location = "Killington, Vermont", Latitude = 43.6264, Longitude = -72.7963 },
                new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Name = "Sunday River", Location = "Newry, Maine", Latitude = 44.4734, Longitude = -70.8569 },
                new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Name = "Copper Mountain", Location = "Copper Mountain, Colorado", Latitude = 39.5019, Longitude = -106.1544 }
            ];
        }

        return JsonSerializer.Deserialize<List<Resort>>(File.ReadAllText(path))
            ?? throw new InvalidDataException("The resort data file is empty.");
    }

    private void Write(List<Resort> resorts)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporaryPath = path + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(resorts, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temporaryPath, path, overwrite: true);
    }
}
