using Microsoft.Extensions.Logging;

namespace AnimalMatchingGame;

public class AnimalMatchingGamePresenter
{
    private IAnimalMatchingGameUserInterface _ui;
    private Game _game;

    private readonly ILogger<AnimalMatchingGamePresenter> _log;

    public AnimalMatchingGamePresenter(IAnimalMatchingGameUserInterface ui, ILogger<AnimalMatchingGamePresenter> log)
    {
        _ui = ui;
        _game = new Game(this);
        _log = log;
        _log.LogInformation("AnimalMatchingGamePresenter initialized");
    }

    public void StartNewGameClicked()
    {
        _log.LogInformation("Start New Game clicked");
        _ui.HidePlayAgainButton();
        //_ui.UpdateTimeElapsedText("Time elapsed: 0.0s");
        _game.ResetGame();
        _log.LogInformation("Game reset");
        _ui.SetupGameBoard(_game.FetchGameBoardAsListOfString());
        _ui.ShowGameBoard();
    }

    /* public void TimerUpdated()
    {
        int tenths = _game.TenthsOfASecondElapsed;
        string timeText = "Time elapsed: " + (tenths / 10F).ToString("0.0s");
        _ui.UpdateTimeElapsedText(timeText);
    } */

    public void CellClicked(int index)
    {
        _game.CellClicked(index);
    }

    public void CellUpdated(int index)
    {
        if (_game.IsCellSelected(index))
        {
            _ui.SelectCell(index);
        }
        else
        {
            _ui.UnselectCell(index);
        }
        
        if (_game.IsCellMatched(index))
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