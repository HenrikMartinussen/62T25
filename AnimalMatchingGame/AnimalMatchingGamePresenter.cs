using Microsoft.Extensions.Logging;

namespace AnimalMatchingGame;

public class AnimalMatchingGamePresenter : IGameObserver, IAnimalMatchingGamePresenter
{
    private IAnimalMatchingGameUserInterface _ui;
    private IMatchingGame _matchingGame;

    private readonly ILogger<AnimalMatchingGamePresenter> _log;

    public AnimalMatchingGamePresenter(IAnimalMatchingGameUserInterface ui, 
                                       ILogger<AnimalMatchingGamePresenter> log,
                                       ILogger<Game> gameLog)
    {
        _ui = ui;
        _matchingGame = new Game(this, gameLog);
        _log = log;
        _log.LogInformation("AnimalMatchingGamePresenter initialized");
    }

    public void StartNewGameClicked()
    {
        _log.LogInformation("Start New Game clicked");
        _ui.HidePlayAgainButton();
        _matchingGame.ResetGame();
        _log.LogInformation("Game reset");
        _ui.SetupGameBoard(_matchingGame.FetchGameBoardAsListOfString());
        _ui.ShowGameBoard();
    }

    public void CellClicked(int index)
    {
        _matchingGame.CellClicked(index);
    }

    public void CellUpdated(int index)
    {
        if (_matchingGame.IsCellSelected(index))
        {
            _ui.SelectCell(index);
        }
        else
        {
            _ui.UnselectCell(index);
        }
        
        if (_matchingGame.IsCellMatched(index))
        {
            _ui.ClearCell(index);
        }
    }

    public void GameOver()
    {
        _log.LogInformation("Game over");
        _ui.GameOver();
        _ui.HideGameBoard();
        _ui.ShowPlayAgainButton();
    }



}

// Consider introducing interfaces IUIListener and IGameLogicListener to decouple UI and game logic further