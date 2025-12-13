namespace AnimalMatchingGame;

public interface IAnimalMatchingGamePresenter
{
    void StartNewGameClicked();
    void CellClicked(int index);
}