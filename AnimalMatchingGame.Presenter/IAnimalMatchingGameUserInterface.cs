using System.Collections.Generic;

namespace AnimalMatchingGame.Presenter
{
	public interface IAnimalMatchingGameUserInterface
	{
		void ShowPlayAgainButton();
		void HidePlayAgainButton();
		void SetupGameBoard(List<string> animalEmoji);
		void HideGameBoard();
		void ShowGameBoard();
		void ClearCell(int index);
		void SelectCell(int index);
		void UnselectCell(int index);
		void UpdateTimeElapsedText(string text);

		void GameOver();
	}
}