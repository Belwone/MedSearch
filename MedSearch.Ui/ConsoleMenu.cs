using MedSearch.Core;

namespace MedSearch.Ui;

public class ConsoleMenu
{
    private readonly SearchService _service;
    private readonly MedicineFileStorage _storage;

    public ConsoleMenu(SearchService service, MedicineFileStorage storage)
    {
        _service = service;
        _storage = storage;
    }

    public void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== MedSearch ===");
            Console.WriteLine("1. Показать весь каталог");
            Console.WriteLine("2. Поиск по названию");
            Console.WriteLine("3. Поиск по действующему веществу");
            Console.WriteLine("4. Расширенный поиск (в том числе по цене и назначению)");
            Console.WriteLine("5. Найти аналоги");
            Console.WriteLine("6. Добавить препарат");
            Console.WriteLine("7. Удалить препарат");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1": Show(_service.GetAll()); break;
                case "2":
                    Console.Write("Введите часть названия: ");
                    Show(_service.Search(name: Console.ReadLine()));
                    break;
                case "3":
                    Console.Write("Введите действующее вещество: ");
                    Show(_service.Search(substance: Console.ReadLine()));
                    break;
                case "4": AdvancedSearch(); break;
                case "5": FindAnalogs(); break;
                case "6": AddMedicine(); break;
                case "7": RemoveMedicine(); break;
                case "0": isRunning = false; break;
                default: Console.WriteLine("Такого пункта нет. Попробуйте ещё раз."); break;
            }
        }

        Console.WriteLine("Программа завершена.");
    }

    private void AdvancedSearch()
    {
        Console.WriteLine("Оставьте поле пустым, если не хотите учитывать его.");
        Console.Write("Название: ");
        string? name = ReadOptional();
        Console.Write("Действующее вещество: ");
        string? substance = ReadOptional();
        Console.Write("Производитель: ");
        string? manufacturer = ReadOptional();
        Console.Write("Форма выпуска: ");
        string? form = ReadOptional();
        Console.Write("Назначение (например, от кашля): ");
        string? purpose = ReadOptional();
        Console.Write("Минимальная цена: ");
        decimal? minPrice = ReadOptionalPrice();
        Console.Write("Максимальная цена: ");
        decimal? maxPrice = ReadOptionalPrice();

        Console.Write("Только по рецепту? (д/н/Enter — не важно): ");
        string? answer = Console.ReadLine()?.Trim().ToLower();
        bool? prescription = answer switch
        {
            "д" or "да" => true,
            "н" or "нет" => false,
            _ => null
        };

        Console.WriteLine("Сортировка: 1 — по названию, 2 — дешевле сначала, 3 — дороже сначала");
        Console.Write("Ваш выбор: ");
        string? sortAnswer = Console.ReadLine();
        SortOrder sort = sortAnswer switch
        {
            "2" => SortOrder.ByPriceAscending,
            "3" => SortOrder.ByPriceDescending,
            _ => SortOrder.ByName
        };

        if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            (minPrice, maxPrice) = (maxPrice, minPrice);

        List<Medicine> result = _service.Search(
            name, substance, manufacturer, form, minPrice, maxPrice, prescription, sort, purpose);
        Show(result);
    }

    //Trim() — это метод C#, который удаляет лишние пробелы в начале и конце строки
    //StringComparison — это перечисление (enum) в C#, которое определяет правила сравнения двух строк.
    private void FindAnalogs()
    {
        List<Medicine> all = _service.GetAll();
        Show(all);
        Console.Write("Введите точное название препарата: ");
        string? name = Console.ReadLine();
        Medicine? original = all.FirstOrDefault(m =>
            m.Name.Equals(name?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (original == null)
        {
            Console.WriteLine("Препарат не найден.");
            return;
        }
        Console.WriteLine($"\nАналоги для {original.Name}:");
        Show(_service.FindAnalogs(original));
    }

    private void AddMedicine()
    {
        try
        {
            Console.Write("Название: ");
            string name = ReadRequired();
            Console.Write("Действующее вещество: ");
            string substance = ReadRequired();
            Console.Write("Производитель: ");
            string manufacturer = ReadRequired();
            Console.Write("Форма выпуска: ");
            string form = ReadRequired();
            Console.Write("Назначение: ");
            string purpose = ReadRequired();
            Console.Write("Цена: ");
            if (!decimal.TryParse(Console.ReadLine()?.Replace(',', '.'),
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal price) || price <= 0)
            {
                Console.WriteLine("Цена введена неправильно.");
                return;
            }
            Console.Write("Отпускается по рецепту? (д/н): ");
            string? answer = Console.ReadLine()?.Trim().ToLower();
            bool prescription = answer == "д" || answer == "да";

            Medicine medicine = new Medicine(name, substance, manufacturer, form, price, prescription, purpose);
            _service.Add(medicine);
            _storage.Save(_service.GetAll());
            Console.WriteLine("Препарат добавлен и сохранён в JSON-файл.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Не удалось добавить препарат: {ex.Message}");
        }
    }

    private void RemoveMedicine()
    {
        Show(_service.GetAll());
        Console.Write("Введите точное название препарата для удаления: ");
        string? name = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Название не введено.");
            return;
        }

        if (_service.RemoveByName(name))
        {
            _storage.Save(_service.GetAll());
            Console.WriteLine("Препарат удалён и изменения сохранены в JSON-файл.");
        }
        else
        {
            Console.WriteLine("Препарат с таким названием не найден.");
        }
    }

    private static void Show(List<Medicine> medicines)
    {
        if (medicines.Count == 0)
        {
            Console.WriteLine("Ничего не найдено.");
            return;
        }
        foreach (Medicine medicine in medicines)
            Console.WriteLine(medicine);
        Console.WriteLine($"Всего найдено: {medicines.Count}");
    }

    private static string? ReadOptional()
    {
        string? value = Console.ReadLine();
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static decimal? ReadOptionalPrice()
    {
        string? value = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (decimal.TryParse(value.Replace(',', '.'),
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out decimal price) && price >= 0)
            return price;
        Console.WriteLine("Цена не распознана, это условие будет пропущено.");
        return null;
    }

    private static string ReadRequired()
    {
        while (true)
        {
            string? value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            Console.Write("Поле не должно быть пустым. Повторите ввод: ");
        }
    }
}
