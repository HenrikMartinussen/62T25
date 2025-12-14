using System.Collections.Generic;
using AnimalMatchingGame.Core;

namespace AnimalMatchingGame.Tests;

public class FakeGameObserver : IGameObserver
{
    public List<int> UpdatedCells { get; } = new();
    public bool GameOverCalled { get; private set; }

    public void CellUpdated(int index)
    {
        UpdatedCells.Add(index);
    }

    public void GameOver()
    {
        GameOverCalled = true;
    }
}