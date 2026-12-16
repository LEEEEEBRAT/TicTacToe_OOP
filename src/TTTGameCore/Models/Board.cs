namespace TTTGameCore.Models;

public sealed class GameBoard
{
    private readonly CellState[,] _cells;
    private int _filled;

    public int Size { get; }
    public bool IsFull => _filled == Size * Size;

    public GameBoard(int size)
    {
        Size = size;
        _cells = new CellState[size, size];
    }

    public CellState this[int row, int col] => _cells[row, col];

    public bool IsInside(Move move) =>
        move.Row >= 0 && move.Row < Size && move.Col >= 0 && move.Col < Size;

    public bool CanPlace(Move move) =>
        IsInside(move) && _cells[move.Row, move.Col] == CellState.Empty;

    public IEnumerable<Move> GetEmptyCells()
    {
        for (int row = 0; row < Size; row++)
            for (int col = 0; col < Size; col++)
                if (_cells[row, col] == CellState.Empty)
                    yield return new Move(row, col);
    }

    // менять поле может только ядро (движок и мб будущий бот), но не UI
    internal bool TryPlace(Move move, CellState mark)
    {
        if (mark == CellState.Empty || !CanPlace(move))
            return false;

        _cells[move.Row, move.Col] = mark;
        _filled++;
        return true;
    }

    // Отмена хода, пригодится для минимакса
    internal void Remove(Move move)
    {
        if (!IsInside(move) || _cells[move.Row, move.Col] == CellState.Empty)
            return;

        _cells[move.Row, move.Col] = CellState.Empty;
        _filled--;
    }

    internal void Clear()
    {
        Array.Clear(_cells);
        _filled = 0;
    }
}

namespace TTTGameCore.Models;

public readonly record struct Move(int Row, int Col); // для удобства записи координат

