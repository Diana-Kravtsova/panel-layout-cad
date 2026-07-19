namespace PanelLayout.Core.Task3_VerticalStepLines;

public static class LinePlacer
{
    public static List<LineSegment> PlaceLines(IPanel panel, double step)
    {
        if (step <= 0)
            throw new ArgumentException("Шаг линий должен быть больше нуля.");

        var lines = new List<LineSegment>();
        bool hasOpening = panel.OpeningWidth > 0 && panel.OpeningHeight > 0;

        for (double y = step; y < panel.Length; y += step)
        {
            // Проверяем, пересекает ли линия проем
            if (hasOpening && y > panel.OpeningMinY && y < panel.OpeningMinY + panel.OpeningHeight)
            {
                // Добавляем отрезок слева от проема (если есть место)
                if (panel.OpeningMinX > 0)
                    lines.Add(new LineSegment(0, panel.OpeningMinX, y));
                
                // Добавляем отрезок справа от проема (если есть место)
                double openingMaxX = panel.OpeningMinX + panel.OpeningWidth;
                if (openingMaxX < panel.Width)
                    lines.Add(new LineSegment(openingMaxX, panel.Width, y));
            }
            else
            {
                // Линия проходит целиком
                lines.Add(new LineSegment(0, panel.Width, y));
            }
        }

        return lines;
    }
}
