using System.Runtime.ConstrainedExecution;
using AnimalMatchingGame.Extensions;
using Microsoft.Extensions.Logging;

namespace AnimalMatchingGame;

public partial class MainPage : ContentPage, IAnimalMatchingGameUserInterface
{

	private readonly ILogger<MainPage> _log;
	private readonly int NumberOfEmojiPairs = 8;
	private Button? _lastClicked; // tracks last clicked button, null if none
	private bool _findingMatch = false; // state variable, true if first button clicked
	private int _matchesFound; // tracks game status
	private int _tenthsOfASecondElapsed;

	private AnimalMatchingGamePresenter? _presenter = null;

	public MainPage(ILogger<MainPage> log) // log dependency injection
	{
		InitializeComponent();
		_tenthsOfASecondElapsed = 0;
		_lastClicked = null;
		_log = log;
		_presenter = new AnimalMatchingGamePresenter(this);
		_log.LogInformation("Hello from MAUI!");
	}

	private void PlayAgainButton_Clicked(object sender, EventArgs e)
	{
		HidePlayAgainButton();

		List<String> animalEmoji = BuildShuffledEmojiList();

		SetupGameBoard(animalEmoji);

		ShowGameBoard();
		
		Dispatcher.StartTimer(TimeSpan.FromSeconds(.1), TimerTick);

	}

	public void ShowPlayAgainButton()
	{
		PlayAgainButton.IsVisible = true;
	}

	public void HidePlayAgainButton()
	{
		PlayAgainButton.IsVisible = false;
	}

	public void SetupGameBoard(List<String> animalEmoji)
	{
		int index = 0;
		foreach (var button in AnimalButtons.Children.OfType<Button>())
		{
			button.Text = animalEmoji[index++];
		}
	}

	public void HideGameBoard()
	{
		AnimalButtons.IsVisible = false;
	}	

	public void ShowGameBoard()
	{
		AnimalButtons.IsVisible = true;
	}

	public void ClearCell(int index)
	{
		var button = AnimalButtons.Children.OfType<Button>().ElementAt(index);
		button.Text = " ";
	}

	public void SelectCell(int index)
	{
		var button = AnimalButtons.Children.OfType<Button>().ElementAt(index);
		button.BackgroundColor = Colors.Red;
	}

	public void UnselectCell(int index)
	{
		var button = AnimalButtons.Children.OfType<Button>().ElementAt(index);
		button.BackgroundColor = Colors.LightBlue;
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
		animalEmoji.Shuffle(); // shuffle twice for good measure
		animalEmoji.Shuffle(); // shuffle thrice for good measure
		return animalEmoji;
	}
		
	private void Button_Clicked(object sender, EventArgs e)
	{
		if (sender is Button buttonClicked)
		{
			int index = int.Parse(buttonClicked.AutomationId);
			if (!String.IsNullOrWhiteSpace(buttonClicked.Text) && (_findingMatch == false))
			{   // first of two clicks in this round 
				SelectCell(index);
				_lastClicked = buttonClicked;
				_findingMatch = true;
			}
			else
			{
				if ((buttonClicked != _lastClicked) && (buttonClicked.Text == _lastClicked.Text) && !String.IsNullOrWhiteSpace(buttonClicked.Text))
				{
					_matchesFound++;
					_lastClicked.Text = " ";
					buttonClicked.Text = " ";
				}
				_lastClicked.BackgroundColor = Colors.LightBlue;
				buttonClicked.BackgroundColor = Colors.LightBlue;
				_findingMatch = false;
			}
		}
		
		if (_matchesFound == NumberOfEmojiPairs)
		{
			_matchesFound = 0;
			HideGameBoard();
			ShowPlayAgainButton();
		}
	}

	public void CellClicked(int index)
	{
		var buttonClicked = AnimalButtons.Children.OfType<Button>().ElementAt(index);
		Button_Clicked(buttonClicked, EventArgs.Empty);
	}

	private bool TimerTick()
	{
		if (!this.IsLoaded) return false;

		_tenthsOfASecondElapsed++;

		UpdateTimeElapsedText("Time elapsed: " + (_tenthsOfASecondElapsed / 10F).ToString("0.0s"));

		if (PlayAgainButton.IsVisible)
		{
			_tenthsOfASecondElapsed = 0;
			return false;
		}

		return true;
	}

	public void UpdateTimeElapsedText(string text)
	{
		TimeElapsed.Text = text;
	}
	
}
 