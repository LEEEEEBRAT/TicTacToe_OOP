namespace TTTGameCore.Models;

public sealed record Player
{
    public string Name { get; }
    public CellState Mark { get; }
    public bool IsBot { get; }

    public Player(string name, CellState mark)
    {
        if (mark == CellState.Empty)
            throw new ArgumentException("Игрок должен играть за X или O.", nameof(mark));

        Name = name;
        Mark = mark;
    }
}
