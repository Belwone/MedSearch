using MedSearch.Core;
using Xunit;

namespace MedSearch.Tests;

public class MedicineFileStorageTests
{
    //Проверяет правильность сохранения и загрузки списка лекарств в JSON-файл
    [Fact]
    public void Save_AndLoad_ReturnsSavedMedicines()
    {
        string directory = CreateTemporaryDirectory();

        try
        {
            string filePath = Path.Combine(directory, "medicines.json");
            MedicineFileStorage storage = new MedicineFileStorage(filePath);
            List<Medicine> medicines = new List<Medicine>
            {
                new Medicine("Парацетамол", "Парацетамол", "Озон",
                    "таблетки", 75m, false, "от боли и температуры")
            };

            storage.Save(medicines);
            List<Medicine> loaded = storage.Load();

            Assert.Single(loaded);
            Assert.Equal("Парацетамол", loaded[0].Name);
            Assert.Equal(75m, loaded[0].Price);
            Assert.Equal("от боли и температуры", loaded[0].Purpose);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    // Тест проверяет, что метод Load() возвращает пустой список,
    // если JSON-файл не существует.
    [Fact]
    public void Load_WhenFileDoesNotExist_ReturnsEmptyList()
    {
        string directory = CreateTemporaryDirectory();

        try
        {
            string filePath = Path.Combine(directory, "missing.json");
            MedicineFileStorage storage = new MedicineFileStorage(filePath);

            List<Medicine> loaded = storage.Load();

            Assert.Empty(loaded);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    // Тест проверяет, что метод Load() возвращает пустой список,
    // если JSON-файл содержит пустой массив.
    [Fact]
    public void Load_WhenJsonContainsEmptyArray_ReturnsEmptyList()
    {
        string directory = CreateTemporaryDirectory();

        try
        {
            string filePath = Path.Combine(directory, "medicines.json");
            File.WriteAllText(filePath, "[]");
            MedicineFileStorage storage = new MedicineFileStorage(filePath);

            List<Medicine> loaded = storage.Load();

            Assert.Empty(loaded);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    // Приватный статический метод для создания временной папки,
    // которая используется во время выполнения тестов.
    private static string CreateTemporaryDirectory()
    {
        string directory = Path.Combine(
            Path.GetTempPath(),
            "MedSearchTests_" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(directory);
        return directory;
    }
}
