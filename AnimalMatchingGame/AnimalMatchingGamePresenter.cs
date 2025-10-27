namespace AnimalMatchingGame;

public class AnimalMatchingGamePresenter
{
    private IAnimalMatchingGameUserInterface _ui;
    private Game _game;

    public AnimalMatchingGamePresenter(IAnimalMatchingGameUserInterface ui)
    {
        _ui = ui;
        _game = new Game(_ui);

    }

    public void StartNewGameClicked()
    {
        _game.ResetGame();
        _ui.SetupGameBoard(_game.FetchGetGameBoardAsListOfString());
    }

    public void CellClicked(int index)
    {
        _game.CellClicked(index);
    }



}