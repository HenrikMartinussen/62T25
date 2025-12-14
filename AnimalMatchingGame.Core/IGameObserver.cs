namespace AnimalMatchingGame.Core
{
    public interface IGameObserver
    {
        void CellUpdated(int index);
        void GameOver();
    }
}