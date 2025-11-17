using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

// Define a simple interface for entities with an Id
public interface IEntity
{
    int Id { get; set; }
}

// Example entity for demonstration
public class TodoItem : IEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsCompleted { get; set; }
}

// Generic repository that uses a JSON file to persist data
public class JsonRepository<T> where T : IEntity
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
    private List<T>? _items;

    public JsonRepository(string filePath)
    {
        _filePath = filePath;
    }

    private async Task LoadAsync()
    {
        if (_items != null) return;

        if (File.Exists(_filePath))
        {
            using FileStream stream = File.OpenRead(_filePath);
            _items = await JsonSerializer.DeserializeAsync<List<T>>(stream) ?? new();
        }
        else
        {
            _items = new();
        }
    }

    private async Task SaveAsync()
    {
        if (_items == null) return;
        using FileStream stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, _items, _jsonOptions);
    }

    public async Task<List<T>> GetAllAsync()
    {
        await LoadAsync();
        return new List<T>(_items!);
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        await LoadAsync();
        return _items!.FirstOrDefault(i => i.Id == id);
    }

    public async Task AddAsync(T item)
    {
        await LoadAsync();
        if (_items!.Any(i => i.Id == item.Id))
            throw new InvalidOperationException($"An item with Id {item.Id} already exists.");
        _items.Add(item);
        await SaveAsync();
    }

    public async Task UpdateAsync(T item)
    {
        await LoadAsync();
        var index = _items!.FindIndex(i => i.Id == item.Id);
        if (index == -1) throw new InvalidOperationException($"Item with Id {item.Id} not found.");
        _items[index] = item;
        await SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await LoadAsync();
        var item = _items!.FirstOrDefault(i => i.Id == id);
        if (item != null)
        {
            _items.Remove(item);
            await SaveAsync();
        }
    }
}

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Demostración de CRUD usando un archivo JSON.");

        var repo = new JsonRepository<TodoItem>("data.json");

        // Insert sample records
        await repo.AddAsync(new TodoItem { Id = 1, Title = "Comprar leche", IsCompleted = false });
        await repo.AddAsync(new TodoItem { Id = 2, Title = "Enviar email", IsCompleted = true });

        // Read all items
        var all = await repo.GetAllAsync();
        Console.WriteLine("Datos iniciales:");
        foreach (var item in all)
        {
            Console.WriteLine($"{item.Id}: {item.Title} (Completado: {item.IsCompleted})");
        }

        // Update one item
        var toUpdate = await repo.GetByIdAsync(1);
        if (toUpdate != null)
        {
            toUpdate.IsCompleted = true;
            await repo.UpdateAsync(toUpdate);
        }

        // Delete another
        await repo.DeleteAsync(2);

        // Read again
        var finalItems = await repo.GetAllAsync();
        Console.WriteLine("Datos después de las operaciones:");
        foreach (var item in finalItems)
        {
            Console.WriteLine($"{item.Id}: {item.Title} (Completado: {item.IsCompleted})");
        }

        Console.WriteLine("CRUD completado.");
    }
}
