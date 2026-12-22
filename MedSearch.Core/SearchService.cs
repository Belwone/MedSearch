namespace MedSearch.Core;

// Класс отвечает за список препаратов и все операции поиска.
public class SearchService
{
    private readonly List<Medicine> _medicines;

    public SearchService(List<Medicine> medicines)
    {
        _medicines = medicines;
    }

    // Возвращает копию каталога, чтобы внешний код не менял исходный список напрямую.
    public List<Medicine> GetAll()
    {
        return new List<Medicine>(_medicines);
    }

    // Добавляет препарат в текущий список каталога.
    public void Add(Medicine medicine)
    {
        _medicines.Add(medicine);
    }

    // Каждый непустой параметр становится дополнительным условием.
    // Все условия соединяются через И.
    public List<Medicine> Search(
        string? name = null,
        string? substance = null,
        string? manufacturer = null,
        string? form = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool? prescription = null,
        SortOrder sortOrder = SortOrder.ByName,
        string? purpose = null)
    {
        List<Medicine> result = new List<Medicine>();

        foreach (Medicine medicine in _medicines)
        {
            if (!string.IsNullOrWhiteSpace(name) &&
                !medicine.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                continue;

            if (!string.IsNullOrWhiteSpace(substance) &&
                !medicine.ActiveSubstance.Contains(substance, StringComparison.OrdinalIgnoreCase))
                continue;

            if (!string.IsNullOrWhiteSpace(manufacturer) &&
                !medicine.Manufacturer.Contains(manufacturer, StringComparison.OrdinalIgnoreCase))
                continue;

            if (!string.IsNullOrWhiteSpace(form) &&
                !medicine.Form.Contains(form, StringComparison.OrdinalIgnoreCase))
                continue;

            if (minPrice.HasValue && medicine.Price < minPrice.Value)
                continue;

            if (maxPrice.HasValue && medicine.Price > maxPrice.Value)
                continue;

            if (prescription.HasValue &&
                medicine.RequiresPrescription != prescription.Value)
                continue;

            if (!string.IsNullOrWhiteSpace(purpose) &&
                !medicine.Purpose.Contains(purpose, StringComparison.OrdinalIgnoreCase))
                continue;

            // Если препарат прошёл все проверки, добавляем его в результат.
            result.Add(medicine);
        }

        // Сортируем найденные препараты выбранным способом.
        switch (sortOrder)
        {
            // Сортируем список result по свойству Price в порядке возрастания.
            // OrderBy() располагает препараты от самой низкой цены к самой высокой.
            // ThenBy() дополнительно сортирует препараты с одинаковой ценой по названию.
            // ToList() преобразует результат сортировки обратно в список.
            case SortOrder.ByPriceAscending:
                result = result.OrderBy(m => m.Price).ThenBy(m => m.Name).ToList();
                break;

            case SortOrder.ByPriceDescending:
                result = result.OrderByDescending(m => m.Price).ThenBy(m => m.Name).ToList();
                break;

            default:
                result = result.OrderBy(m => m.Name).ToList();
                break;
        }

        return result;
    }

    // Удаляет препарат по точному названию. Возвращает true, если он был найден.
    public bool RemoveByName(string name)
    {
        Medicine? medicine = _medicines.FirstOrDefault(m =>
            m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (medicine == null)
            return false;

        _medicines.Remove(medicine);
        return true;
    }

    // Аналоги — препараты с тем же действующим веществом, кроме исходного.
    // Сначала показываем самые дешёвые.
    public List<Medicine> FindAnalogs(Medicine original)
    {
        return _medicines
            .Where(m => m != original &&
                        m.ActiveSubstance.Equals(original.ActiveSubstance,
                            StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Price)
            .ToList();
    }
}
