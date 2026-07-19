namespace PanelLayout.Core.Task2_ZoneSplitting;

public interface IPanel
{
    double Width { get; }
    double Length { get; } // В контексте задачи Length — это высота панели (по оси Y)
    double LeftSocketHeight { get; }
    double LeftSocketWidth { get; }
    double RightSocketHeight { get; }
    double RightSocketWidth { get; }
    double OpeningMinX { get; }
    double OpeningWidth { get; }
    double OpeningMinY { get; }
    double OpeningHeight { get; }
}
