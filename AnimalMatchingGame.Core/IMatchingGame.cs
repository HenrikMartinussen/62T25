using System.Collections.Generic;

namespace AnimalMatchingGame.Core
{
    public interface IMatchingGame
    {
        void AttachObserver(IGameObserver observer);
        void ResetGame();
        void CellClicked(int index);

        bool IsCellSelected(int index);
        bool IsCellMatched(int index);

        List<string> FetchGameBoardAsListOfString();
    }
}