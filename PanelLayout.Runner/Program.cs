using PanelLayout.Core.Task1_PanelLayout;
using PanelLayout.Core.Task2_ZoneSplitting;

// ─── Меню выбора задачи ──────────────────────────────────────────────────────

Console.WriteLine("=== Panel Layout ===");
Console.WriteLine("1 — Раскладка панелей (Task 1)");
Console.WriteLine("2 — Разбиение на зоны (Task 2)");
Console.Write("\nВыберите задачу: ");

switch (Console.ReadLine()?.Trim())
{
    case "1": RunTask1(); break;
    case "2": RunTask2(); break;
    default:
        Warn("Неизвестный выбор. Запустите программу снова.");
        break;
}

// ─── Task 1 ──────────────────────────────────────────────────────────────────

static void RunTask1()
{
    Console.WriteLine("\n=== Задача 1: Раскладка панелей ===\n");

    while (true)
    {
        double L = ReadPositive("L (ширина области):  ");
        double B = ReadPositive("B (высота области):  ");
        double a = ReadPositive("a (ширина панели):   ");
        double f = ReadPositive("f (отступ точки A):  ");
        Console.WriteLine();

        try
        {
            var panels = PanelLayoutSolver.CalculateLayout(L, B, a, f);

            Console.WriteLine($"Панелей всего: {panels.Count}");
            Console.WriteLine("-----------------------------------");

            for (int i = 0; i < panels.Count; i++)
            {
                var p = panels[i];
                string label = i == 0               ? "левая крайняя"
                             : i == panels.Count - 1 ? "правая крайняя"
                             : "внутренняя";

                Console.WriteLine($"Панель {i + 1} ({label}):");
                Console.WriteLine($"  Ширина  : {p.Width} мм");
                Console.WriteLine($"  Высота  : {p.Height} мм");
                Console.WriteLine($"  Точка A : ({p.ActionPoint.X}, {p.ActionPoint.Y})");
                Console.WriteLine();
            }
            break;
        }
        catch (ArgumentException ex)
        {
            Warn($"Некорректные параметры: {ex.Message}\nПопробуйте ввести значения снова.\n");
        }
    }
}

// ─── Task 2 ──────────────────────────────────────────────────────────────────

static void RunTask2()
{
    Console.WriteLine("\n=== Задача 2: Разбиение панели на зоны ===");
    Console.WriteLine("Вырезы и проем могут быть нулевыми — тогда они отсутствуют.\n");

    while (true)
    {
        double width      = ReadPositive("Ширина панели (Width):          ");
        double length     = ReadPositive("Длина панели (Length):          ");
        double leftSockW  = ReadNonNeg ("Левый вырез — ширина:           ");
        double leftSockH  = ReadNonNeg ("Левый вырез — высота:           ");
        double rightSockW = ReadNonNeg ("Правый вырез — ширина:          ");
        double rightSockH = ReadNonNeg ("Правый вырез — высота:          ");
        double opMinX     = ReadNonNeg ("Проем — отступ от левого края:  ");
        double opMinY     = ReadNonNeg ("Проем — отступ от нижнего края: ");
        double opW        = ReadNonNeg ("Проем — ширина:                 ");
        double opH        = ReadNonNeg ("Проем — высота:                 ");
        Console.WriteLine();

        try
        {
            var panel = new PanelModel(width, length,
                leftSockW, leftSockH, rightSockW, rightSockH,
                opMinX, opMinY, opW, opH);

            var zones = ZoneSplitter.SplitIntoZones(panel);

            Console.WriteLine($"Зон найдено: {zones.Count}");
            for (int i = 0; i < zones.Count; i++)
            {
                var z = zones[i];
                Console.WriteLine($"  Зона {i + 1}: x={z.X}, y={z.Y}, ширина={z.Width}, высота={z.Height}");
            }

            string svg = SvgRenderer.Render(panel, zones);
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = $"ResultTask2_{timestamp}.svg";
            string path = Path.GetFullPath(fileName);
            File.WriteAllText(path, svg);
            Console.WriteLine($"\nSVG сохранён: {path}");
            break;
        }
        catch (ArgumentException ex)
        {
            Warn($"Некорректные параметры: {ex.Message}\nПопробуйте ввести значения снова.\n");
        }
    }
}

// ─── Вспомогательные методы ──────────────────────────────────────────────────

// Читает число > 0, повторяет запрос при ошибке.
static double ReadPositive(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (double.TryParse(Console.ReadLine(), out double v) && v > 0) return v;
        Warn("  Введите число больше нуля.");
    }
}

// Читает число >= 0 (нулевые размеры допустимы для вырезов и проема).
static double ReadNonNeg(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (double.TryParse(Console.ReadLine(), out double v) && v >= 0) return v;
        Warn("  Введите неотрицательное число.");
    }
}

static void Warn(string message)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(message);
    Console.ResetColor();
}
