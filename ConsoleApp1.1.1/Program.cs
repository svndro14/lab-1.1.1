using System;
using System.Collections.Generic;
using System.IO;

namespace Lab1_Amortization
{
    class Program
    {
        // Класс для представления основного средства
        class FixedAsset
        {
            public string Name { get; set; }          // наименование ОС
            public decimal InitialCost { get; set; }  // первоначальная стоимость
            public int UsefulLifeYears { get; set; }  // срок полезного использования (лет)

            public FixedAsset(string name, decimal cost, int years)
            {
                Name = name;
                InitialCost = cost;
                UsefulLifeYears = years;
            }

            // Годовая амортизация по линейному методу
            public decimal AnnualDepreciation => InitialCost / UsefulLifeYears;
        }

        static List<FixedAsset> assets = new List<FixedAsset>();
        static string dataFile = "fixed_assets.txt";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            ShowWelcomeMessage();
            LoadDataFromFile();

            bool running = true;
            while (running)
            {
                ShowMenu();
                string command = Console.ReadLine()?.Trim() ?? "";

                switch (command)
                {
                    case "1":
                        AddAsset();
                        break;

                    case "2":
                        ShowAllAssets();
                        break;

                    case "3":
                        ShowTotalAnnualDepreciation();
                        break;

                    case "4":
                        SaveDataToFile();
                        break;

                    case "5":
                        LoadDataFromFile();
                        break;

                    case "6":
                        ShowHelp();
                        break;

                    case "7":
                        Console.WriteLine("\nСпасибо за использование программы!");
                        Console.WriteLine("До свидания!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите '6' для справки.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey(true);
                }
            }
        }

        static void ShowWelcomeMessage()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("   ЛАБОРАТОРНАЯ РАБОТА 1   ЧАСТЬ 1");
            Console.WriteLine("   Расчёт амортизации основных средств (линейный метод)");
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("Добро пожаловать в программу!");
            Console.WriteLine("Здесь можно добавлять ОС, считать амортизацию и сохранять данные.");
            Console.WriteLine("Введите '6' для просмотра справки.");
            Console.WriteLine("═══════════════════════════════════════════════════════\n");
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("                    ГЛАВНОЕ МЕНЮ                      ");
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("1 → Добавить основное средство");
            Console.WriteLine("2 → Показать все ОС и годовую амортизацию");
            Console.WriteLine("3 → Показать общую годовую сумму амортизации");
            Console.WriteLine("4 → Сохранить данные в файл");
            Console.WriteLine("5 → Загрузить данные из файла");
            Console.WriteLine("6 → Справка (HELP)");
            Console.WriteLine("7 → Выход");
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.Write("Введите номер команды → ");
        }

        static void ShowHelp()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("                      СПРАВКА                          ");
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("1. Добавить ОС          — ввод названия, стоимости и срока");
            Console.WriteLine("2. Показать все ОС      — таблица с расчётом амортизации");
            Console.WriteLine("3. Общая амортизация    — сумма годовых отчислений по всем ОС");
            Console.WriteLine("4. Сохранить в файл     — сохраняет данные в " + dataFile);
            Console.WriteLine("5. Загрузить из файла   — читает ранее сохранённые данные");
            Console.WriteLine("6. Справка              — это окно");
            Console.WriteLine("7. Выход                — завершение программы");
            Console.WriteLine();
            Console.WriteLine("Формула линейной амортизации:");
            Console.WriteLine("Годовая амортизация = Первоначальная стоимость / Срок (лет)");
            Console.WriteLine("═══════════════════════════════════════════════════════");
        }

        static void AddAsset()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("              ДОБАВЛЕНИЕ ОСНОВНОГО СРЕДСТВА            ");
            Console.WriteLine("═══════════════════════════════════════════════════════");

            Console.Write("Наименование ОС → ");
            string name = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Ошибка: название не может быть пустым.");
                return;
            }

            Console.Write("Первоначальная стоимость (руб) → ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal cost) || cost <= 0)
            {
                Console.WriteLine("Ошибка: стоимость должна быть положительным числом.");
                return;
            }

            Console.Write("Срок полезного использования (лет) → ");
            if (!int.TryParse(Console.ReadLine(), out int years) || years <= 0)
            {
                Console.WriteLine("Ошибка: срок должен быть целым положительным числом.");
                return;
            }

            assets.Add(new FixedAsset(name, cost, years));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nОС «{name}» успешно добавлено (амортизация в год: {cost / years:N2} руб.)");
            Console.ResetColor();
        }

        static void ShowAllAssets()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════════════════════════════");
            Console.WriteLine("                        СПИСОК ОСНОВНЫХ СРЕДСТВ                            ");
            Console.WriteLine("═══════════════════════════════════════════════════════════════════════════════");

            if (assets.Count == 0)
            {
                Console.WriteLine("Список основных средств пуст.");
                return;
            }

            Console.WriteLine("{0,-4} {1,-28} {2,14} {3,10} {4,18}",
                "№", "Наименование", "Стоимость", "Срок", "Год. амортизация");

            Console.WriteLine(new string('-', 78));

            decimal totalAnnual = 0;

            for (int i = 0; i < assets.Count; i++)
            {
                var asset = assets[i];
                decimal annual = asset.AnnualDepreciation;
                totalAnnual += annual;

                Console.WriteLine("{0,-4} {1,-28} {2,14:N0} {3,10} {4,18:N0} руб.",
                    i + 1, asset.Name, asset.InitialCost, asset.UsefulLifeYears, annual);
            }

            Console.WriteLine(new string('-', 78));
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Общая годовая амортизация по всем ОС: {totalAnnual:N0} руб.");
            Console.ResetColor();
        }

        static void ShowTotalAnnualDepreciation()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("         ОБЩАЯ ГОДОВАЯ СУММА АМОРТИЗАЦИИ              ");
            Console.WriteLine("═══════════════════════════════════════════════════════");

            if (assets.Count == 0)
            {
                Console.WriteLine("Нет данных. Добавьте хотя бы одно ОС.");
                return;
            }

            decimal total = 0;
            foreach (var asset in assets)
            {
                total += asset.AnnualDepreciation;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Общая годовая амортизация: {total:N0} руб.");
            Console.ResetColor();
        }

        static void SaveDataToFile()
        {
            try
            {
                using (var writer = new StreamWriter(dataFile))
                {
                    foreach (var asset in assets)
                    {
                        writer.WriteLine($"{asset.Name}|{asset.InitialCost}|{asset.UsefulLifeYears}");
                    }
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nДанные успешно сохранены в файл: {dataFile}");
                Console.WriteLine($"Сохранено позиций: {assets.Count}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
                Console.ResetColor();
            }
        }

        static void LoadDataFromFile()
        {
            if (!File.Exists(dataFile))
            {
                Console.WriteLine("Файл данных не найден. Создайте записи и сохраните их.");
                return;
            }

            try
            {
                assets.Clear();

                using (var reader = new StreamReader(dataFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var parts = line.Split('|');
                        if (parts.Length == 3 &&
                            decimal.TryParse(parts[1], out decimal cost) &&
                            int.TryParse(parts[2], out int years))
                        {
                            assets.Add(new FixedAsset(parts[0], cost, years));
                        }
                    }
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nДанные успешно загружены из файла: {dataFile}");
                Console.WriteLine($"Загружено ОС: {assets.Count}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}