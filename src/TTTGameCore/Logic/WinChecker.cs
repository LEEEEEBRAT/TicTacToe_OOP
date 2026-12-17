using TTTGameCore.Models;

namespace TTTGameCore.Logic;

public static class WinChecker
{
    // горизонталь, вертикаль, две диагонали
    private static readonly (int Row, int Col)[] Directions =
    {
        (0, 1), (1, 0), (1, 1), (1, -1)
    };

    // Проверяет только линии, проходящие через последний ход
    public static bool IsWinningMove(GameBoard board, Move move, int winLength,
                                     out IReadOnlyList<Move> line)
    {
        line = Array.Empty<Move>();
        if (!board.IsInside(move))
            return false;

        var mark = board[move.Row, move.Col];
        if (mark == CellState.Empty)
            return false;

        foreach (var (dr, dc) in Directions)
        {
            var cells = new List<Move> { move };
            Collect(board, move, dr, dc, mark, cells);
            Collect(board, move, -dr, -dc, mark, cells);

            if (cells.Count >= winLength)
            {
                line = cells;
                return true;
            }
        }

        return false;
    }

    private static void Collect(GameBoard board, Move start, int dr, int dc,
                                CellState mark, List<Move> cells)
    {
        var next = new Move(start.Row + dr, start.Col + dc);
        while (board.IsInside(next) && board[next.Row, next.Col] == mark)
        {
            cells.Add(next);
            next = new Move(next.Row + dr, next.Col + dc);
        }
    }
}
