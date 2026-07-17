namespace PanelLayout.Core.Task1_PanelLayout;

/// <summary>
/// Точка в глобальной системе координат (относительно левого нижнего угла области).
/// </summary>
public record Point2D(double X, double Y);

/// <summary>
/// Данные одной панели: её ширина, высота и координата технологической точки A.
/// </summary>
public record PanelData(double Width, double Height, Point2D ActionPoint);

/// <summary>
/// Вычисляет раскладку панелей и координаты точек A для каждой панели.
/// </summary>
public static class PanelLayoutSolver
{
    /// <summary>
    /// Возвращает список панелей слева направо.
    /// Параметры соответствуют условию задачи: L, B — размеры области, a — ширина панели, f — отступ точки A.
    /// </summary>
    public static IReadOnlyList<PanelData> CalculateLayout(double L, double B, double a, double f)
    {
        if (L < a)
            throw new ArgumentException("L не может быть меньше a.");
        if (a <= 0 || B <= 0 || f <= 0)
            throw new ArgumentException("Геометрические размеры должны быть строго больше нуля.");
        if (f > a / 2 || f > B / 2)
            throw new ArgumentException("Отступ f слишком велик для заданных размеров панелей.");

        // N — количество внутренних панелей шириной a.
        // b — ширина двух крайних панелей; гарантированно a/2 <= b <= a.
        int N = (int)Math.Floor(L / a) - 1;
        double b = (L - N * a) / 2.0;

        var panels = new List<PanelData>();
        double currentX = 0;
        int total = N + 2; // левая + N внутренних + правая

        for (int i = 0; i < total; i++)
        {
            double width = (i == 0 || i == total - 1) ? b : a;
            Point2D actionPoint;

            if (i == total - 1)
            {
                // Правая панель: точка A отсчитывается от верхнего правого угла.
                actionPoint = new Point2D(currentX + width - f, B - f);
            }
            else
            {
                // Все остальные панели: точка A отсчитывается от левого нижнего угла.
                actionPoint = new Point2D(currentX + f, f);
            }

            panels.Add(new PanelData(width, B, actionPoint));
            currentX += width;
        }

        return panels;
    }
}