namespace PanelLayout.Core.Task2_ZoneSplitting;

/// <summary>
/// Реализует IPanel с валидацией при создании.
/// Система координат: начало в левом нижнем углу, ось Y направлена вверх.
/// Вырезы расположены в верхних углах панели; проем — внутри.
/// </summary>
public class PanelModel : IPanel
{
    public double Width { get; }
    public double Length { get; }
    public double LeftSocketHeight { get; }
    public double LeftSocketWidth { get; }
    public double RightSocketHeight { get; }
    public double RightSocketWidth { get; }
    public double OpeningMinX { get; }
    public double OpeningWidth { get; }
    public double OpeningMinY { get; }
    public double OpeningHeight { get; }

    public PanelModel(
        double width, double length,
        double leftSocketWidth, double leftSocketHeight,
        double rightSocketWidth, double rightSocketHeight,
        double openingMinX, double openingMinY,
        double openingWidth, double openingHeight)
    {
        Width = width;
        Length = length;
        LeftSocketWidth = leftSocketWidth;
        LeftSocketHeight = leftSocketHeight;
        RightSocketWidth = rightSocketWidth;
        RightSocketHeight = rightSocketHeight;
        OpeningMinX = openingMinX;
        OpeningMinY = openingMinY;
        OpeningWidth = openingWidth;
        OpeningHeight = openingHeight;

        Validate();
    }

    private void Validate()
    {
        if (Width <= 0 || Length <= 0)
            throw new ArgumentException("Размеры панели должны быть больше нуля.");

        if (LeftSocketWidth < 0 || LeftSocketHeight < 0 ||
            RightSocketWidth < 0 || RightSocketHeight < 0 ||
            OpeningWidth < 0 || OpeningHeight < 0 ||
            OpeningMinX < 0 || OpeningMinY < 0)
            throw new ArgumentException("Размеры вырезов и проема не могут быть отрицательными.");

        if (LeftSocketWidth + RightSocketWidth > Width)
            throw new ArgumentException("Сумма ширин вырезов превышает ширину панели.");

        if (LeftSocketHeight > Length || RightSocketHeight > Length)
            throw new ArgumentException("Высота выреза превышает длину панели.");

        bool hasOpening = OpeningWidth > 0 && OpeningHeight > 0;
        if (hasOpening)
        {
            if (OpeningMinX + OpeningWidth > Width)
                throw new ArgumentException("Проем выходит за правую границу панели.");

            // Проем может касаться нижней грани (OpeningMinY = 0), но не выходить за верхнюю
            if (OpeningMinY + OpeningHeight > Length)
                throw new ArgumentException("Проем выходит за верхнюю границу панели.");

            CheckClearanceFromSockets();
        }
    }

    private void CheckClearanceFromSockets()
    {
        const double MinClearance = 100.0;

        // Границы проема
        double opX1 = OpeningMinX, opX2 = OpeningMinX + OpeningWidth;
        double opY2 = OpeningMinY + OpeningHeight;

        // Левый вырез: занимает [0, LeftSocketWidth] x [Length-LeftSocketHeight, Length]
        if (LeftSocketWidth > 0 && LeftSocketHeight > 0)
        {
            double sockX2 = LeftSocketWidth;
            double sockY1 = Length - LeftSocketHeight;

            // Минимальное расстояние между прямоугольниками по каждой оси
            double gapX = opX1 - sockX2;   // > 0 если проем правее выреза
            double gapY = sockY1 - opY2;   // > 0 если проем ниже выреза

            // Нарушение: оба зазора меньше 100 мм (прямоугольники слишком близки)
            if (gapX < MinClearance && gapY < MinClearance)
                throw new ArgumentException($"Проем расположен ближе 100 мм к левому вырезу (зазор X={gapX:F0}, Y={gapY:F0}).");
        }

        // Правый вырез: занимает [Width-RightSocketWidth, Width] x [Length-RightSocketHeight, Length]
        if (RightSocketWidth > 0 && RightSocketHeight > 0)
        {
            double sockX1 = Width - RightSocketWidth;
            double sockY1 = Length - RightSocketHeight;

            double gapX = sockX1 - opX2;   // > 0 если проем левее выреза
            double gapY = sockY1 - opY2;   // > 0 если проем ниже выреза

            if (gapX < MinClearance && gapY < MinClearance)
                throw new ArgumentException($"Проем расположен ближе 100 мм к правому вырезу (зазор X={gapX:F0}, Y={gapY:F0}).");
        }
    }
}
