using System.Text.Json;
using WebApi.Models;

namespace WebApi.Services;

public class ClienteService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOpts = new() { WriteIndented = true };

    public ClienteService()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "clientes.json");
    }

    public List<Cliente> GetAll()
    {
        if (!File.Exists(_filePath)) return [];
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Cliente>>(json) ?? [];
    }

    public Cliente? GetByDni(string dni)
      => GetAll().FirstOrDefault(c =>
          c.Dni.Equals(dni, StringComparison.OrdinalIgnoreCase));

    public bool Add(Cliente cliente)
    {
        var list = GetAll();
        if (list.Any(c => c.Dni.Equals(cliente.Dni, StringComparison.OrdinalIgnoreCase)))
            return false;
        list.Add(cliente);
        Save(list);
        return true;
    }

    public bool Delete(string dni)
    {
        var list = GetAll();
        var item = list.FirstOrDefault(c =>
            c.Dni.Equals(dni, StringComparison.OrdinalIgnoreCase));
        if (item is null) return false;
        list.Remove(item);
        Save(list);
        return true;
    }

    private void Save(List<Cliente> list)
      => File.WriteAllText(_filePath, JsonSerializer.Serialize(list, _jsonOpts));
}