using PanelLayout.Core.Task1_PanelLayout;

Console.WriteLine("=== Задача 1: Раскладка панелей ===\n");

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
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Некорректные параметры: {ex.Message}");
        Console.WriteLine("Попробуйте ввести значения снова.\n");
        Console.ResetColor();
    }
}

// Читает строку и возвращает положительное число. Повторяет запрос при неверном вводе.
static double ReadPositive(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (double.TryParse(Console.ReadLine(), out double value) && value > 0)
            return value;

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  Введите число больше нуля.");
        Console.ResetColor();
    }
}
