using System.Collections.Generic;
using AnimalMatchingGame.Presenter;

namespace AnimalMatchingGame.Tests;

public class FakeUi : IAnimalMatchingGameUserInterface
{
    public bool ShowGameBoardCalled { get; private set; }
    public bool HidePlayAgainButtonCalled { get; private set; }
    public bool ShowPlayAgainButtonCalled { get; private set; }
    public bool GameOverCalled { get; private set; }

    public List<int> SelectedCells { get; } = new();
    public List<int> ClearedCells { get; } = new();
    public List<int> UnselectedCells { get; } = new();

    public void ShowPlayAgainButton() => ShowPlayAgainButtonCalled = true;
    public void HidePlayAgainButton() => HidePlayAgainButtonCalled = true;

    public void SetupGameBoard(List<string> animalEmoji)
    {
        // You can store this if you want to assert on it later.
    }

    public void HideGameBoard()
    {
        // No-op for now
    }

    public void ShowGameBoard() => ShowGameBoardCalled = true;

    public void ClearCell(int index) => ClearedCells.Add(index);

    public void SelectCell(int index) => SelectedCells.Add(index);

    public void UnselectCell(int index) => UnselectedCells.Add(index);

    public void GameOver() => GameOverCalled = true;

    public void UpdateTimeElapsedText(string timeElapsed)
    {
        // No-op for testing
    }
}