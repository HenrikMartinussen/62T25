using System.Linq;
using Xunit;
using AnimalMatchingGame.Core;

namespace AnimalMatchingGame.Tests;

public class GameTests
{
    [Fact]
    public void ResetGame_CreatesBoardWith16Cells_AndEachEmojiAppearsTwice()
    {
        // arrange
        var observer = new FakeGameObserver();
        var game = new Game();
        game.AttachObserver(observer);

        // act
        game.ResetGame();
        var emojis = game.FetchGameBoardAsListOfString();

        // assert: correct size
        Assert.Equal(16, emojis.Count);

        // assert: each emoji appears exactly twice
        var grouped = emojis.GroupBy(e => e);
        foreach (var group in grouped)
        {
            Assert.Equal(2, group.Count());
        }
    }

    [Fact]
    public void CellClicked_MarksCellAsSelected()
    {
        // arrange
        var observer = new FakeGameObserver();
        var game = new Game();
        game.AttachObserver(observer);
        game.ResetGame();

        // act
        var index = 3;
        game.CellClicked(index);

        // assert: game state
        Assert.True(game.IsCellSelected(index));

        // and: observer was told that cell updated
        Assert.Contains(index, observer.UpdatedCells);
    }

    [Fact]
    public void TwoNonMatchingClicks_LeaveBothCellsUnselectedAndNotMatched()
    {
        // arrange
        var observer = new FakeGameObserver();
        var game = new Game();
        game.AttachObserver(observer);
        game.ResetGame();

        var emojis = game.FetchGameBoardAsListOfString();

        // pick two cells that do NOT match
        var (firstIndex, secondIndex) = FindTwoNonMatchingUnmatchedCells(game);

        // sanity check in the test: these really are different
        Assert.NotEqual(emojis[firstIndex], emojis[secondIndex]);

        // act – simulate the two clicks
        game.CellClicked(firstIndex);
        game.CellClicked(secondIndex);

        // assert – after a non-matching pair:
        // 1) neither cell should be selected
        Assert.False(game.IsCellSelected(firstIndex));
        Assert.False(game.IsCellSelected(secondIndex));

        // 2) neither cell should be marked as matched
        Assert.False(game.IsCellMatched(firstIndex));
        Assert.False(game.IsCellMatched(secondIndex));

        // 3) game should not be over
        Assert.False(observer.GameOverCalled);

        // 4) observer should have been notified about updates to these cells
        Assert.Contains(firstIndex, observer.UpdatedCells);
        Assert.Contains(secondIndex, observer.UpdatedCells);
    }

    [Fact]
    public void TwoMatchingClicks_MarkBothCellsAsMatched() 
    {
        // arrange
        var observer = new FakeGameObserver();
        var game = new Game();
        game.AttachObserver(observer);
        game.ResetGame();

        var emojis = game.FetchGameBoardAsListOfString();

        // pick two cells that DO match
        var (firstIndex, secondIndex) = FindTwoMatchingUnmatchedCells(game);

        // sanity check in the test: the two indices are different
        Assert.NotEqual(firstIndex, secondIndex);
        // sanity check in the test: these really are the same
        Assert.Equal(emojis[firstIndex], emojis[secondIndex]);
        
        // act – simulate the two clicks
        game.CellClicked(firstIndex);
        game.CellClicked(secondIndex);

        // assert – after a matching pair:
        // 1) both cells should be marked as matched
        Assert.True(game.IsCellMatched(firstIndex));
        Assert.True(game.IsCellMatched(secondIndex));

        // 2) neither cell should be selected
        Assert.False(game.IsCellSelected(firstIndex));
        Assert.False(game.IsCellSelected(secondIndex));

        // 3) observer should have been notified about updates to these cells
        Assert.Contains(firstIndex, observer.UpdatedCells);
        Assert.Contains(secondIndex, observer.UpdatedCells);
    }

    [Fact]
    public void GameOver_AfterAllPairsMatched()
    {
        // arrange
        var observer = new FakeGameObserver();
        var game = new Game();
        game.AttachObserver(observer);
        game.ResetGame();

        // act – match all pairs
        var emojis = game.FetchGameBoardAsListOfString();
        var matchedIndices = new HashSet<int>();

        while (matchedIndices.Count < emojis.Count)
        {
            var (firstIndex, secondIndex) = FindTwoMatchingUnmatchedCells(game);
            game.CellClicked(firstIndex);
            game.CellClicked(secondIndex);
            matchedIndices.Add(firstIndex);
            matchedIndices.Add(secondIndex);
        }

        // assert – game should be over
        Assert.True(observer.GameOverCalled);
    }

    private static (int first, int second) FindTwoMatchingUnmatchedCells(IMatchingGame game)
    {
        var board = game.FetchGameBoardAsListOfString();
        for (int i = 0; i < board.Count; i++)
        {
            if (game.IsCellMatched(i))
                continue;

            for (int j = i + 1; j < board.Count; j++)
            {
                if (game.IsCellMatched(j))
                    continue;

                if (board[i] == board[j])
                {
                    return (i, j);
                }
            }
        }

        throw new InvalidOperationException("No matching unmatched cells found");
    }

    private static (int first, int second) FindTwoNonMatchingUnmatchedCells(IMatchingGame game)
    {
        var board = game.FetchGameBoardAsListOfString();
        for (int i = 0; i < board.Count; i++)
        {
            if (game.IsCellMatched(i))
                continue;

            for (int j = i + 1; j < board.Count; j++)
            {
                if (game.IsCellMatched(j))
                    continue;

                if (board[i] != board[j])
                {
                    return (i, j);
                }
            }
        }

        throw new InvalidOperationException("No non-matching unmatched cells found");
    }
}