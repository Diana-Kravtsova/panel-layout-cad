namespace PanelLayout.Core.Task3_VerticalStepLines;

/// <summary>
/// Реализует IPanel с проверкой корректности размеров.
/// Система координат: начало в левом нижнем углу, ось Y направлена вверх.
/// </summary>
public class PanelModel : IPanel
{
    public double Width { get; }
    public double Length { get; }
    public double OpeningMinX { get; }
    public double OpeningWidth { get; }
    public double OpeningMinY { get; }
    public double OpeningHeight { get; }

    public PanelModel(double width, double length, double openingMinX, double openingMinY, double openingWidth, double openingHeight)
    {
        Width = width;
        Length = length;
        OpeningMinX = openingMinX;
        OpeningMinY = openingMinY;
        OpeningWidth = openingWidth;
        OpeningHeight = openingHeight;

        Validate();
    }

    private void Validate()
    {
        if (Width <= 0 || Length <= 0)
            throw new ArgumentException("Размеры панели должны быть строго больше нуля.");

        if (OpeningWidth < 0 || OpeningHeight < 0 || OpeningMinX < 0 || OpeningMinY < 0)
            throw new ArgumentException("Размеры и отступы проема не могут быть отрицательными.");

        bool hasOpening = OpeningWidth > 0 && OpeningHeight > 0;
        if (hasOpening)
        {
            if (OpeningMinX >= Width || OpeningMinY >= Length)
                throw new ArgumentException("Проем находится за пределами панели.");

            if (OpeningMinX + OpeningWidth > Width)
                throw new ArgumentException("Проем выходит за правую границу панели.");

            if (OpeningMinY + OpeningHeight > Length)
                throw new ArgumentException("Проем выходит за верхнюю границу панели.");
        }
    }
}
