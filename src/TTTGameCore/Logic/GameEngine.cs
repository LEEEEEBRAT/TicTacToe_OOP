using TTTGameCore.Models;

namespace TTTGameCore.Logic;

public sealed class GameEngine
{
    private readonly Player _playerX;
    private readonly Player _playerO;

    public GameSettings Settings { get; }
    public GameBoard Board { get; }
    public Player CurrentPlayer { get; private set; }
    public GameStatus Status { get; private set; }
    public IReadOnlyList<Move> WinningLine { get; private set; } = Array.Empty<Move>();

    public event Action<Move, Player>? MoveMade;
    public event Action<GameStatus>? GameOver;

    public GameEngine(GameSettings settings)
    {
        settings.Validate();
        Settings = settings;
        Board = new GameBoard(settings.BoardSize);
        _playerX = CreatePlayer(CellState.X);
        _playerO = CreatePlayer(CellState.O);
        CurrentPlayer = _playerX;
    }

    public bool TryMakeMove(Move move)
    {
        if (Status != GameStatus.InProgress)
            return false;

        var player = CurrentPlayer;
        if (!Board.TryPlace(move, player.Mark))
            return false;

        if (WinChecker.IsWinningMove(Board, move, Settings.WinLength, out var line))
        {
            WinningLine = line;
            Status = player.Mark == CellState.X ? GameStatus.XWins : GameStatus.OWins;
        }
        else if (Board.IsFull)
        {
            Status = GameStatus.Draw;
        }
        else
        {
            CurrentPlayer = player == _playerX ? _playerO : _playerX;
        }

        // События вызываются после обновления состояния
        MoveMade?.Invoke(move, player);
        if (Status != GameStatus.InProgress)
            GameOver?.Invoke(Status);

        return true;
    }

    public void Reset()
    {
        Board.Clear();
        WinningLine = Array.Empty<Move>();
        Status = GameStatus.InProgress;
        CurrentPlayer = _playerX;
    }

    private Player CreatePlayer(CellState mark)
    {
        string name = $"Игрок {mark}";
        return new Player(name, mark);
    }
}
