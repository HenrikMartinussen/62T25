using Xunit;
using AnimalMatchingGame.Core;
using AnimalMatchingGame.Presenter;

namespace AnimalMatchingGame.Tests;

public class PresenterIntegrationTests
{
    [Fact]
    public void StartNewGameClicked_ResetsGameAndShowsBoard()
    {
        // arrange – real Game, real Presenter, fake UI
        var game = new Game();
        var presenter = new AnimalMatchingGamePresenter(game);
        var ui = new FakeUi();

        presenter.AttachView(ui);
        game.AttachObserver(presenter);

        // act – simulate user pressing "New Game"
        presenter.StartNewGameClicked();

        // assert – UI side
        Assert.True(ui.ShowGameBoardCalled);
        Assert.True(ui.HidePlayAgainButtonCalled);

        // assert – Game side: board should exist
        var emojis = game.FetchGameBoardAsListOfString();
        Assert.Equal(16, emojis.Count);
    }

    [Fact]
    public void MatchingAllPairs_ThroughPresenter_LeadsToGameOverOnUi()
    {
        // arrange
        var game = new Game();
        var presenter = new AnimalMatchingGamePresenter(game);
        var ui = new FakeUi();

        presenter.AttachView(ui);
        game.AttachObserver(presenter);

        presenter.StartNewGameClicked();
        var emojis = game.FetchGameBoardAsListOfString();

        var pairs = FindAllPairs(emojis);

        // sanity: we expect 8 pairs (16 cells) in this game
        Assert.Equal(8, pairs.Length);

        // act – match all pairs via the presenter
        for (int i = 0; i < pairs.Length; i++)
        {
            var first = pairs[i][0];
            var second = pairs[i][1];

            presenter.CellClicked(first);

            // For all but the last pair we can assert that GameOver has NOT been called yet
            if (i < pairs.Length - 1)
            {
                Assert.False(ui.GameOverCalled);
            }

            presenter.CellClicked(second);
        }

        // assert – after the last pair:
        Assert.True(ui.GameOverCalled);
        Assert.True(ui.ShowPlayAgainButtonCalled);
    }

    private static int[][] FindAllPairs(IReadOnlyList<string> emojis)
    {
        // Group by emoji value and return each pair of indices as int[2]
        return emojis
            .Select((emoji, index) => (emoji, index))      // create (emoji, index) tuples
            .GroupBy(x => x.emoji)                         // group by emoji value
            .Select(g => g.Select(x => x.index).ToArray()) // select indices in each group
            .ToArray();
    }
}