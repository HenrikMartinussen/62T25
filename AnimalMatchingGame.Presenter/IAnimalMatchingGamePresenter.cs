namespace AnimalMatchingGame.Presenter
{
    public interface IAnimalMatchingGamePresenter
    {
        void AttachView(IAnimalMatchingGameUserInterface view);
        void StartNewGameClicked();
        void CellClicked(int index);
    }
}