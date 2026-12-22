namespace MedSearch.Core;

// Один объект описывает один препарат.
public class Medicine
{
    public string Name { get; set; }
    public string ActiveSubstance { get; set; }
    public string Manufacturer { get; set; }
    public string Form { get; set; }
    public decimal Price { get; set; }
    public bool RequiresPrescription { get; set; }
    public string Purpose { get; set; }

    public Medicine(string name, string activeSubstance, string manufacturer,
                    string form, decimal price, bool requiresPrescription, string purpose = "")
    {

        // Проверяем, является ли переменная name(activeSubstance) пустой, равной null или содержащей только пробелы.
        // Метод string.IsNullOrWhiteSpace() возвращает true, если название отсутствует
        // или в нём нет ни одного значимого символа.
        // Это необходимо, чтобы запретить создание препарата без названия.

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название не может быть пустым.");

        if (string.IsNullOrWhiteSpace(activeSubstance))
            throw new ArgumentException("Действующее вещество не может быть пустым.");

        if (price <= 0)
            throw new ArgumentException("Цена должна быть больше нуля.");

        Name = name;
        ActiveSubstance = activeSubstance;
        Manufacturer = manufacturer;
        Form = form;
        Price = price;
        RequiresPrescription = requiresPrescription;
        Purpose = purpose;
    }

    public override string ToString()
    {
        string prescription = RequiresPrescription ? "по рецепту" : "без рецепта";
        return $"{Name} | {ActiveSubstance} | {Form} | {Price:F2} руб. | {Purpose} | {prescription}";
    }
}
