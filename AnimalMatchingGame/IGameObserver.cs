namespace AnimalMatchingGame;

public interface IGameObserver
{
    void CellUpdated(int index);
    void GameOver();
}