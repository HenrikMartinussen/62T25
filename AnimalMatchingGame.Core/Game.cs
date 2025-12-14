using System.Collections.Generic;
using System.Linq;
using AnimalMatchingGame.Core.Extensions;

namespace AnimalMatchingGame.Core
{


    public class Game : IMatchingGame
    {
        private readonly int NumberOfEmojiPairs = 8;
        private GameCell? _selectedGameCell = null; // tracks game state
        private int _matchesFound; // tracks game status
        
        private List<GameCell> _gameCells;

        private IGameObserver _gameObserver = null!; // null-forgiving; must be set via AttachObserver before use

        public Game()
        {
            
            _gameCells = new List<GameCell>();
            for (int i = 0; i < NumberOfEmojiPairs * 2; i++)
            {
                _gameCells.Add(new GameCell(" ", i));
            }
        }

        public void AttachObserver(IGameObserver observer)
        {
            _gameObserver = observer;
        }

        public void ResetGame()
        {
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

        public void CellClicked(int index)
        {
            GameCell clickedCell = _gameCells[index];
            if (clickedCell.Matched)
            {
                // already matched cell clicked; ignore
                return;
            }
            if (_selectedGameCell == null) // behavior depends on whether this is first or second cell clicked
            {
                // first cell of a potential pair clicked
                _selectedGameCell = clickedCell;
                _selectedGameCell.Selected = true;
                _gameObserver.CellUpdated(_selectedGameCell.Index);
            }
            else // _selectedGameCell != null; second cell clicked (possibly the same as first)
            {
                if (_selectedGameCell.Index == clickedCell.Index) // clicked same cell twice
                {
                    _selectedGameCell.Selected = false;
                    _gameObserver.CellUpdated(_selectedGameCell.Index);
                    _selectedGameCell = null;
                }
                else // second cell clicked is different from first
                {
                    // ToDo: set clickedCell as selected temporarily to show user their choice
                    if (_selectedGameCell.IsMatch(clickedCell))
                    {
                        _selectedGameCell.Matched = true;
                        _selectedGameCell.Emoji = " ";
                        _selectedGameCell.Selected = false;
                        _gameObserver.CellUpdated(_selectedGameCell.Index);
                        clickedCell.Matched = true;
                        clickedCell.Emoji = " ";
                        clickedCell.Selected = false;
                        _gameObserver.CellUpdated(clickedCell.Index);
                        _selectedGameCell = null; // reset for next turn
                        _matchesFound++;
                        if (this.IsOver())
                        {
                            _gameObserver.GameOver();
                        }
                    }
                    else // not a match; clean up selections
                    {
                        _selectedGameCell.Selected = false;
                        _gameObserver.CellUpdated(_selectedGameCell.Index);
                        clickedCell.Selected = false;
                        _gameObserver.CellUpdated(clickedCell.Index);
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

        private bool IsOver()
        {
            return _matchesFound == NumberOfEmojiPairs;
        }

        private static List<string> BuildShuffledEmojiList()
        {
            List<string> animalEmoji = new List<string>
            {
                "🐙", "🐙",
                "🐟", "🐟",
                "🐘", "🐘",
                "🐳", "🐳",
                "🐪", "🐪",
                "🦕", "🦕",
                "🦘", "🦘",
                "🦔", "🦔"
            };

            animalEmoji.Shuffle();
            return animalEmoji;
        }
    }
}