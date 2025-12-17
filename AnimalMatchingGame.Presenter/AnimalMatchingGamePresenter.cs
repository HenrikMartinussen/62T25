using AnimalMatchingGame.Core;
using System;
    
namespace AnimalMatchingGame.Presenter
{

    public class AnimalMatchingGamePresenter : IGameObserver, IAnimalMatchingGamePresenter
    {
        private IAnimalMatchingGameUserInterface? _view;
        private readonly IMatchingGame _matchingGame;
            
        public AnimalMatchingGamePresenter(IMatchingGame matchingGame)
        {
            _matchingGame = matchingGame;
            _matchingGame.AttachObserver(this); // in order to avoid circular dependency, attach observer after construction
        }

        public void AttachView(IAnimalMatchingGameUserInterface view)
        {
            _view = view;
        }

        public void StartNewGameClicked()
        {
            _view?.HidePlayAgainButton();
            _matchingGame.ResetGame();
            _view?.SetupGameBoard(_matchingGame.FetchGameBoardAsListOfString());
            _view?.ShowGameBoard();
        }

        public void CellClicked(int index)
        {
            _matchingGame.CellClicked(index);
        }

        public void CellUpdated(int index)
        {
            if (_matchingGame.IsCellSelected(index))
            {
                _view?.SelectCell(index);
            }
            else
            {
                _view?.UnselectCell(index);
            }
            
            if (_matchingGame.IsCellMatched(index))
            {
                _view?.ClearCell(index);
            }
        }

        public void GameOver()
        {
            _view?.GameOver();
            _view?.HideGameBoard();
            _view?.ShowPlayAgainButton();
        }

    }
}
