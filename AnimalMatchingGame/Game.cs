namespace AnimalMatchingGame;

using AnimalMatchingGame.Extensions;

public class Game
{
    private readonly int NumberOfEmojiPairs = 8;
	private GameCell? _selectedGameCell = null; // tracks game state
	private int _matchesFound; // tracks game status
	
    private List<GameCell> _gameCells;

    private AnimalMatchingGamePresenter _presenter;

    public Game(AnimalMatchingGamePresenter presenter)
    {
        _presenter = presenter;
        _gameCells = new List<GameCell>();
        for (int i = 0; i < NumberOfEmojiPairs * 2; i++)
        {
            _gameCells.Add(new GameCell(" ", i));
        }
    }


    public void ResetGame()
    {
        //_tenthsOfASecondElapsed = 0;
        _matchesFound = 0;
        _selectedGameCell = null;

        var animalEmoji = BuildShuffledEmojiList();
        
        int index = 0;
        foreach (var emoji in animalEmoji)
        {
            GameCell currentCell = _gameCells[index++];
            currentCell.Emoji = emoji;
            currentCell.Selected = false;
            currentCell.Matched = false;
        }
    }


    //public int TenthsOfASecondElapsed => _tenthsOfASecondElapsed;

    public void CellClicked(int index)
    {
        GameCell clickedCell = _gameCells[index];
        if (_selectedGameCell == null) // behavior depends on whether this is first or second cell clicked
        {
            // first cell clicked
            _selectedGameCell = clickedCell;
            _selectedGameCell.Selected = true;
            _presenter.CellUpdated(_selectedGameCell.Index);
        }
        else // _selectedGameCell != null; second cell clicked
        {
            if (_selectedGameCell.Index == clickedCell.Index) // clicked same cell twice
            {
                _selectedGameCell.Selected = false;
                _presenter.CellUpdated(_selectedGameCell.Index);
                _selectedGameCell = null;
            }
            else
            {
                // ToDo: set clickedCell as selected temporarily to show user their choice
                // ToDo: already matched cell might be clicked as number two cell
                if (_selectedGameCell.IsMatch(clickedCell))
                {
                    _selectedGameCell.Matched = true;
                    _selectedGameCell.Emoji = " ";
                    _selectedGameCell.Selected = false;
                    _presenter.CellUpdated(_selectedGameCell.Index);
                    clickedCell.Matched = true;
                    clickedCell.Emoji = " ";
                    clickedCell.Selected = false;
                    _presenter.CellUpdated(clickedCell.Index);
                    _selectedGameCell = null; // reset for next turn
                    _matchesFound++;
                    if (this.IsOver())
                    {
                        _presenter.GameOver();
                    }
                }
                else // not a match; clean up selections
                {
                    _selectedGameCell.Selected = false;
                    _presenter.CellUpdated(_selectedGameCell.Index);
                    clickedCell.Selected = false;
                    _presenter.CellUpdated(clickedCell.Index);
                    _selectedGameCell = null; // reset for next turn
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