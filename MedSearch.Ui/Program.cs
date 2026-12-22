using MedSearch.Ui;
using MedSearch.Core;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// JSON-файл находится в папке Data рядом с запускаемой программой.
string dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "medicines.json");
MedicineFileStorage storage = new MedicineFileStorage(dataPath);

bool dataFileExists = File.Exists(dataPath);
List<Medicine> medicines = storage.Load();

// Начальный каталог создаётся только при первом запуске, когда JSON-файла ещё нет.
// Если пользователь удалил все препараты, пустой каталог сохранится и после перезапуска.
if (!dataFileExists)
{
    medicines = new List<Medicine>
    {
        new Medicine("Нурофен", "Ибупрофен", "Рекитт", "таблетки", 289m, false, "от боли и температуры"),
        new Medicine("Ибупрофен", "Ибупрофен", "Фармстандарт", "таблетки", 115m, false, "от боли и температуры"),
        new Medicine("Парацетамол", "Парацетамол", "Фармстандарт", "таблетки", 75m, false, "от боли и температуры"),
        new Medicine("Но-шпа", "Дротаверин", "Хиноин", "таблетки", 180m, false, "от спазмов"),
        new Medicine("Диклофенак", "Диклофенак", "Озон", "мазь", 210m, false, "от боли в суставах"),
        new Medicine("Цефтриаксон", "Цефтриаксон", "Биосинтез", "инъекции", 95m, true, "антибактериальное средство"),
        new Medicine("Амбробене", "Амброксол", "Меркле", "сироп", 320m, false, "от кашля")
    };
    storage.Save(medicines);
}

SearchService service = new SearchService(medicines);
ConsoleMenu menu = new ConsoleMenu(service, storage);
menu.Run();
