//using Microsoft.Extensions.Logging;
using AnimalMatchingGame.Core;
// using System.Collections.Generic;
using System;
    
namespace AnimalMatchingGame.Presenter
{

    public class AnimalMatchingGamePresenter : IGameObserver, IAnimalMatchingGamePresenter
    {
        private IAnimalMatchingGameUserInterface? _ui;
        private readonly IMatchingGame _matchingGame;
            
        public AnimalMatchingGamePresenter(IMatchingGame matchingGame)
        {
            
            _matchingGame = matchingGame;
            _matchingGame.AttachObserver(this); // in order to avoid circular dependency, attach observer after construction
        }

        public void AttachView(IAnimalMatchingGameUserInterface view)
        {
            _ui = view; // Todo rename to _view
        }

        public void StartNewGameClicked()
        {
            _ui?.HidePlayAgainButton();
            _matchingGame.ResetGame();
            _ui?.SetupGameBoard(_matchingGame.FetchGameBoardAsListOfString());
            _ui?.ShowGameBoard();
        }

        public void CellClicked(int index)
        {
            _matchingGame.CellClicked(index);
        }

        public void CellUpdated(int index)
        {
            if (_matchingGame.IsCellSelected(index))
            {
                _ui?.SelectCell(index);
            }
            else
            {
                _ui?.UnselectCell(index);
            }
            
            if (_matchingGame.IsCellMatched(index))
            {
                _ui?.ClearCell(index);
            }
        }

        public void GameOver()
        {
            _ui?.GameOver();
            _ui?.HideGameBoard();
            _ui?.ShowPlayAgainButton();
        }



    }
}
