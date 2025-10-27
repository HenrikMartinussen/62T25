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
            _gameCells.Add(new GameCell(emoji, index++));
        }
    }

    public void CellClicked(int index)
    {
        if (selectedGameCell == null) // behavior depends on whether this is first or second cell clicked
        {
            // ToDo: matched cell might be clicked again
            // first cell clicked
            selectedGameCell = _gameCells[index];
            selectedGameCell.Selected = true;
        }
        else 
        {
            // second cell clicked
            if (selectedGameCell.Index == index)
            {
                // clicked same cell twice, ignore
                
                selectedGameCell.Selected = false;
                selectedGameCell = null;
                return;
            }
            else
            {
                // ToDo: already matched cell might be clicked as number two cell
                var secondCell = _gameCells[index];
                if (selectedGameCell.IsMatch(secondCell))
                {                    
                    selectedGameCell.Matched = true;
                    selectedGameCell.Emoji = " ";
                    secondCell.Matched = true;
                    secondCell.Emoji = " ";
                    _matchesFound++;
                }
                else
                {
                    selectedGameCell.Selected = false;
                    secondCell.Selected = false;
                    selectedGameCell = null; // reset for next turn
                }
            }
        }
    }

    public List<string> FetchGetGameBoardAsListOfString()
    {
        return _gameCells.Select(c => c.Emoji).ToList();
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