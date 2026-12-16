namespace TTTGameCore.Models;

public record GameSettings
{
    public int BoardSize { get; init; } = 3;
    public int WinLength { get; init; } = 3;
    public bool VsBot { get; init; } = true;
    public CellState HumanMark { get; init; } = CellState.X;

    public void Validate()
    {
        if (BoardSize < 3)
            throw new ArgumentException("Размер поля должен быть не меньше 3.");
        if (WinLength < 3 || WinLength > BoardSize)
            throw new ArgumentException("Длина линии: от 3 до размера поля.");
        if (HumanMark == CellState.Empty)
            throw new ArgumentException("Игрок должен выбрать X или O.");
    }
}
