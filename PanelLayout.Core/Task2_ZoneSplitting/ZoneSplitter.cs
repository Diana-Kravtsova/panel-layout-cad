namespace PanelLayout.Core.Task2_ZoneSplitting;

public static class ZoneSplitter
{
    public static List<Zone> SplitIntoZones(IPanel panel)
    {
        var zones = new List<Zone>();
        
        // 1. Собираем все уникальные X-координаты, где меняется геометрия
        var xCoords = new HashSet<double> { 0, panel.Width };

        if (panel.LeftSocketWidth > 0 && panel.LeftSocketHeight > 0)
            xCoords.Add(panel.LeftSocketWidth);

        if (panel.RightSocketWidth > 0 && panel.RightSocketHeight > 0)
            xCoords.Add(panel.Width - panel.RightSocketWidth);

        if (panel.OpeningWidth > 0 && panel.OpeningHeight > 0)
        {
            xCoords.Add(panel.OpeningMinX);
            xCoords.Add(panel.OpeningMinX + panel.OpeningWidth);
        }

        // Сортируем координаты слева направо
        var sortedX = xCoords.Where(x => x >= 0 && x <= panel.Width).OrderBy(x => x).ToList();

        // 2. Идем по каждой получившейся колонке
        for (int i = 0; i < sortedX.Count - 1; i++)
        {
            double x1 = sortedX[i];
            double x2 = sortedX[i + 1];
            double colWidth = x2 - x1;

            if (colWidth <= 0) continue;

            // Изначально верхняя граница колонки - это высота панели
            double currentTop = panel.Length;

            // Проверяем, не "срезает" ли колонку левый или правый вырез
            if (panel.LeftSocketWidth > 0 && x1 < panel.LeftSocketWidth)
                currentTop = Math.Min(currentTop, panel.Length - panel.LeftSocketHeight);
            
            if (panel.RightSocketWidth > 0 && x2 > panel.Width - panel.RightSocketWidth)
                currentTop = Math.Min(currentTop, panel.Length - panel.RightSocketHeight);

            // Проверяем, попадает ли проем в эту колонку
            bool hasOpening = panel.OpeningWidth > 0 && panel.OpeningHeight > 0 &&
                              x1 < panel.OpeningMinX + panel.OpeningWidth &&
                              x2 > panel.OpeningMinX;

            if (hasOpening)
            {
                // Нижняя зона (под проемом), если проем не касается пола
                if (panel.OpeningMinY > 0)
                {
                    zones.Add(new Zone(x1, 0, colWidth, panel.OpeningMinY));
                }
                
                // Верхняя зона (над проемом), если осталось место
                if (currentTop > panel.OpeningMinY + panel.OpeningHeight)
                {
                    double topZoneY = panel.OpeningMinY + panel.OpeningHeight;
                    double topZoneHeight = currentTop - topZoneY;
                    zones.Add(new Zone(x1, topZoneY, colWidth, topZoneHeight));
                }
            }
            else
            {
                // Если проема нет, просто создаем одну сплошную зону до currentTop
                if (currentTop > 0)
                {
                    zones.Add(new Zone(x1, 0, colWidth, currentTop));
                }
            }
        }
        
        return zones;
    }
}
