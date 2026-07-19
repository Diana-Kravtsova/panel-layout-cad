using System.Globalization;
using System.Text;

namespace PanelLayout.Core.Task3_VerticalStepLines;

/// <summary>
/// Генерирует SVG-изображение панели с горизонтальными линиями и проемом.
/// </summary>
public static class SvgRenderer
{
    private static string F(double v) => v.ToString("F1", CultureInfo.InvariantCulture);

    public static string Render(IPanel panel, List<LineSegment> lines)
    {
        // Масштаб: вписываем панель в 600px
        double scale = 600.0 / Math.Max(panel.Width, panel.Length);
        double svgW = panel.Width * scale;
        double svgH = panel.Length * scale;

        var sb = new StringBuilder();
        sb.AppendLine($"""<svg width="{F(svgW)}" height="{F(svgH)}" xmlns="http://www.w3.org/2000/svg">""");

        // Фон панели (светло-синий)
        sb.AppendLine($"""  <rect width="{F(svgW)}" height="{F(svgH)}" fill="#D0E0F0" stroke="black" stroke-width="2"/>""");

        // Линии (фиолетовые)
        foreach (var line in lines)
        {
            double sy = (panel.Length - line.Y) * scale;
            double sx1 = line.X1 * scale;
            double sx2 = line.X2 * scale;
            sb.AppendLine($"""  <line x1="{F(sx1)}" y1="{F(sy)}" x2="{F(sx2)}" y2="{F(sy)}" stroke="#9900CC" stroke-width="2"/>""");
        }

        // Проем (белый поверх линий)
        if (panel.OpeningWidth > 0 && panel.OpeningHeight > 0)
        {
            double ox = panel.OpeningMinX * scale;
            double oy = (panel.Length - (panel.OpeningMinY + panel.OpeningHeight)) * scale;
            double ow = panel.OpeningWidth * scale;
            double oh = panel.OpeningHeight * scale;
            sb.AppendLine($"""  <rect x="{F(ox)}" y="{F(oy)}" width="{F(ow)}" height="{F(oh)}" fill="white" stroke="black" stroke-width="1.5"/>""");
        }

        sb.AppendLine("</svg>");
        return sb.ToString();
    }
}
