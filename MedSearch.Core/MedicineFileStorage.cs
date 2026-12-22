using System.Text.Json;

namespace MedSearch.Core;

// Отвечает за чтение и запись каталога в JSON-файл.
public class MedicineFileStorage
{
    private readonly string _filePath;

    // Конструктор класса MedicineFileStorage.
    public MedicineFileStorage(string filePath)
    {
        // Благодаря этому другие методы класса, например Load() и Save(),
        // смогут использовать один и тот же путь для чтения и записи данных.
        _filePath = filePath;
    }

    public List<Medicine> Load()
    {
        if (!File.Exists(_filePath))
            return new List<Medicine>();

        // Считываем всё содержимое JSON-файла и сохраняем его в строковую переменную json.
        // File.ReadAllText() читает текст из файла целиком.
        // Преобразуем JSON-текст в список объектов Medicine.
        // JsonSerializer.Deserialize<List<Medicine>>() выполняет десериализацию:
        // преобразует сохранённые в файле данные обратно в объекты C#.
        // Оператор ?? проверяет результат десериализации:
        // если он равен null, вместо него возвращается новый пустой список.
        // Таким образом, метод всегда возвращает список, а не null.
        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Medicine>>(json) ?? new List<Medicine>();
    }

    public void Save(List<Medicine> medicines)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            // Включаем форматирование JSON с отступами и переносами строк.
            // Благодаря этому файл будет удобно читать человеку.
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(medicines, options);
        File.WriteAllText(_filePath, json);
    }
}
