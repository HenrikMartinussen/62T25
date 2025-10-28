using System.Runtime.ConstrainedExecution;
using AnimalMatchingGame.Extensions;
using Microsoft.Extensions.Logging;

namespace AnimalMatchingGame;

public partial class MainPage : ContentPage, IAnimalMatchingGameUserInterface
{

	private readonly ILogger<MainPage> _log;
	
	private AnimalMatchingGamePresenter? _presenter = null;

	public MainPage(ILogger<MainPage> log) // log dependency injection
	{
		InitializeComponent();
		_log = log;
		_presenter = new AnimalMatchingGamePresenter(this);
		_log.LogInformation("Hello from MAUI!");
	}

	private void PlayAgainButton_Clicked(object sender, EventArgs e)
	{
		_presenter?.StartNewGameClicked();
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
		
	private void Button_Clicked(object sender, EventArgs e)
	{
		if (sender is Button buttonClicked)
		{
			int index = int.Parse(buttonClicked.AutomationId);
			_presenter?.CellClicked(index);
		}
		
		if (_matchesFound == NumberOfEmojiPairs)
		{
			_matchesFound = 0;
			HideGameBoard();
			ShowPlayAgainButton();
		}
	}

	public void UpdateTimeElapsedText(string text)
	{
		TimeElapsed.Text = text;
	}
	
}
 