using System.Globalization;
using System.Text;

namespace PanelLayout.Core.Task2_ZoneSplitting;

/// <summary>
/// Генерирует SVG-изображение панели: зоны, вырезы и проем.
/// Ось Y в условии — снизу вверх; в SVG — сверху вниз, поэтому координаты Y инвертируются.
/// </summary>
public static class SvgRenderer
{
    private static readonly string[] ZoneColors =
        ["#FF4444", "#44BB44", "#4444FF", "#FFCC00", "#FF44FF", "#00CCCC", "#FF8800", "#8844FF"];

    // SVG требует точку как десятичный разделитель — используем InvariantCulture
    private static string F(double v) => v.ToString("F1", CultureInfo.InvariantCulture);

    public static string Render(IPanel panel, List<Zone> zones)
    {
        // Масштаб: вписываем панель в 600px по наибольшей стороне
        double scale = 600.0 / Math.Max(panel.Width, panel.Length);
        double svgW = panel.Width * scale;
        double svgH = panel.Length * scale;

        var sb = new StringBuilder();
        sb.AppendLine($"""<svg width="{F(svgW)}" height="{F(svgH)}" xmlns="http://www.w3.org/2000/svg">""");

        // Зоны (цветные прямоугольники)
        for (int i = 0; i < zones.Count; i++)
        {
            var z = zones[i];
            string color = ZoneColors[i % ZoneColors.Length];
            double sy = FlipY(z.Y + z.Height, panel.Length, scale);
            sb.AppendLine($"""  <rect x="{F(z.X * scale)}" y="{F(sy)}" width="{F(z.Width * scale)}" height="{F(z.Height * scale)}" fill="{color}" stroke="black" stroke-width="1"/>""");
        }

        // Вырезы (белые, в верхних углах)
        if (panel.LeftSocketWidth > 0 && panel.LeftSocketHeight > 0)
            AppendCutout(sb, 0, panel.Length - panel.LeftSocketHeight,
                panel.LeftSocketWidth, panel.LeftSocketHeight, panel.Length, scale);

        if (panel.RightSocketWidth > 0 && panel.RightSocketHeight > 0)
            AppendCutout(sb, panel.Width - panel.RightSocketWidth, panel.Length - panel.RightSocketHeight,
                panel.RightSocketWidth, panel.RightSocketHeight, panel.Length, scale);

        // Проем (белый, со штриховой рамкой)
        if (panel.OpeningWidth > 0 && panel.OpeningHeight > 0)
        {
            double ox = panel.OpeningMinX * scale;
            double oy = FlipY(panel.OpeningMinY + panel.OpeningHeight, panel.Length, scale);
            double ow = panel.OpeningWidth * scale;
            double oh = panel.OpeningHeight * scale;
            sb.AppendLine($"""  <rect x="{F(ox)}" y="{F(oy)}" width="{F(ow)}" height="{F(oh)}" fill="white" stroke="black" stroke-width="1.5" stroke-dasharray="6,3"/>""");
         }

        // Граница панели поверх всего
        sb.AppendLine($"""  <rect width="{F(svgW)}" height="{F(svgH)}" fill="none" stroke="black" stroke-width="2"/>""");

        sb.AppendLine("</svg>");
        return sb.ToString();
    }

    private static void AppendCutout(StringBuilder sb,
        double x, double y, double w, double h, double panelLength, double scale)
    {
        double sx = x * scale;
        double sy = FlipY(y + h, panelLength, scale);
        sb.AppendLine($"""  <rect x="{F(sx)}" y="{F(sy)}" width="{F(w * scale)}" height="{F(h * scale)}" fill="white" stroke="#555" stroke-width="1.5"/>""");
    }

    // Перевод из координат задачи (Y снизу) в SVG (Y сверху)
    private static double FlipY(double y, double panelLength, double scale) =>
        (panelLength - y) * scale;
}
