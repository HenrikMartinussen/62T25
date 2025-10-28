namespace AnimalMatchingGame;

using AnimalMatchingGame.Extensions;

public class Game
{
    private readonly int NumberOfEmojiPairs = 8;
	private GameCell selectedGameCell = null; 
	private int _matchesFound; // tracks game status
	private int _tenthsOfASecondElapsed;
    private List<GameCell> _gameCells;
    private AnimalMatchingGamePresenter _presenter;

    public Game(AnimalMatchingGamePresenter presenter)
    {
        _presenter = presenter;
        for (int i = 0; i < NumberOfEmojiPairs * 2; i++)
        {
            _gameCells.Add(new GameCell(" ", i));
        }
    }


    public void ResetGame()
    {
        _tenthsOfASecondElapsed = 0;
        _matchesFound = 0;
        _gameCells = new List<GameCell>();

        var animalEmoji = BuildShuffledEmojiList();
        
        int index = 0;
        foreach (var emoji in animalEmoji)
        {
            _gameCells[index++].Emoji = emoji;
        }
        
        Dispatcher.StartTimer(TimeSpan.FromSeconds(.1), TimerTick);
    }

	private bool TimerTick()
	{
		if (!this.IsLoaded) return false;

		_tenthsOfASecondElapsed++;

        _presenter.TimerUpdated();
		

		if (this.IsOver())
		{
			_tenthsOfASecondElapsed = 0;
			return false;
		}

		return true;
	}

    public int TenthsOfASecondElapsed => _tenthsOfASecondElapsed;

    public void CellClicked(int index)
    {
        GameCell clickedCell = _gameCells[index];
        if (selectedGameCell == null) // behavior depends on whether this is first or second cell clicked
        {
            // first cell clicked
            selectedGameCell = clickedCell;
            selectedGameCell.Selected = true; 
            _presenter.CellUpdated(selectedGameCell.Index);
        }
        else // selectedGameCell != null; second cell clicked
        {
            if (selectedGameCell.Index == clickedCell.Index) // clicked same cell twice
            {
                selectedGameCell.Selected = false;
                _presenter.CellUpdated(selectedGameCell.Index);
                selectedGameCell = null;
            }
            else
            {
                // ToDo: set clickedCell as selected temporarily to show user their choice
                // ToDo: already matched cell might be clicked as number two cell
                if (selectedGameCell.IsMatch(clickedCell))
                {
                    selectedGameCell.Matched = true;
                    selectedGameCell.Emoji = " ";
                    _presenter.CellUpdated(selectedGameCell.Index);
                    clickedCell.Matched = true;
                    clickedCell.Emoji = " ";
                    _presenter.CellUpdated(clickedCell.Index);
                    selectedGameCell = null; // reset for next turn
                    _matchesFound++;
                    if (this.IsOver())
                    {
                        _presenter.GameOver();
                    }
                }
                else // not a match; clean up selections
                {
                    selectedGameCell.Selected = false;
                    _presenter.CellUpdated(selectedGameCell.Index);
                    clickedCell.Selected = false;
                    _presenter.CellUpdated(clickedCell.Index);
                    selectedGameCell = null; // reset for next turn
                }
            }
        }
    }

    public List<string> FetchGameBoardAsListOfString()
    {
        return _gameCells.Select(c => c.Emoji).ToList();
    }

    public bool IsCellSelected(int index)
    {
        return _gameCells[index].Selected;
    }

    public bool IsCellMatched(int index)
    {
        return _gameCells[index].Matched;
    }

    public string GetCellEmoji(int index)
    {
        return _gameCells[index].Emoji;
    }

    public bool IsOver()
    {
        return _matchesFound == NumberOfEmojiPairs;
    }

    private static List<String> BuildShuffledEmojiList()
    {
        List<String> animalEmoji = [
			"🐙", "🐙",
			"🐟", "🐟",
			"🐘", "🐘",
			"🐳", "🐳",
			"🐪", "🐪",
			"🦕", "🦕",
			"🦘", "🦘",
			"🦔", "🦔"
		];

		animalEmoji.Shuffle();
		return animalEmoji;
    }
}