using MedSearch.Core;
using Xunit;

namespace MedSearch.Tests;

public class SearchServiceTests
{

    // Приватный метод для создания объекта SearchService,
    // который используется в тестах для проверки поиска лекарств.
    private SearchService CreateService()
    {
        List<Medicine> medicines = new List<Medicine>
        {
            new Medicine("Нурофен", "Ибупрофен", "Рекитт", "таблетки", 289m, false),
            new Medicine("Ибупрофен", "Ибупрофен", "Озон", "таблетки", 115m, false),
            new Medicine("Цефтриаксон", "Цефтриаксон", "Биосинтез", "уколы", 95m, true)
        };

        return new SearchService(medicines);
    }

    // Тест проверяет, что поиск лекарства по части названия
    // правильно находит нужный препарат.
    [Fact]
    public void Search_ByName_FindsMedicine()
    {
        SearchService service = CreateService();

        List<Medicine> result = service.Search(name: "нуро");

        Assert.Single(result);
        Assert.Equal("Нурофен", result[0].Name);
    }

    // Выполняем поиск лекарств по действующему веществу
    [Fact]
    public void Search_BySubstance_FindsBothMedicines()
    {
        SearchService service = CreateService();

        List<Medicine> result = service.Search(substance: "ибупрофен");

        Assert.Equal(2, result.Count);
    }

    // Тест проверяет, что поиск лекарств по диапазону цен
    // возвращает препараты, отсортированные от самой низкой цены к самой высокой.
    [Fact]
    public void Search_ByPrice_ReturnsCheapestFirst()
    {
        SearchService service = CreateService();

        List<Medicine> result = service.Search(
            minPrice: 100m,
            maxPrice: 300m,
            sortOrder: SortOrder.ByPriceAscending);

        Assert.Equal("Ибупрофен", result[0].Name);
        Assert.Equal("Нурофен", result[1].Name);
    }

    // Тест проверяет, что при использовании нескольких условий поиска
    // одновременно лекарство должно соответствовать всем условиям.
    [Fact]
    public void Search_CombinesConditionsWithAnd()
    {
        SearchService service = CreateService();

        List<Medicine> result = service.Search(
            substance: "ибупрофен",
            manufacturer: "озон");

        Assert.Single(result);
        Assert.Equal("Ибупрофен", result[0].Name);
    }

    // Тест проверяет, что метод FindAnalogs() находит аналоги лекарства
    // с таким же действующим веществом, но исключает само исходное лекарство.
    [Fact]
    public void FindAnalogs_ReturnsSameSubstanceExceptOriginal()
    {
        SearchService service = CreateService();
        Medicine original = service.GetAll()[0];

        List<Medicine> result = service.FindAnalogs(original);

        Assert.Single(result);
        Assert.Equal("Ибупрофен", result[0].Name);
    }

    // Тест проверяет, что после добавления нового лекарства
    // количество препаратов в каталоге увеличивается на один.
    [Fact]
    public void Add_IncreasesCatalogSize()
    {
        SearchService service = CreateService();
        int oldCount = service.GetAll().Count;

        service.Add(new Medicine("Аспирин", "Ацетилсалициловая кислота",
            "Байер", "таблетки", 150m, false));

        Assert.Equal(oldCount + 1, service.GetAll().Count);
    }

    // Тест проверяет, что при создании лекарства с пустым названием
    // программа вызывает исключение ArgumentException.
    [Fact]
    public void Medicine_WithEmptyName_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Medicine("", "Вещество", "Производитель",
                "таблетки", 100m, false));
    }

    // Тест проверяет, что поиск правильно находит лекарства
    // по их назначению (для чего применяется лекарство).
    [Fact]
    public void Search_ByPurpose_FindsMedicine()
    {
        SearchService service = new SearchService(new List<Medicine>
        {
            new Medicine("Амбробене", "Амброксол", "Меркле", "сироп", 320m, false, "от кашля"),
            new Medicine("Парацетамол", "Парацетамол", "Озон", "таблетки", 75m, false, "от температуры")
        });

        List<Medicine> result = service.Search(purpose: "кашля");

        Assert.Single(result);
        Assert.Equal("Амбробене", result[0].Name);
    }

    // Тест проверяет, что метод RemoveByName() правильно удаляет лекарство
    // из каталога по его названию.
    [Fact]
    public void RemoveByName_RemovesMedicine()
    {
        SearchService service = CreateService();

        bool removed = service.RemoveByName("Нурофен");

        Assert.True(removed);
        Assert.DoesNotContain(service.GetAll(), m => m.Name == "Нурофен");
    }


    // Тест проверяет, что поиск по цене включает оба граничных значения:
    // минимальную и максимальную цену.
    [Fact]
    public void Search_ByPrice_IncludesBothBoundaryValues()
    {
        SearchService service = new SearchService(new List<Medicine>
        {
            new Medicine("Дешёвый", "Вещество 1", "Производитель", "таблетки", 99m, false),
            new Medicine("Минимальная граница", "Вещество 2", "Производитель", "таблетки", 100m, false),
            new Medicine("Внутри диапазона", "Вещество 3", "Производитель", "таблетки", 150m, false),
            new Medicine("Максимальная граница", "Вещество 4", "Производитель", "таблетки", 200m, false),
            new Medicine("Дорогой", "Вещество 5", "Производитель", "таблетки", 201m, false)
        });

        List<Medicine> result = service.Search(minPrice: 100m, maxPrice: 200m);

        Assert.Equal(3, result.Count);
        Assert.Contains(result, medicine => medicine.Name == "Минимальная граница");
        Assert.Contains(result, medicine => medicine.Name == "Внутри диапазона");
        Assert.Contains(result, medicine => medicine.Name == "Максимальная граница");
        Assert.DoesNotContain(result, medicine => medicine.Name == "Дешёвый");
        Assert.DoesNotContain(result, medicine => medicine.Name == "Дорогой");
    }

}
